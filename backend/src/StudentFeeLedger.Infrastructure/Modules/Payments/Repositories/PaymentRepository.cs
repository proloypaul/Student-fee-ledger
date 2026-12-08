using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using StudentFeeLedger.Application.Modules.Payments.DTOs;
using StudentFeeLedger.Application.Modules.Payments.Interfaces;
using StudentFeeLedger.Domain.Modules.Payments.Entities;
using StudentFeeLedger.Domain.Modules.Payments.Exceptions;
using StudentFeeLedger.Infrastructure.Persistence;

namespace StudentFeeLedger.Infrastructure.Modules.Payments.Repositories;

public sealed class PaymentRepository : IPaymentRepository
{
    private const string PaymentScope = "POST_STUDENT_PAYMENT";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly ApplicationDbContext _dbContext;

    public PaymentRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<PaymentReceiptDto> ProcessPaymentAtomicallyAsync(
        Guid studentId,
        CreatePaymentRequest request,
        string requestHash,
        DateTimeOffset effectivePaidAt,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.ExecuteInTransactionAsync(async ct =>
        {
            // 1. Check idempotency record
            var existingIdempotency = await _dbContext.IdempotencyRecords
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.IdempotencyKey == request.IdempotencyKey && x.Scope == PaymentScope,
                    ct);

            if (existingIdempotency is not null)
            {
                if (!string.Equals(existingIdempotency.RequestHash, requestHash, StringComparison.Ordinal))
                {
                    throw new IdempotencyConflictException(request.IdempotencyKey);
                }

                var cached = JsonSerializer.Deserialize<PaymentReceiptDto>(existingIdempotency.ResponseBody, JsonOptions);
                if (cached is not null)
                {
                    return cached;
                }
            }

            // 2. Lock student's enrollment row using SELECT ... FOR UPDATE
            var enrollment = await _dbContext.Enrollments
                .FromSqlInterpolated($"SELECT * FROM enrollments WHERE \"StudentId\" = {studentId} FOR UPDATE")
                .FirstOrDefaultAsync(ct)
                ?? throw new KeyNotFoundException($"Enrollment for student '{studentId}' was not found.");

            // 3. Calculate latest due inside the transaction
            var validPaid = await _dbContext.Payments
                .Where(p => p.EnrollmentId == enrollment.Id && p.Reversal == null)
                .SumAsync(p => (long?)p.Amount, ct) ?? 0L;

            var currentDue = enrollment.TotalPayable - validPaid;
            if (request.Amount > currentDue)
            {
                throw new PaymentExceedsDueException(request.Amount, currentDue);
            }

            // 4. Lock branch and its receipt counter
            var branch = await _dbContext.Branches
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == request.BranchId, ct)
                ?? throw new KeyNotFoundException($"Branch '{request.BranchId}' was not found.");

            var counter = await _dbContext.BranchReceiptCounters
                .FromSqlInterpolated($"SELECT * FROM branch_receipt_counters WHERE \"BranchId\" = {request.BranchId} FOR UPDATE")
                .FirstOrDefaultAsync(ct)
                ?? throw new KeyNotFoundException($"Receipt counter for branch '{request.BranchId}' was not found.");

            var nextSeq = counter.IncrementAndGet();
            var receiptNumber = $"{branch.Code}{nextSeq:D8}";

            var payment = new Payment(
                enrollment.Id,
                branch.Id,
                request.Amount,
                receiptNumber,
                request.PaymentMethod,
                effectivePaidAt,
                request.Notes);

            var remainingDue = currentDue - request.Amount;

            var receiptDto = new PaymentReceiptDto(
                payment.Id,
                studentId,
                enrollment.Id,
                branch.Id,
                branch.Name,
                receiptNumber,
                payment.Amount,
                payment.PaymentMethod,
                payment.PaidAt,
                remainingDue);

            var idempotencyRecord = new IdempotencyRecord(
                request.IdempotencyKey,
                PaymentScope,
                requestHash,
                201,
                JsonSerializer.Serialize(receiptDto, JsonOptions),
                DateTimeOffset.UtcNow.AddDays(7));

            _dbContext.Payments.Add(payment);
            _dbContext.IdempotencyRecords.Add(idempotencyRecord);

            await _dbContext.SaveChangesAsync(ct);
            return receiptDto;
        }, cancellationToken);
    }

    public Task<PaymentReversalDto> ReversePaymentAtomicallyAsync(
        Guid paymentId,
        string reason,
        string? reversedBy,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.ExecuteInTransactionAsync(async ct =>
        {
            var paymentInfo = await _dbContext.Payments
                .AsNoTracking()
                .Where(p => p.Id == paymentId)
                .Select(p => new { p.Id, p.EnrollmentId })
                .FirstOrDefaultAsync(ct)
                ?? throw new KeyNotFoundException($"Payment '{paymentId}' was not found.");

            // Lock order: Enrollment -> Payment
            var enrollment = await _dbContext.Enrollments
                .FromSqlInterpolated($"SELECT * FROM enrollments WHERE \"Id\" = {paymentInfo.EnrollmentId} FOR UPDATE")
                .FirstOrDefaultAsync(ct)
                ?? throw new KeyNotFoundException($"Enrollment '{paymentInfo.EnrollmentId}' was not found.");

            var payment = await _dbContext.Payments
                .FromSqlInterpolated($"SELECT * FROM payments WHERE \"Id\" = {paymentId} FOR UPDATE")
                .FirstOrDefaultAsync(ct)
                ?? throw new KeyNotFoundException($"Payment '{paymentId}' was not found.");

            var alreadyReversed = await _dbContext.PaymentReversals
                .AnyAsync(r => r.PaymentId == paymentId, ct);

            if (alreadyReversed)
            {
                throw new PaymentAlreadyReversedException(paymentId);
            }

            var reversal = new PaymentReversal(payment.Id, reason, reversedBy);
            _dbContext.PaymentReversals.Add(reversal);
            await _dbContext.SaveChangesAsync(ct);

            var validPaid = await _dbContext.Payments
                .Where(p => p.EnrollmentId == enrollment.Id && p.Reversal == null)
                .SumAsync(p => (long?)p.Amount, ct) ?? 0L;

            var newDue = enrollment.TotalPayable - validPaid;

            return new PaymentReversalDto(
                reversal.Id,
                payment.Id,
                payment.ReceiptNumber,
                payment.Amount,
                reversal.Reason,
                reversal.ReversedAt,
                newDue);
        }, cancellationToken);
    }
}
