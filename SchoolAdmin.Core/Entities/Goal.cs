using SchoolAdmin.Core.Enums;

namespace SchoolAdmin.Core.Entities;

public class Goal
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = "";
    public AppUser User { get; set; } = null!;
    public Guid? ReviewId { get; set; }
    public PerformanceReview? Review { get; set; }

    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public GoalCategory Category { get; set; }
    public GoalStatus Status { get; set; } = GoalStatus.NotStarted;
    public int ProgressPercent { get; set; }       // 0-100
    public DateTime DueDate { get; set; }
    public string? AiSuggestions { get; set; }

    public ICollection<Note> Notes { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}