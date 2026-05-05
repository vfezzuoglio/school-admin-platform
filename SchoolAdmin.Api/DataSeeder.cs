using Microsoft.AspNetCore.Identity;
using SchoolAdmin.Core.Entities;
using SchoolAdmin.Core.Enums;
using SchoolAdmin.Infrastructure.Data;

namespace SchoolAdmin.Api;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var db = services.GetRequiredService<AppDbContext>();

        // Skip if already seeded
        if (db.Observations.Any()) return;

        // Ensure roles exist
        foreach (var role in new[] { "Admin", "Principal", "Teacher" })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        // Create teachers
        var teachers = new[]
        {
            new AppUser { UserName = "jsmith@school.com", Email = "jsmith@school.com", FullName = "James Smith", Department = "Science", HireDate = new DateTime(2019, 8, 15, 0, 0, 0, DateTimeKind.Utc) },
            new AppUser { UserName = "mlopez@school.com", Email = "mlopez@school.com", FullName = "Maria Lopez", Department = "English", HireDate = new DateTime(2021, 8, 20, 0, 0, 0, DateTimeKind.Utc) },
            new AppUser { UserName = "dpatel@school.com", Email = "dpatel@school.com", FullName = "Dev Patel", Department = "History", HireDate = new DateTime(2020, 9, 1, 0, 0, 0, DateTimeKind.Utc) },
        };

        foreach (var teacher in teachers)
        {
            if (await userManager.FindByEmailAsync(teacher.Email) == null)
            {
                await userManager.CreateAsync(teacher, "Admin1234!");
                await userManager.AddToRoleAsync(teacher, "Teacher");
            }
        }

        // Get all users for seeding observations
        var admin = await userManager.FindByEmailAsync("admin@school.com");
        if (admin == null) return;

        var james = await userManager.FindByEmailAsync("jsmith@school.com");
        var maria = await userManager.FindByEmailAsync("mlopez@school.com");
        var dev = await userManager.FindByEmailAsync("dpatel@school.com");
        var emily = await userManager.FindByEmailAsync("teacher@school.com");

        if (db.Observations.Any()) return;

        // Seed observations
        var observations = new[]
        {
            new Observation
            {
                Id = Guid.NewGuid(),
                ObserverId = admin.Id,
                TeacherId = james!.Id,
                ObservationDate = new DateTime(2026, 4, 10, 9, 0, 0, DateTimeKind.Utc),
                Subject = "Biology",
                GradeLevel = "11th Grade",
                StudentCount = 28,
                Status = ObservationStatus.Acknowledged,
                InstructionRating = 4,
                EngagementRating = 3,
                ClassroomManagementRating = 4,
                ProfessionalPracticeRating = 4,
                Strengths = "Exceptional use of laboratory simulations to reinforce cellular biology concepts. Students were highly engaged with hands-on dissection activities.",
                AreasForGrowth = "Pacing during lecture portions could be adjusted to allow more student processing time.",
                NextSteps = "Incorporate think-pair-share moments every 10 minutes during direct instruction.",
            },
            new Observation
            {
                Id = Guid.NewGuid(),
                ObserverId = admin.Id,
                TeacherId = maria!.Id,
                ObservationDate = new DateTime(2026, 4, 15, 10, 30, 0, DateTimeKind.Utc),
                Subject = "AP Literature",
                GradeLevel = "12th Grade",
                StudentCount = 22,
                Status = ObservationStatus.Submitted,
                InstructionRating = 4,
                EngagementRating = 4,
                ClassroomManagementRating = 3,
                ProfessionalPracticeRating = 4,
                Strengths = "Socratic seminar was masterfully facilitated. Students demonstrated deep textual analysis and respectful academic discourse.",
                AreasForGrowth = "A few students dominated discussion while others remained disengaged. Consider structured participation strategies.",
                NextSteps = "Use talking chips or discussion roles to ensure equitable participation in next seminar.",
            },
            new Observation
            {
                Id = Guid.NewGuid(),
                ObserverId = admin.Id,
                TeacherId = dev!.Id,
                ObservationDate = new DateTime(2026, 4, 22, 13, 0, 0, DateTimeKind.Utc),
                Subject = "US History",
                GradeLevel = "10th Grade",
                StudentCount = 30,
                Status = ObservationStatus.Draft,
                InstructionRating = 3,
                EngagementRating = 3,
                ClassroomManagementRating = 3,
                ProfessionalPracticeRating = 3,
                Strengths = "Clear lesson structure with well-organized primary source documents. Students showed good understanding of historical context.",
                AreasForGrowth = "Differentiation for struggling readers needs attention. Several students appeared lost during document analysis.",
                NextSteps = "Provide graphic organizers and sentence starters for document-based question responses.",
            },
            new Observation
            {
                Id = Guid.NewGuid(),
                ObserverId = admin.Id,
                TeacherId = emily!.Id,
                ObservationDate = new DateTime(2026, 5, 1, 9, 0, 0, DateTimeKind.Utc),
                Subject = "Geometry",
                GradeLevel = "9th Grade",
                StudentCount = 26,
                Status = ObservationStatus.Draft,
                InstructionRating = 3,
                EngagementRating = 3,
                ClassroomManagementRating = 4,
                ProfessionalPracticeRating = 3,
                Strengths = "Strong classroom routines and transitions. Students entered and began warm-up activity independently.",
                AreasForGrowth = "Higher-order questioning could be incorporated more frequently to push student thinking beyond procedural understanding.",
                NextSteps = "Develop a bank of open-ended probing questions for geometry proofs unit.",
            },
        };

        db.Observations.AddRange(observations);

        // Seed goals
        var goals = new[]
        {
            new Goal
            {
                Id = Guid.NewGuid(),
                UserId = james.Id,
                Title = "Implement differentiated instruction strategies",
                Description = "Develop and use tiered assignments in at least 3 units to address varied learning levels in Biology classes.",
                Category = GoalCategory.Instruction,
                Status = GoalStatus.InProgress,
                ProgressPercent = 50,
                DueDate = new DateTime(2026, 6, 15, 0, 0, 0, DateTimeKind.Utc),
            },
            new Goal
            {
                Id = Guid.NewGuid(),
                UserId = maria.Id,
                Title = "Complete AP Literature certification",
                Description = "Attend College Board AP Summer Institute and complete all required modules for AP Literature certification.",
                Category = GoalCategory.ProfessionalDevelopment,
                Status = GoalStatus.InProgress,
                ProgressPercent = 75,
                DueDate = new DateTime(2026, 8, 1, 0, 0, 0, DateTimeKind.Utc),
            },
            new Goal
            {
                Id = Guid.NewGuid(),
                UserId = dev.Id,
                Title = "Improve student writing scores",
                Description = "Increase the percentage of students scoring proficient or above on DBQ writing assessments from 58% to 75%.",
                Category = GoalCategory.StudentOutcomes,
                Status = GoalStatus.InProgress,
                ProgressPercent = 25,
                DueDate = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc),
            },
            new Goal
            {
                Id = Guid.NewGuid(),
                UserId = emily.Id,
                Title = "Lead department PLC sessions",
                Description = "Facilitate monthly professional learning community sessions for the Math department focused on formative assessment practices.",
                Category = GoalCategory.Leadership,
                Status = GoalStatus.NotStarted,
                ProgressPercent = 0,
                DueDate = new DateTime(2026, 5, 30, 0, 0, 0, DateTimeKind.Utc),
            },
        };

        db.Goals.AddRange(goals);

        // Seed a performance review
        var review = new PerformanceReview
        {
            Id = Guid.NewGuid(),
            TeacherId = james.Id,
            ReviewerId = admin.Id,
            ReviewCycle = "2025-26 Mid-Year",
            Status = ReviewStatus.PendingTeacher,
            OverallRating = 4,
            Summary = "Mr. Smith has demonstrated consistent growth in instructional practice this year. His use of inquiry-based learning has significantly improved student engagement in science classes. He is a collaborative member of the department and consistently contributes to curriculum planning meetings.",
            CreatedAt = new DateTime(2026, 3, 15, 0, 0, 0, DateTimeKind.Utc),
        };

        db.PerformanceReviews.Add(review);
        await db.SaveChangesAsync();
    }
}