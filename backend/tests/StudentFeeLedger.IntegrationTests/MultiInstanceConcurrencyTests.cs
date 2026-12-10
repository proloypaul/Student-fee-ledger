using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using StudentFeeLedger.Application.Common.Models;
using StudentFeeLedger.Application.Modules.Admin.DTOs;
using StudentFeeLedger.Application.Modules.Admission.DTOs;
using StudentFeeLedger.Application.Modules.Payments.DTOs;

namespace StudentFeeLedger.IntegrationTests;

public class MultiInstanceConcurrencyTests : IClassFixture<IntegrationTestWebAppFactory>
{
    private readonly IntegrationTestWebAppFactory _factory;

    public MultiInstanceConcurrencyTests(IntegrationTestWebAppFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task TwoBackendInstances_SamePostgresAndRedis_PreventOverpaymentAndDuplicateReceipts()
    {
        using var instance1 = _factory.WithWebHostBuilder(_ => { });
        using var instance2 = _factory.WithWebHostBuilder(_ => { });
        using var client1 = instance1.CreateClient();
        using var client2 = instance2.CreateClient();

        var branchRes = await client1.PostAsJsonAsync("/api/branches", new CreateBranchRequest("96", "Multi-Instance Branch"));
        branchRes.EnsureSuccessStatusCode();
        var branchId = (await branchRes.Content.ReadFromJsonAsync<ApiResponse<BranchDto>>())!.Data!.BranchId;

        var progRes = await client1.PostAsJsonAsync("/api/programs", new CreateProgramRequest(
            "Multi-Instance Program", null, null, null, [new CreateProgramCourseRequest("Course", 4000)]));
        progRes.EnsureSuccessStatusCode();
        var program = (await progRes.Content.ReadFromJsonAsync<ApiResponse<ProgramDto>>())!.Data!;

        var admitRes = await client1.PostAsJsonAsync("/api/students", new AdmitStudentRequest(
            "Multi Student", "01799999999", program.ProgramId, branchId, [program.Courses[0].CourseId], 0m));
        admitRes.EnsureSuccessStatusCode();
        var studentId = (await admitRes.Content.ReadFromJsonAsync<ApiResponse<AdmitStudentResponse>>())!.Data!.StudentId;

        var tasks = Enumerable.Range(0, 10).Select(i =>
        {
            var client = i % 2 == 0 ? client1 : client2;
            return client.PostAsJsonAsync($"/api/students/{studentId}/payments",
                new CreatePaymentRequest(branchId, 1000, null, Guid.NewGuid().ToString("N")));
        });

        var responses = await Task.WhenAll(tasks);
        var created = responses.Where(r => r.StatusCode == HttpStatusCode.Created).ToList();
        var rejected = responses.Count(r => r.StatusCode == HttpStatusCode.UnprocessableEntity);

        Assert.Equal(4, created.Count);
        Assert.Equal(6, rejected);

        var receipts = await Task.WhenAll(
            created.Select(async r => (await r.Content.ReadFromJsonAsync<ApiResponse<PaymentReceiptDto>>())!.Data!.ReceiptNumber));
        Assert.Equal(4, receipts.Distinct().Count());
    }
}
