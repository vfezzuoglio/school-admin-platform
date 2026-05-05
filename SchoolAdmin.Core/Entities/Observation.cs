using SchoolAdmin.Core.Enums;

namespace SchoolAdmin.Core.Entities;

public class Observation
{
    public Guid Id { get; set; }
    public string ObserverId { get; set; } = "";
    public string TeacherId { get; set; } = "";
    public AppUser Observer { get; set; } = null!;
    public AppUser Teacher { get; set; } = null!;

    public DateTime ObservationDate { get; set; }
    public string Subject { get; set; } = "";
    public string GradeLevel { get; set; } = "";
    public int StudentCount { get; set; }
    public ObservationStatus Status { get; set; } = ObservationStatus.Draft;

    // Rubric ratings 1-4
    public int InstructionRating { get; set; }
    public int EngagementRating { get; set; }
    public int ClassroomManagementRating { get; set; }
    public int ProfessionalPracticeRating { get; set; }

    public string Strengths { get; set; } = "";
    public string AreasForGrowth { get; set; } = "";
    public string NextSteps { get; set; } = "";
    public string? AiSummary { get; set; }

    public ICollection<Note> Notes { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}