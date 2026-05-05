using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SchoolAdmin.Core.Entities;

namespace SchoolAdmin.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Observation> Observations => Set<Observation>();
    public DbSet<PerformanceReview> PerformanceReviews => Set<PerformanceReview>();
    public DbSet<Goal> Goals => Set<Goal>();
    public DbSet<Note> Notes => Set<Note>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Observation → Observer (the admin doing the observing)
        builder.Entity<Observation>()
            .HasOne(o => o.Observer)
            .WithMany(u => u.ObservationsGiven)
            .HasForeignKey(o => o.ObserverId)
            .OnDelete(DeleteBehavior.Restrict);

        // Observation → Teacher (the teacher being observed)
        builder.Entity<Observation>()
            .HasOne(o => o.Teacher)
            .WithMany(u => u.ObservationsReceived)
            .HasForeignKey(o => o.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        // PerformanceReview → Teacher
        builder.Entity<PerformanceReview>()
            .HasOne(r => r.Teacher)
            .WithMany(u => u.ReviewsReceived)
            .HasForeignKey(r => r.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        // PerformanceReview → Reviewer
        builder.Entity<PerformanceReview>()
            .HasOne(r => r.Reviewer)
            .WithMany(u => u.ReviewsGiven)
            .HasForeignKey(r => r.ReviewerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Goal → User
        builder.Entity<Goal>()
            .HasOne(g => g.User)
            .WithMany(u => u.Goals)
            .HasForeignKey(g => g.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Note → Author
        builder.Entity<Note>()
            .HasOne(n => n.Author)
            .WithMany(u => u.Notes)
            .HasForeignKey(n => n.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}