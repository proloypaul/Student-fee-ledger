using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StudentFeeLedger.Domain.Modules.Admin.Entities;
using StudentFeeLedger.Domain.Modules.Admission.Entities;
using StudentFeeLedger.Domain.Modules.Payments.Entities;
using StudentFeeLedger.Domain.Modules.Students.Entities;

namespace StudentFeeLedger.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedDatabaseAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("DatabaseSeeder");

        try
        {
            if (!await dbContext.Database.CanConnectAsync(cancellationToken))
            {
                logger.LogWarning("Skipping database seeding because PostgreSQL is not reachable.");
                return;
            }

            if (await dbContext.Branches.AnyAsync(cancellationToken))
            {
                return;
            }

            var branches = new[]
            {
                new Branch("01", "Dhaka Main", "Dhanmondi, Dhaka"),
                new Branch("02", "Chittagong", "GEC Circle, Chattogram"),
                new Branch("03", "Sylhet", "Zindabazar, Sylhet"),
                new Branch("04", "Rajshahi", "Shaheb Bazar, Rajshahi"),
                new Branch("05", "Khulna", "Shib Bari, Khulna")
            };
            dbContext.Branches.AddRange(branches);
            dbContext.BranchReceiptCounters.AddRange(branches.Select(b => new BranchReceiptCounter(b.Id, 0)));

            var programs = new[]
            {
                new Program("Web Development - Spring 2027", "Full-stack web engineering"),
                new Program("Data Science & AI", "Python, ML, and Analytics"),
                new Program("Mobile App Development", "Flutter & React Native"),
                new Program("Cloud & DevOps", "Docker, Kubernetes, and CI/CD"),
                new Program("Cyber Security Essentials", "Network and AppSec")
            };
            dbContext.Programs.AddRange(programs);

            var courses = new[]
            {
                new Course("Frontend Development", 15000),
                new Course("Backend Development", 20000),
                new Course("Database Design", 10000),
                new Course("Machine Learning", 25000),
                new Course("Cloud Architecture", 18000)
            };
            dbContext.Courses.AddRange(courses);

            for (var i = 0; i < programs.Length; i++)
            {
                dbContext.ProgramCourses.Add(new ProgramCourse(programs[i].Id, courses[i].Id));
                if (i == 0)
                {
                    dbContext.ProgramCourses.Add(new ProgramCourse(programs[0].Id, courses[1].Id));
                    dbContext.ProgramCourses.Add(new ProgramCourse(programs[0].Id, courses[2].Id));
                }
            }

            var studentsData = new[]
            {
                ("STU-2026-0001", "Rahim Ahmed", "01711000001"),
                ("STU-2026-0002", "Karim Hasan", "01711000002"),
                ("STU-2026-0003", "Nusrat Jahan", "01711000003"),
                ("STU-2026-0004", "Tasnim Akter", "01711000004"),
                ("STU-2026-0005", "Mahmudul Islam", "01711000005")
            };

            for (var i = 0; i < studentsData.Length; i++)
            {
                var (code, name, phone) = studentsData[i];
                var student = new Student(code, name, phone);
                var course = courses[i];
                var enrollment = new Enrollment(
                    student.Id,
                    branches[i].Id,
                    programs[i].Id,
                    course.Fee,
                    0m,
                    0L,
                    course.Fee);
                var snapshot = new EnrollmentCourse(
                    enrollment.Id,
                    course.Id,
                    course.Name,
                    course.Fee,
                    0L,
                    course.Fee);

                dbContext.Students.Add(student);
                dbContext.Enrollments.Add(enrollment);
                dbContext.EnrollmentCourses.Add(snapshot);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Seeded initial 5 branches, 5 programs, 5 courses, and 5 students.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database.");
        }
    }
}
