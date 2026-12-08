using StudentFeeLedger.Application.Modules.Payments.DTOs;
using StudentFeeLedger.Application.Modules.Payments.Interfaces;
using StudentFeeLedger.Application.Modules.Payments.Services;
using StudentFeeLedger.Domain.Common;
using StudentFeeLedger.Domain.Modules.Payments.Exceptions;

namespace StudentFeeLedger.UnitTests;

public class PaymentServiceTests
{
    private sealed class FakePaymentRepository : IPaymentRepository
    {
        public long CurrentDue { get; set; } = 15250;
        public long Sequence { get; set; } = 0;
        public string BranchCode { get; set; } = "01";
        public Dictionary<string, (string Hash, PaymentReceiptDto Receipt)> Idempotency { get; } = new();
        public Dictionary<Guid, long> Payments { get; } = new();
        public HashSet<Guid> ReversedPayments { get; } = new();

        public Task<PaymentReceiptDto> ProcessPaymentAtomicallyAsync(
            Guid studentId,
            CreatePaymentRequest request,
            string requestHash,
            DateTimeOffset effectivePaidAt,
            CancellationToken cancellationToken = default)
        {
            if (Idempotency.TryGetValue(request.IdempotencyKey, out var existing))
            {
                if (existing.Hash != requestHash)
                    throw new IdempotencyConflictException(request.IdempotencyKey);
                return Task.FromResult(existing.Receipt);
            }

            if (request.Amount > CurrentDue)
                throw new PaymentExceedsDueException(request.Amount, CurrentDue);

            Sequence += 1;
            CurrentDue -= request.Amount;
            var receipt = new PaymentReceiptDto(
                Guid.NewGuid(),
                studentId,
                Guid.NewGuid(),
                request.BranchId,
                "Dhaka Main",
                $"{BranchCode}{Sequence:D8}",
                request.Amount,
                request.PaymentMethod,
                effectivePaidAt,
                CurrentDue);

            Idempotency[request.IdempotencyKey] = (requestHash, receipt);
            Payments[receipt.PaymentId] = receipt.Amount;
            return Task.FromResult(receipt);
        }

        public Task<PaymentReversalDto> ReversePaymentAtomicallyAsync(
            Guid paymentId,
            string reason,
            string? reversedBy,
            CancellationToken cancellationToken = default)
        {
            if (!Payments.TryGetValue(paymentId, out var amount))
                throw new KeyNotFoundException($"Payment '{paymentId}' was not found.");
            if (!ReversedPayments.Add(paymentId))
                throw new PaymentAlreadyReversedException(paymentId);

            CurrentDue += amount;
            return Task.FromResult(new PaymentReversalDto(
                Guid.NewGuid(),
                paymentId,
                "0100000001",
                amount,
                reason,
                DateTimeOffset.UtcNow,
                CurrentDue));
        }
    }

    [Fact]
    public async Task ProcessPaymentAsync_NormalPayment_GeneratesGapFreeReceipt()
    {
        var repo = new FakePaymentRepository { CurrentDue = 15250 };
        var sut = new PaymentService(repo);

        var receipt = await sut.ProcessPaymentAsync(
            Guid.NewGuid(),
            new CreatePaymentRequest(Guid.NewGuid(), 5000, null, "key-1"));

        Assert.Equal("0100000001", receipt.ReceiptNumber);
        Assert.Equal(5000L, receipt.Amount);
        Assert.Equal(10250L, receipt.RemainingDue);
    }

    [Fact]
    public async Task ProcessPaymentAsync_ExceedsDue_ThrowsPaymentExceedsDueException()
    {
        var repo = new FakePaymentRepository { CurrentDue = 1000 };
        var sut = new PaymentService(repo);

        await Assert.ThrowsAsync<PaymentExceedsDueException>(() =>
            sut.ProcessPaymentAsync(Guid.NewGuid(), new CreatePaymentRequest(Guid.NewGuid(), 4000, null, "key-2")));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-500)]
    public async Task ProcessPaymentAsync_NonPositiveAmount_ThrowsDomainException(long amount)
    {
        var sut = new PaymentService(new FakePaymentRepository());

        await Assert.ThrowsAsync<DomainException>(() =>
            sut.ProcessPaymentAsync(Guid.NewGuid(), new CreatePaymentRequest(Guid.NewGuid(), amount, null, "key-3")));
    }

    [Fact]
    public async Task ProcessPaymentAsync_FutureReceivedAt_ThrowsDomainException()
    {
        var sut = new PaymentService(new FakePaymentRepository());

        await Assert.ThrowsAsync<DomainException>(() =>
            sut.ProcessPaymentAsync(
                Guid.NewGuid(),
                new CreatePaymentRequest(Guid.NewGuid(), 1000, DateTimeOffset.UtcNow.AddHours(1), "key-4")));
    }

    [Fact]
    public async Task ProcessPaymentAsync_DuplicateIdempotencyKey_ReturnsSameReceipt_AndConflictThrows409()
    {
        var repo = new FakePaymentRepository { CurrentDue = 10000 };
        var sut = new PaymentService(repo);
        var studentId = Guid.NewGuid();
        var branchId = Guid.NewGuid();

        var first = await sut.ProcessPaymentAsync(studentId, new CreatePaymentRequest(branchId, 3000, null, "idem-1"));
        var second = await sut.ProcessPaymentAsync(studentId, new CreatePaymentRequest(branchId, 3000, null, "idem-1"));

        Assert.Equal(first.PaymentId, second.PaymentId);
        Assert.Equal(first.ReceiptNumber, second.ReceiptNumber);
        Assert.Equal(7000L, repo.CurrentDue);

        await Assert.ThrowsAsync<IdempotencyConflictException>(() =>
            sut.ProcessPaymentAsync(studentId, new CreatePaymentRequest(branchId, 4000, null, "idem-1")));
    }

    [Fact]
    public async Task ReversePaymentAsync_ValidAndDuplicateAndMissing_BehaveCorrectly()
    {
        var repo = new FakePaymentRepository { CurrentDue = 10000 };
        var sut = new PaymentService(repo);
        var payment = await sut.ProcessPaymentAsync(
            Guid.NewGuid(),
            new CreatePaymentRequest(Guid.NewGuid(), 4000, null, "pay-rev-1"));

        Assert.Equal(6000L, repo.CurrentDue);

        var reversal = await sut.ReversePaymentAsync(payment.PaymentId, new ReversePaymentRequest("Entered wrong amount"));
        Assert.Equal(10000L, reversal.NewDue);

        await Assert.ThrowsAsync<PaymentAlreadyReversedException>(() =>
            sut.ReversePaymentAsync(payment.PaymentId, new ReversePaymentRequest("Second attempt")));

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            sut.ReversePaymentAsync(Guid.NewGuid(), new ReversePaymentRequest("Missing")));

        await Assert.ThrowsAsync<DomainException>(() =>
            sut.ReversePaymentAsync(payment.PaymentId, new ReversePaymentRequest("   ")));
    }
}
