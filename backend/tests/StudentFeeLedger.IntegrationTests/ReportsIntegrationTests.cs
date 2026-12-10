using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using StudentFeeLedger.Application.Common.Models;
using StudentFeeLedger.Application.Modules.Admin.DTOs;
using StudentFeeLedger.Application.Modules.Admission.DTOs;
using StudentFeeLedger.Application.Modules.Payments.DTOs;
using StudentFeeLedger.Application.Modules.Reports.DTOs;
using StudentFeeLedger.Application.Modules.Reports.Services;

namespace StudentFeeLedger.IntegrationTests;

public sealed class ReportsIntegrationTests : IClassFixture<IntegrationTestWebAppFactory>
{
    private readonly IntegrationTestWebAppFactory _factory;

    public ReportsIntegrationTests(IntegrationTestWebAppFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Reports_ReturnPaymentReversalAndOutstandingDueValues()
    {
        using var client = _factory.CreateClient();
        var suffix = Random.Shared.Next(10, 99).ToString();

        var branchResponse = await client.PostAsJsonAsync(
            "/api/branches",
            new CreateBranchRequest(suffix, $"Report Branch {suffix}"));
        branchResponse.EnsureSuccessStatusCode();
        var branch = (await branchResponse.Content.ReadFromJsonAsync<ApiResponse<BranchDto>>())!.Data!;

        var programResponse = await client.PostAsJsonAsync(
            "/api/programs",
            new CreateProgramRequest(
                $"Report Program {suffix}",
                null,
                null,
                null,
                [new CreateProgramCourseRequest("Report Course", 10000)]));
        programResponse.EnsureSuccessStatusCode();
        var program = (await programResponse.Content.ReadFromJsonAsync<ApiResponse<ProgramDto>>())!.Data!;

        var admissionResponse = await client.PostAsJsonAsync(
            "/api/students",
            new AdmitStudentRequest(
                "Report Student",
                $"017{Random.Shared.Next(10000000, 99999999)}",
                program.ProgramId,
                branch.BranchId,
                [program.Courses[0].CourseId],
                0m,
                IdempotencyKey: $"report-admission-{Guid.NewGuid():N}"));
        admissionResponse.EnsureSuccessStatusCode();
        var admission = (await admissionResponse.Content.ReadFromJsonAsync<ApiResponse<AdmitStudentResponse>>())!.Data!;

        var paymentResponse = await client.PostAsJsonAsync(
            $"/api/students/{admission.StudentId}/payments",
            new CreatePaymentRequest(branch.BranchId, 3000, null, $"report-payment-{Guid.NewGuid():N}"));
        Assert.Equal(HttpStatusCode.Created, paymentResponse.StatusCode);

        var date = BangladeshTimeZoneHelper.GetCurrentDhakaDate().ToString("yyyy-MM-dd");
        var dailyResponse = await client.GetAsync(
            $"/api/branches/{branch.BranchId}/collections?date={date}&page=1&pageSize=50");
        dailyResponse.EnsureSuccessStatusCode();
        var daily = (await dailyResponse.Content.ReadFromJsonAsync<ApiResponse<DailyCollectionReportDto>>())!.Data!;

        Assert.Equal(3000L, daily.TotalPayments);
        Assert.Equal(0L, daily.TotalReversals);
        Assert.Equal(3000L, daily.NetCollection);
        Assert.Single(daily.Payments);

        var dueResponse = await client.GetAsync($"/api/branches/{branch.BranchId}/due-report");
        dueResponse.EnsureSuccessStatusCode();
        var due = (await dueResponse.Content.ReadFromJsonAsync<ApiResponse<BranchDueReportDto>>())!.Data!;

        Assert.Equal(1, due.TotalStudents);
        Assert.Equal(7000L, due.TotalDue);
        var programDue = Assert.Single(due.Programs);
        Assert.Equal(7000L, programDue.TotalDue);
    }

    [Fact]
    public async Task Reversal_IsReflectedInDailyReportAndDueReport()
    {
        using var client = _factory.CreateClient();
        var suffix = Random.Shared.Next(10, 99).ToString();

        var branchResponse = await client.PostAsJsonAsync(
            "/api/branches",
            new CreateBranchRequest(suffix, $"Reversal Branch {suffix}"));
        branchResponse.EnsureSuccessStatusCode();
        var branch = (await branchResponse.Content.ReadFromJsonAsync<ApiResponse<BranchDto>>())!.Data!;

        var programResponse = await client.PostAsJsonAsync(
            "/api/programs",
            new CreateProgramRequest(
                $"Reversal Program {suffix}",
                null,
                null,
                null,
                [new CreateProgramCourseRequest("Reversal Course", 8000)]));
        programResponse.EnsureSuccessStatusCode();
        var program = (await programResponse.Content.ReadFromJsonAsync<ApiResponse<ProgramDto>>())!.Data!;

        var admissionResponse = await client.PostAsJsonAsync(
            "/api/students",
            new AdmitStudentRequest(
                "Reversal Student",
                $"018{Random.Shared.Next(10000000, 99999999)}",
                program.ProgramId,
                branch.BranchId,
                [program.Courses[0].CourseId],
                0m,
                IdempotencyKey: $"reversal-admission-{Guid.NewGuid():N}"));
        admissionResponse.EnsureSuccessStatusCode();
        var admission = (await admissionResponse.Content.ReadFromJsonAsync<ApiResponse<AdmitStudentResponse>>())!.Data!;

        var paymentResponse = await client.PostAsJsonAsync(
            $"/api/students/{admission.StudentId}/payments",
            new CreatePaymentRequest(branch.BranchId, 2000, null, $"reversal-payment-{Guid.NewGuid():N}"));
        paymentResponse.EnsureSuccessStatusCode();
        var payment = (await paymentResponse.Content.ReadFromJsonAsync<ApiResponse<PaymentReceiptDto>>())!.Data!;

        var reversalResponse = await client.PostAsJsonAsync(
            $"/api/payments/{payment.PaymentId}/reversal",
            new ReversePaymentRequest("Integration test reversal"));
        Assert.Equal(HttpStatusCode.Created, reversalResponse.StatusCode);

        var date = BangladeshTimeZoneHelper.GetCurrentDhakaDate().ToString("yyyy-MM-dd");
        var dailyResponse = await client.GetAsync($"/api/branches/{branch.BranchId}/collections?date={date}");
        dailyResponse.EnsureSuccessStatusCode();
        var daily = (await dailyResponse.Content.ReadFromJsonAsync<ApiResponse<DailyCollectionReportDto>>())!.Data!;

        Assert.Equal(2000L, daily.TotalPayments);
        Assert.Equal(2000L, daily.TotalReversals);
        Assert.Equal(0L, daily.NetCollection);

        var dueResponse = await client.GetAsync($"/api/branches/{branch.BranchId}/due-report");
        dueResponse.EnsureSuccessStatusCode();
        var due = (await dueResponse.Content.ReadFromJsonAsync<ApiResponse<BranchDueReportDto>>())!.Data!;

        Assert.Equal(8000L, due.TotalDue);
    }
}
