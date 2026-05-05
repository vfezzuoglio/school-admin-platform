using Microsoft.AspNetCore.Identity;
using SchoolAdmin.Core.Enums;

namespace SchoolAdmin.Core.Entities;

public class AppUser : IdentityUser
{
    public string FullName { get; set; } = "";
    public string Department { get; set; } = "";
    public DateTime HireDate { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ICollection<Observation> ObservationsGiven { get; set; } = [];
    public ICollection<Observation> ObservationsReceived { get; set; } = [];
    public ICollection<PerformanceReview> ReviewsGiven { get; set; } = [];
    public ICollection<PerformanceReview> ReviewsReceived { get; set; } = [];
    public ICollection<Goal> Goals { get; set; } = [];
    public ICollection<Note> Notes { get; set; } = [];
}