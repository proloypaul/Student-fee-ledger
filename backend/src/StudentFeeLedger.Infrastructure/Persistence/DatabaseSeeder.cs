using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StudentFeeLedger.Domain.Modules.Admin.Entities;
using StudentFeeLedger.Domain.Modules.Admission.Entities;
using StudentFeeLedger.Domain.Modules.Payments.Entities;
using StudentFeeLedger.Domain.Modules.Students.Entities;

namespace StudentFeeLedger.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    private const int TargetCount = 10;

    public static async Task SeedDatabaseAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var serviceProvider = scope.ServiceProvider;
        var environment = serviceProvider.GetRequiredService<IHostEnvironment>();
        var logger = serviceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("DatabaseSeeder");

        if (!environment.IsDevelopment())
        {
            logger.LogDebug("Skipping development data seeding for environment {Environment}.", environment.EnvironmentName);
            return;
        }

        var dbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();

        try
        {
            if (!await dbContext.Database.CanConnectAsync(cancellationToken))
            {
                logger.LogWarning("Skipping development data seeding because PostgreSQL is not reachable.");
                return;
            }

            var branches = await dbContext.Branches.OrderBy(x => x.Code).ToListAsync(cancellationToken);
            var programs = await dbContext.Programs.OrderBy(x => x.CreatedAt).ToListAsync(cancellationToken);
            var courses = await dbContext.Courses.OrderBy(x => x.CreatedAt).ToListAsync(cancellationToken);
            var students = await dbContext.Students.OrderBy(x => x.CreatedAt).ToListAsync(cancellationToken);

            AddBranches(dbContext, branches);
            AddPrograms(dbContext, programs);
            AddCourses(dbContext, courses);
            await dbContext.SaveChangesAsync(cancellationToken);

            await AddMissingBranchCountersAsync(dbContext, branches, cancellationToken);
            await AddProgramCoursesAsync(dbContext, programs, courses, cancellationToken);

            AddStudents(dbContext, students);
            await dbContext.SaveChangesAsync(cancellationToken);

            var enrollments = await AddEnrollmentsAsync(dbContext, branches, programs, courses, students, cancellationToken);
            await AddEnrollmentCoursesAsync(dbContext, enrollments, courses, cancellationToken);
            await AddPaymentsAsync(dbContext, enrollments, cancellationToken);
            await AddPaymentReversalsAsync(dbContext, cancellationToken);
            await AddIdempotencyRecordsAsync(dbContext, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            logger.LogInformation(
                "Development seed completed. Counts: branches={Branches}, programs={Programs}, courses={Courses}, programCourses={ProgramCourses}, students={Students}, enrollments={Enrollments}, enrollmentCourses={EnrollmentCourses}, payments={Payments}, reversals={Reversals}, counters={Counters}, idempotencyRecords={IdempotencyRecords}.",
                await dbContext.Branches.CountAsync(cancellationToken),
                await dbContext.Programs.CountAsync(cancellationToken),
                await dbContext.Courses.CountAsync(cancellationToken),
                await dbContext.ProgramCourses.CountAsync(cancellationToken),
                await dbContext.Students.CountAsync(cancellationToken),
                await dbContext.Enrollments.CountAsync(cancellationToken),
                await dbContext.EnrollmentCourses.CountAsync(cancellationToken),
                await dbContext.Payments.CountAsync(cancellationToken),
                await dbContext.PaymentReversals.CountAsync(cancellationToken),
                await dbContext.BranchReceiptCounters.CountAsync(cancellationToken),
                await dbContext.IdempotencyRecords.CountAsync(cancellationToken));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding development data.");
        }
    }

    private static void AddBranches(ApplicationDbContext dbContext, List<Branch> branches)
    {
        var existingCodes = branches.Select(x => x.Code).ToHashSet(StringComparer.OrdinalIgnoreCase);
        for (var index = 1; branches.Count < TargetCount; index++)
        {
            var code = index.ToString("D2");
            if (!existingCodes.Add(code))
                continue;

            var branch = new Branch(code, $"Development Branch {code}", $"Development address {code}");
            branches.Add(branch);
            dbContext.Branches.Add(branch);
        }
    }

    private static void AddPrograms(ApplicationDbContext dbContext, List<Program> programs)
    {
        for (var index = programs.Count + 1; programs.Count < TargetCount; index++)
        {
            var program = new Program(
                $"Development Program {index:D2}",
                "Seeded development program",
                DateTimeOffset.UtcNow.AddMonths(-1));
            programs.Add(program);
            dbContext.Programs.Add(program);
        }
    }

    private static void AddCourses(ApplicationDbContext dbContext, List<Course> courses)
    {
        var existingCodes = courses.Select(x => x.Code).ToHashSet(StringComparer.OrdinalIgnoreCase);
        for (var index = 1; courses.Count < TargetCount; index++)
        {
            var code = $"DEV-CRS-{index:D2}";
            if (!existingCodes.Add(code))
                continue;

            var course = new Course($"Development Course {index:D2}", 10000 + (index * 1000), code);
            courses.Add(course);
            dbContext.Courses.Add(course);
        }
    }

    private static async Task AddMissingBranchCountersAsync(
        ApplicationDbContext dbContext,
        IReadOnlyList<Branch> branches,
        CancellationToken cancellationToken)
    {
        var counterBranchIds = await dbContext.BranchReceiptCounters
            .Select(x => x.BranchId)
            .ToHashSetAsync(cancellationToken);

        foreach (var branch in branches.Where(x => !counterBranchIds.Contains(x.Id)))
            dbContext.BranchReceiptCounters.Add(new BranchReceiptCounter(branch.Id));
    }

    private static async Task AddProgramCoursesAsync(
        ApplicationDbContext dbContext,
        IReadOnlyList<Program> programs,
        IReadOnlyList<Course> courses,
        CancellationToken cancellationToken)
    {
        var existingPairs = await dbContext.ProgramCourses
            .Select(x => new { x.ProgramId, x.CourseId })
            .ToListAsync(cancellationToken);
        var pairKeys = existingPairs.Select(x => (x.ProgramId, x.CourseId)).ToHashSet();

        for (var index = 0; pairKeys.Count < TargetCount; index++)
        {
            var pair = (programs[index % programs.Count].Id, courses[index % courses.Count].Id);
            if (!pairKeys.Add(pair))
                continue;

            dbContext.ProgramCourses.Add(new ProgramCourse(pair.Item1, pair.Item2));
        }
    }

    private static void AddStudents(ApplicationDbContext dbContext, List<Student> students)
    {
        var existingCodes = students.Select(x => x.StudentCode).ToHashSet(StringComparer.OrdinalIgnoreCase);
        for (var index = 1; students.Count < TargetCount; index++)
        {
            var code = $"DEV-STU-{index:D2}";
            if (!existingCodes.Add(code))
                continue;

            var student = new Student(
                code,
                $"Development Student {index:D2}",
                $"017100000{index:D2}",
                $"dev.student{index:D2}@example.test");
            students.Add(student);
            dbContext.Students.Add(student);
        }
    }

    private static async Task<List<Enrollment>> AddEnrollmentsAsync(
        ApplicationDbContext dbContext,
        IReadOnlyList<Branch> branches,
        IReadOnlyList<Program> programs,
        IReadOnlyList<Course> courses,
        IReadOnlyList<Student> students,
        CancellationToken cancellationToken)
    {
        var enrollments = await dbContext.Enrollments.OrderBy(x => x.CreatedAt).ToListAsync(cancellationToken);
        for (var index = enrollments.Count; enrollments.Count < TargetCount; index++)
        {
            var course = courses[index % courses.Count];
            var enrollment = new Enrollment(
                students[index % students.Count].Id,
                branches[index % branches.Count].Id,
                programs[index % programs.Count].Id,
                course.Fee,
                0m,
                0L,
                course.Fee);
            enrollments.Add(enrollment);
            dbContext.Enrollments.Add(enrollment);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return enrollments;
    }

    private static async Task AddEnrollmentCoursesAsync(
        ApplicationDbContext dbContext,
        IReadOnlyList<Enrollment> enrollments,
        IReadOnlyList<Course> courses,
        CancellationToken cancellationToken)
    {
        var enrollmentIds = await dbContext.EnrollmentCourses
            .Select(x => x.EnrollmentId)
            .ToHashSetAsync(cancellationToken);

        for (var index = 0; index < enrollments.Count; index++)
        {
            var enrollment = enrollments[index];
            if (enrollmentIds.Contains(enrollment.Id))
                continue;

            var course = courses[index % courses.Count];
            dbContext.EnrollmentCourses.Add(new EnrollmentCourse(
                enrollment.Id,
                course.Id,
                course.Name,
                course.Fee,
                0L,
                course.Fee));
        }
    }

    private static async Task AddPaymentsAsync(
        ApplicationDbContext dbContext,
        IReadOnlyList<Enrollment> enrollments,
        CancellationToken cancellationToken)
    {
        var enrollmentIdsWithPayments = await dbContext.Payments
            .Select(x => x.EnrollmentId)
            .ToHashSetAsync(cancellationToken);
        var counters = await dbContext.BranchReceiptCounters.ToDictionaryAsync(x => x.BranchId, cancellationToken);
        var branchCodes = await dbContext.Branches.ToDictionaryAsync(x => x.Id, x => x.Code, cancellationToken);

        foreach (var enrollment in enrollments.Where(x => !enrollmentIdsWithPayments.Contains(x.Id)))
        {
            var amount = Math.Min(1000L, enrollment.TotalPayable);
            if (amount <= 0 || !counters.TryGetValue(enrollment.BranchId, out var counter))
                continue;

            var sequence = counter.IncrementAndGet();
            dbContext.Payments.Add(new Payment(
                enrollment.Id,
                enrollment.BranchId,
                amount,
                $"{branchCodes[enrollment.BranchId]}{sequence:D8}",
                "Cash",
                DateTimeOffset.UtcNow.AddDays(-1)));
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static async Task AddPaymentReversalsAsync(
        ApplicationDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var reversedPaymentIds = await dbContext.PaymentReversals
            .Select(x => x.PaymentId)
            .ToHashSetAsync(cancellationToken);
        var reversalCount = reversedPaymentIds.Count;
        var payments = await dbContext.Payments.OrderBy(x => x.CreatedAt).ToListAsync(cancellationToken);

        foreach (var payment in payments.Where(x => !reversedPaymentIds.Contains(x.Id)))
        {
            if (reversalCount >= TargetCount)
                break;

            dbContext.PaymentReversals.Add(new PaymentReversal(
                payment.Id,
                "Development seed reversal",
                "development-seed"));
            reversalCount++;
        }
    }

    private static async Task AddIdempotencyRecordsAsync(
        ApplicationDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var existingKeys = await dbContext.IdempotencyRecords
            .Where(x => x.Scope == "DEV_SEED")
            .Select(x => x.IdempotencyKey)
            .ToHashSetAsync(cancellationToken);

        for (var index = 1; existingKeys.Count < TargetCount; index++)
        {
            var key = $"DEV-SEED-IDEMPOTENCY-{index:D2}";
            if (!existingKeys.Add(key))
                continue;

            dbContext.IdempotencyRecords.Add(new IdempotencyRecord(
                key,
                "DEV_SEED",
                $"development-seed-hash-{index:D2}",
                200,
                "{}",
                DateTimeOffset.UtcNow.AddYears(1)));
        }
    }
}
