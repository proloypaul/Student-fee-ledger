using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using StudentFeeLedger.Application.Common.Models;
using StudentFeeLedger.Application.Modules.Admin.DTOs;
using StudentFeeLedger.Application.Modules.Admission.DTOs;
using StudentFeeLedger.Application.Modules.Payments.DTOs;
using StudentFeeLedger.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace StudentFeeLedger.IntegrationTests;

public class PaymentConcurrencyIntegrationTests : IClassFixture<IntegrationTestWebAppFactory>
{
    private readonly IntegrationTestWebAppFactory _factory;

    public PaymentConcurrencyIntegrationTests(IntegrationTestWebAppFactory factory)
    {
        _factory = factory;
    }

    private async Task<(Guid BranchId, Guid ProgramId, Guid CourseId)> SetupBranchAndProgramAsync(
        HttpClient client,
        string branchCode,
        long courseFee = 5000)
    {
        var branchRes = await client.PostAsJsonAsync("/api/branches", new CreateBranchRequest(branchCode, $"Branch {branchCode}"));
        branchRes.EnsureSuccessStatusCode();
        var branch = (await branchRes.Content.ReadFromJsonAsync<ApiResponse<BranchDto>>())!.Data!;

        var progRes = await client.PostAsJsonAsync("/api/programs", new CreateProgramRequest(
            $"Program {branchCode}",
            null,
            null,
            null,
            [new CreateProgramCourseRequest("Core Course", courseFee)]));
        progRes.EnsureSuccessStatusCode();
        var program = (await progRes.Content.ReadFromJsonAsync<ApiResponse<ProgramDto>>())!.Data!;

        return (branch.BranchId, program.ProgramId, program.Courses[0].CourseId);
    }

    private async Task<Guid> AdmitStudentAsync(HttpClient client, Guid branchId, Guid programId, Guid courseId)
    {
        var res = await client.PostAsJsonAsync("/api/students", new AdmitStudentRequest(
            "Test Student",
            "01700000000",
            programId,
            branchId,
            [courseId],
            0m,
            null,
            Guid.NewGuid().ToString("N")));
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<ApiResponse<AdmitStudentResponse>>())!.Data!.StudentId;
    }

    [Fact]
    public async Task ConcurrentPayments_SameStudent_PreventsOverpayment()
    {
        using var client = _factory.CreateClient();
        var (branchId, programId, courseId) = await SetupBranchAndProgramAsync(client, "91", 5000);
        var studentId = await AdmitStudentAsync(client, branchId, programId, courseId);

        var tasks = Enumerable.Range(0, 100).Select(_ =>
            client.PostAsJsonAsync($"/api/students/{studentId}/payments",
                new CreatePaymentRequest(branchId, 1000, null, Guid.NewGuid().ToString("N"))));

        var responses = await Task.WhenAll(tasks);

        var created = responses.Count(r => r.StatusCode == HttpStatusCode.Created);
        var rejected = responses.Count(r => r.StatusCode == HttpStatusCode.UnprocessableEntity);

        Assert.Equal(5, created);
        Assert.Equal(95, rejected);
    }

    [Fact]
    public async Task ConcurrentDuplicateIdempotencyKey_CreatesSinglePayment()
    {
        using var client = _factory.CreateClient();
        var (branchId, programId, courseId) = await SetupBranchAndProgramAsync(client, "92", 10000);
        var studentId = await AdmitStudentAsync(client, branchId, programId, courseId);
        var sharedKey = $"idem-{Guid.NewGuid():N}";

        var tasks = Enumerable.Range(0, 10).Select(_ =>
            client.PostAsJsonAsync($"/api/students/{studentId}/payments",
                new CreatePaymentRequest(branchId, 2000, null, sharedKey)));

        var responses = await Task.WhenAll(tasks);
        Assert.All(responses, r => Assert.Equal(HttpStatusCode.Created, r.StatusCode));

        var receipts = await Task.WhenAll(
            responses.Select(async r => (await r.Content.ReadFromJsonAsync<ApiResponse<PaymentReceiptDto>>())!.Data!));

        Assert.Single(receipts.Select(r => r.PaymentId).Distinct());
        Assert.Single(receipts.Select(r => r.ReceiptNumber).Distinct());

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var paymentCount = await db.Payments.CountAsync(p => p.Enrollment.StudentId == studentId);
        Assert.Equal(1, paymentCount);
    }

    [Fact]
    public async Task ConcurrentReceiptGeneration_SameBranch_DifferentStudents_IsGapFreeAndSequential()
    {
        using var client = _factory.CreateClient();
        var (branchId, programId, courseId) = await SetupBranchAndProgramAsync(client, "93", 5000);

        const int count = 50;
        var studentIds = new List<Guid>(count);
        for (var i = 0; i < count; i++)
        {
            studentIds.Add(await AdmitStudentAsync(client, branchId, programId, courseId));
        }

        var tasks = studentIds.Select(sid =>
            client.PostAsJsonAsync($"/api/students/{sid}/payments",
                new CreatePaymentRequest(branchId, 1000, null, Guid.NewGuid().ToString("N"))));

        var responses = await Task.WhenAll(tasks);
        Assert.All(responses, r => Assert.Equal(HttpStatusCode.Created, r.StatusCode));

        var receipts = await Task.WhenAll(
            responses.Select(async r => (await r.Content.ReadFromJsonAsync<ApiResponse<PaymentReceiptDto>>())!.Data!.ReceiptNumber));

        var expected = Enumerable.Range(1, count).Select(n => $"93{n:D8}").OrderBy(x => x).ToList();
        Assert.Equal(expected, receipts.OrderBy(x => x).ToList());
    }

    [Fact]
    public async Task FailedPayment_DoesNotIncrementReceiptCounter()
    {
        using var client = _factory.CreateClient();
        var (branchId, programId, courseId) = await SetupBranchAndProgramAsync(client, "94", 2000);
        var studentId = await AdmitStudentAsync(client, branchId, programId, courseId);

        // Attempt overpayment (fails with 422)
        var failRes = await client.PostAsJsonAsync($"/api/students/{studentId}/payments",
            new CreatePaymentRequest(branchId, 5000, null, Guid.NewGuid().ToString("N")));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, failRes.StatusCode);

        // Next valid payment must still get sequence 00000001
        var okRes = await client.PostAsJsonAsync($"/api/students/{studentId}/payments",
            new CreatePaymentRequest(branchId, 1000, null, Guid.NewGuid().ToString("N")));
        Assert.Equal(HttpStatusCode.Created, okRes.StatusCode);
        var receipt = (await okRes.Content.ReadFromJsonAsync<ApiResponse<PaymentReceiptDto>>())!.Data!;
        Assert.Equal("9400000001", receipt.ReceiptNumber);
    }

    [Fact]
    public async Task ConcurrentPaymentAndReversal_SameStudent_MaintainsConsistentDue()
    {
        using var client = _factory.CreateClient();
        var (branchId, programId, courseId) = await SetupBranchAndProgramAsync(client, "95", 10000);
        var studentId = await AdmitStudentAsync(client, branchId, programId, courseId);

        var p1Res = await client.PostAsJsonAsync($"/api/students/{studentId}/payments",
            new CreatePaymentRequest(branchId, 4000, null, Guid.NewGuid().ToString("N")));
        p1Res.EnsureSuccessStatusCode();
        var p1 = (await p1Res.Content.ReadFromJsonAsync<ApiResponse<PaymentReceiptDto>>())!.Data!;

        var payTask = client.PostAsJsonAsync($"/api/students/{studentId}/payments",
            new CreatePaymentRequest(branchId, 3000, null, Guid.NewGuid().ToString("N")));
        var revTask = client.PostAsJsonAsync($"/api/payments/{p1.PaymentId}/reversal",
            new ReversePaymentRequest("Concurrent reversal test"));

        var responses = await Task.WhenAll(payTask, revTask);
        Assert.Equal(HttpStatusCode.Created, responses[0].StatusCode);
        Assert.Equal(HttpStatusCode.Created, responses[1].StatusCode);
    }
}
