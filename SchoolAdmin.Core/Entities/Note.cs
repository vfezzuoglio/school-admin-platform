namespace SchoolAdmin.Core.Entities;

public class Note
{
    public Guid Id { get; set; }
    public string AuthorId { get; set; } = "";
    public AppUser Author { get; set; } = null!;

    // A note can belong to any of these
    public Guid? ObservationId { get; set; }
    public Observation? Observation { get; set; }
    public Guid? GoalId { get; set; }
    public Goal? Goal { get; set; }
    public Guid? ReviewId { get; set; }
    public PerformanceReview? Review { get; set; }

    public string Content { get; set; } = "";
    public bool IsPrivate { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}