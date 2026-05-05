using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolAdmin.Core.Entities;
using SchoolAdmin.Infrastructure.Data;

namespace SchoolAdmin.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotesController : ControllerBase
{
    private readonly AppDbContext _db;

    public NotesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? observationId,
        [FromQuery] Guid? goalId,
        [FromQuery] Guid? reviewId)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var role = User.FindFirstValue(ClaimTypes.Role);

        var query = _db.Notes
            .Include(n => n.Author)
            .AsQueryable();

        if (observationId.HasValue)
            query = query.Where(n => n.ObservationId == observationId);
        if (goalId.HasValue)
            query = query.Where(n => n.GoalId == goalId);
        if (reviewId.HasValue)
            query = query.Where(n => n.ReviewId == reviewId);

        // Teachers only see non-private notes unless they wrote them
        if (role == "Teacher")
            query = query.Where(n => !n.IsPrivate || n.AuthorId == currentUserId);

        var notes = await query
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new
            {
                n.Id,
                n.Content,
                n.IsPrivate,
                n.CreatedAt,
                n.ObservationId,
                n.GoalId,
                n.ReviewId,
                Author = new { n.Author.Id, n.Author.FullName, n.Author.Email }
            })
            .ToListAsync();

        return Ok(notes);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateNoteDto dto)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var role = User.FindFirstValue(ClaimTypes.Role);

        // Only admins/principals can create private notes
        var isPrivate = dto.IsPrivate && role != "Teacher";

        var note = new Note
        {
            Id = Guid.NewGuid(),
            AuthorId = currentUserId,
            Content = dto.Content,
            IsPrivate = isPrivate,
            ObservationId = dto.ObservationId,
            GoalId = dto.GoalId,
            ReviewId = dto.ReviewId,
            CreatedAt = DateTime.UtcNow
        };

        _db.Notes.Add(note);
        await _db.SaveChangesAsync();

        return Ok(new { note.Id, note.Content, note.IsPrivate, note.CreatedAt });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var note = await _db.Notes.FindAsync(id);
        if (note == null) return NotFound();

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // Only the author or an admin can delete a note
        var role = User.FindFirstValue(ClaimTypes.Role);
        if (note.AuthorId != currentUserId && role == "Teacher")
            return Forbid();

        _db.Notes.Remove(note);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Note deleted" });
    }
}

public record CreateNoteDto(
    string Content,
    bool IsPrivate,
    Guid? ObservationId,
    Guid? GoalId,
    Guid? ReviewId
);