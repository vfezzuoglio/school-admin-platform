using SchoolAdmin.Core.Enums;

namespace SchoolAdmin.Core.Entities;

public class PerformanceReview
{
    public Guid Id { get; set; }
    public string TeacherId { get; set; } = "";
    public string ReviewerId { get; set; } = "";
    public AppUser Teacher { get; set; } = null!;
    public AppUser Reviewer { get; set; } = null!;

    public string ReviewCycle { get; set; } = ""; // e.g. "2024-25 Mid-Year"
    public ReviewStatus Status { get; set; } = ReviewStatus.Draft;
    public int OverallRating { get; set; }         // 1-5
    public string? Summary { get; set; }
    public string? AiRecommendations { get; set; }
    public string? TeacherResponse { get; set; }

    public ICollection<Goal> Goals { get; set; } = [];
    public ICollection<Note> Notes { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
}