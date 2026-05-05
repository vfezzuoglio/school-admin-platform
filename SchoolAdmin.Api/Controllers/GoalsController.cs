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
public class GoalsController : ControllerBase
{
    private readonly AppDbContext _db;

    public GoalsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? userId)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var role = User.FindFirstValue(ClaimTypes.Role);

        var query = _db.Goals
            .Include(g => g.User)
            .AsQueryable();

        if (role == "Teacher")
            query = query.Where(g => g.UserId == currentUserId);
        else if (userId != null)
            query = query.Where(g => g.UserId == userId);

        var goals = await query
            .OrderByDescending(g => g.CreatedAt)
            .Select(g => new
            {
                g.Id,
                g.Title,
                g.Description,
                Category = g.Category.ToString(),
                Status = g.Status.ToString(),
                g.ProgressPercent,
                g.DueDate,
                g.AiSuggestions,
                g.CreatedAt,
                g.UpdatedAt,
                User = new { g.User.Id, g.User.FullName, g.User.Email, g.User.Department }
            })
            .ToListAsync();

        return Ok(goals);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var goal = await _db.Goals
            .Include(g => g.User)
            .Include(g => g.Notes).ThenInclude(n => n.Author)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (goal == null) return NotFound();

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var role = User.FindFirstValue(ClaimTypes.Role);
        if (role == "Teacher" && goal.UserId != currentUserId)
            return Forbid();

        return Ok(new
        {
            goal.Id,
            goal.Title,
            goal.Description,
            Category = goal.Category.ToString(),
            Status = goal.Status.ToString(),
            goal.ProgressPercent,
            goal.DueDate,
            goal.AiSuggestions,
            goal.CreatedAt,
            goal.UpdatedAt,
            User = new { goal.User.Id, goal.User.FullName, goal.User.Email },
            Notes = goal.Notes.Select(n => new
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
    public async Task<IActionResult> Create(CreateGoalDto dto)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var role = User.FindFirstValue(ClaimTypes.Role);

        // Teachers can only create goals for themselves
        var targetUserId = (role == "Teacher") ? currentUserId : (dto.UserId ?? currentUserId);

        var goal = new Goal
        {
            Id = Guid.NewGuid(),
            UserId = targetUserId,
            Title = dto.Title,
            Description = dto.Description,
            Category = dto.Category,
            DueDate = dto.DueDate,
            Status = GoalStatus.NotStarted,
            ProgressPercent = 0
        };

        _db.Goals.Add(goal);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = goal.Id }, new { goal.Id });
    }

    [HttpPatch("{id}/progress")]
    public async Task<IActionResult> UpdateProgress(Guid id, [FromBody] UpdateProgressDto dto)
    {
        var goal = await _db.Goals.FindAsync(id);
        if (goal == null) return NotFound();

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var role = User.FindFirstValue(ClaimTypes.Role);
        if (role == "Teacher" && goal.UserId != currentUserId)
            return Forbid();

        goal.ProgressPercent = Math.Clamp(dto.Percent, 0, 100);
        goal.Status = dto.Percent switch
        {
            100 => GoalStatus.Completed,
            0 => GoalStatus.NotStarted,
            _ => GoalStatus.InProgress
        };
        goal.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(new { goal.ProgressPercent, Status = goal.Status.ToString() });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateGoalDto dto)
    {
        var goal = await _db.Goals.FindAsync(id);
        if (goal == null) return NotFound();

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var role = User.FindFirstValue(ClaimTypes.Role);
        if (role == "Teacher" && goal.UserId != currentUserId)
            return Forbid();

        goal.Title = dto.Title;
        goal.Description = dto.Description;
        goal.Category = dto.Category;
        goal.DueDate = dto.DueDate;
        goal.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(new { message = "Updated successfully" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var goal = await _db.Goals.FindAsync(id);
        if (goal == null) return NotFound();

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var role = User.FindFirstValue(ClaimTypes.Role);
        if (role == "Teacher" && goal.UserId != currentUserId)
            return Forbid();

        _db.Goals.Remove(goal);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Deleted successfully" });
    }
}

public record CreateGoalDto(
    string? UserId,
    string Title,
    string Description,
    GoalCategory Category,
    DateTime DueDate
);

public record UpdateGoalDto(
    string Title,
    string Description,
    GoalCategory Category,
    DateTime DueDate
);

public record UpdateProgressDto(int Percent);