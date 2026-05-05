using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolAdmin.Core.Entities;
using SchoolAdmin.Core.Enums;
using SchoolAdmin.Infrastructure.Data;

namespace SchoolAdmin.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReviewsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReviewsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? teacherId)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var role = User.FindFirstValue(ClaimTypes.Role);

        var query = _db.PerformanceReviews
            .Include(r => r.Teacher)
            .Include(r => r.Reviewer)
            .AsQueryable();

        if (role == "Teacher")
            query = query.Where(r => r.TeacherId == currentUserId);
        else if (teacherId != null)
            query = query.Where(r => r.TeacherId == teacherId);

        var reviews = await query
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new
            {
                r.Id,
                r.ReviewCycle,
                Status = r.Status.ToString(),
                r.OverallRating,
                r.CreatedAt,
                r.CompletedAt,
                Teacher = new { r.Teacher.Id, r.Teacher.FullName, r.Teacher.Email, r.Teacher.Department },
                Reviewer = new { r.Reviewer.Id, r.Reviewer.FullName, r.Reviewer.Email }
            })
            .ToListAsync();

        return Ok(reviews);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var review = await _db.PerformanceReviews
            .Include(r => r.Teacher)
            .Include(r => r.Reviewer)
            .Include(r => r.Goals)
            .Include(r => r.Notes).ThenInclude(n => n.Author)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (review == null) return NotFound();

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var role = User.FindFirstValue(ClaimTypes.Role);
        if (role == "Teacher" && review.TeacherId != currentUserId)
            return Forbid();

        return Ok(new
        {
            review.Id,
            review.ReviewCycle,
            Status = review.Status.ToString(),
            review.OverallRating,
            review.Summary,
            review.AiRecommendations,
            review.TeacherResponse,
            review.CreatedAt,
            review.CompletedAt,
            Teacher = new { review.Teacher.Id, review.Teacher.FullName, review.Teacher.Email, review.Teacher.Department },
            Reviewer = new { review.Reviewer.Id, review.Reviewer.FullName, review.Reviewer.Email },
            Goals = review.Goals.Select(g => new
            {
                g.Id,
                g.Title,
                Status = g.Status.ToString(),
                g.ProgressPercent
            }),
            Notes = review.Notes.Select(n => new
            {
                n.Id,
                n.Content,
                n.IsPrivate,
                n.CreatedAt,
                Author = new { n.Author.Id, n.Author.FullName }
            })
        });
    }

    [HttpPost]
    [Authorize(Policy = "AdminOrPrincipal")]
    public async Task<IActionResult> Create(CreateReviewDto dto)
    {
        var reviewerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var review = new PerformanceReview
        {
            Id = Guid.NewGuid(),
            TeacherId = dto.TeacherId,
            ReviewerId = reviewerId,
            ReviewCycle = dto.ReviewCycle,
            OverallRating = dto.OverallRating,
            Summary = dto.Summary,
            Status = ReviewStatus.Draft,
            CreatedAt = DateTime.UtcNow
        };

        _db.PerformanceReviews.Add(review);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = review.Id }, new { review.Id });
    }

    [HttpPatch("{id}/status")]
    [Authorize(Policy = "AdminOrPrincipal")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateReviewStatusDto dto)
    {
        var review = await _db.PerformanceReviews.FindAsync(id);
        if (review == null) return NotFound();

        review.Status = dto.Status;
        if (dto.Status == ReviewStatus.Completed)
            review.CompletedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(new { Status = review.Status.ToString() });
    }

    // Teacher submits their response to a review
    [HttpPatch("{id}/response")]
    public async Task<IActionResult> SubmitResponse(Guid id, [FromBody] TeacherResponseDto dto)
    {
        var review = await _db.PerformanceReviews.FindAsync(id);
        if (review == null) return NotFound();

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if (review.TeacherId != currentUserId)
            return Forbid();

        review.TeacherResponse = dto.Response;
        review.Status = ReviewStatus.Completed;
        review.CompletedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(new { message = "Response submitted" });
    }
}

public record CreateReviewDto(
    string TeacherId,
    string ReviewCycle,
    int OverallRating,
    string? Summary
);

public record UpdateReviewStatusDto(ReviewStatus Status);
public record TeacherResponseDto(string Response);