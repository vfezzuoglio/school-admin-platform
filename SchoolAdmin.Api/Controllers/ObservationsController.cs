using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolAdmin.Core.Entities;
using SchoolAdmin.Core.Enums;
using SchoolAdmin.Infrastructure.Data;
using SchoolAdmin.Infrastructure.Services;
namespace SchoolAdmin.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ObservationsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly UserManager<AppUser> _userManager;

    public ObservationsController(AppDbContext db, UserManager<AppUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // GET /api/observations — admins see all, teachers see only their own
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? teacherId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var role = User.FindFirstValue(ClaimTypes.Role);

        var query = _db.Observations
            .Include(o => o.Observer)
            .Include(o => o.Teacher)
            .AsQueryable();

        if (role == "Teacher")
            query = query.Where(o => o.TeacherId == userId);
        else if (teacherId != null)
            query = query.Where(o => o.TeacherId == teacherId);

        var observations = await query
            .OrderByDescending(o => o.ObservationDate)
            .Select(o => new
            {
                o.Id,
                o.ObservationDate,
                o.Subject,
                o.GradeLevel,
                o.StudentCount,
                Status = o.Status.ToString(),
                o.InstructionRating,
                o.EngagementRating,
                o.ClassroomManagementRating,
                o.ProfessionalPracticeRating,
                o.Strengths,
                o.AreasForGrowth,
                o.NextSteps,
                o.AiSummary,
                o.CreatedAt,
                Observer = new { o.Observer.Id, o.Observer.FullName, o.Observer.Email },
                Teacher = new { o.Teacher.Id, o.Teacher.FullName, o.Teacher.Email }
            })
            .ToListAsync();

        return Ok(observations);
    }

    // GET /api/observations/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var obs = await _db.Observations
            .Include(o => o.Observer)
            .Include(o => o.Teacher)
            .Include(o => o.Notes).ThenInclude(n => n.Author)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (obs == null) return NotFound();

        // Teachers can only see their own
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var role = User.FindFirstValue(ClaimTypes.Role);
        if (role == "Teacher" && obs.TeacherId != userId)
            return Forbid();

        return Ok(new
        {
            obs.Id,
            obs.ObservationDate,
            obs.Subject,
            obs.GradeLevel,
            obs.StudentCount,
            Status = obs.Status.ToString(),
            obs.InstructionRating,
            obs.EngagementRating,
            obs.ClassroomManagementRating,
            obs.ProfessionalPracticeRating,
            obs.Strengths,
            obs.AreasForGrowth,
            obs.NextSteps,
            obs.AiSummary,
            obs.CreatedAt,
            obs.UpdatedAt,
            Observer = new { obs.Observer.Id, obs.Observer.FullName, obs.Observer.Email, obs.Observer.Department },
            Teacher = new { obs.Teacher.Id, obs.Teacher.FullName, obs.Teacher.Email, obs.Teacher.Department },
            Notes = obs.Notes.Select(n => new
            {
                n.Id,
                n.Content,
                n.IsPrivate,
                n.CreatedAt,
                Author = new { n.Author.Id, n.Author.FullName }
            })
        });
    }

    // POST /api/observations — admins and principals only
    [HttpPost]
    [Authorize(Policy = "AdminOrPrincipal")]
    public async Task<IActionResult> Create(CreateObservationDto dto)
    {
        var observerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var teacher = await _userManager.FindByIdAsync(dto.TeacherId);
        if (teacher == null)
            return BadRequest(new { message = "Teacher not found" });

        var obs = new Observation
        {
            Id = Guid.NewGuid(),
            ObserverId = observerId,
            TeacherId = dto.TeacherId,
            ObservationDate = dto.ObservationDate,
            Subject = dto.Subject,
            GradeLevel = dto.GradeLevel,
            StudentCount = dto.StudentCount,
            InstructionRating = dto.InstructionRating,
            EngagementRating = dto.EngagementRating,
            ClassroomManagementRating = dto.ClassroomManagementRating,
            ProfessionalPracticeRating = dto.ProfessionalPracticeRating,
            Strengths = dto.Strengths,
            AreasForGrowth = dto.AreasForGrowth,
            NextSteps = dto.NextSteps,
            Status = ObservationStatus.Draft
        };

        _db.Observations.Add(obs);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = obs.Id }, new { obs.Id });
    }

    // PUT /api/observations/{id} — update ratings and notes
    [HttpPut("{id}")]
    [Authorize(Policy = "AdminOrPrincipal")]
    public async Task<IActionResult> Update(Guid id, UpdateObservationDto dto)
    {
        var obs = await _db.Observations.FindAsync(id);
        if (obs == null) return NotFound();

        obs.Subject = dto.Subject;
        obs.GradeLevel = dto.GradeLevel;
        obs.StudentCount = dto.StudentCount;
        obs.ObservationDate = dto.ObservationDate;
        obs.InstructionRating = dto.InstructionRating;
        obs.EngagementRating = dto.EngagementRating;
        obs.ClassroomManagementRating = dto.ClassroomManagementRating;
        obs.ProfessionalPracticeRating = dto.ProfessionalPracticeRating;
        obs.Strengths = dto.Strengths;
        obs.AreasForGrowth = dto.AreasForGrowth;
        obs.NextSteps = dto.NextSteps;
        obs.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(new { message = "Updated successfully" });
    }

    // PATCH /api/observations/{id}/status
    [HttpPatch("{id}/status")]
    [Authorize(Policy = "AdminOrPrincipal")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusDto dto)
    {
        var obs = await _db.Observations.FindAsync(id);
        if (obs == null) return NotFound();

        obs.Status = dto.Status;
        obs.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(new { message = "Status updated", status = obs.Status });
    }
    [HttpPost("{id}/ai-summary")]
[Authorize(Policy = "AdminOrPrincipal")]
public async Task<IActionResult> GenerateSummary(Guid id, [FromServices] IAiService ai)
{
    var obs = await _db.Observations
        .Include(o => o.Teacher)
        .FirstOrDefaultAsync(o => o.Id == id);

    if (obs == null) return NotFound();

    var summary = await ai.GenerateObservationSummaryAsync(new ObservationContext(
        obs.Teacher.FullName,
        obs.Teacher.Department,
        obs.ObservationDate.ToString("MMMM d, yyyy"),
        obs.Subject,
        obs.GradeLevel,
        obs.StudentCount,
        obs.InstructionRating,
        obs.EngagementRating,
        obs.ClassroomManagementRating,
        obs.ProfessionalPracticeRating,
        obs.Strengths,
        obs.AreasForGrowth,
        obs.NextSteps
    ));

    obs.AiSummary = summary;
    obs.UpdatedAt = DateTime.UtcNow;
    await _db.SaveChangesAsync();

    return Ok(new { summary });
}
}

// DTOs
public record CreateObservationDto(
    string TeacherId,
    DateTime ObservationDate,
    string Subject,
    string GradeLevel,
    int StudentCount,
    int InstructionRating,
    int EngagementRating,
    int ClassroomManagementRating,
    int ProfessionalPracticeRating,
    string Strengths,
    string AreasForGrowth,
    string NextSteps
);

public record UpdateObservationDto(
    string Subject,
    string GradeLevel,
    int StudentCount,
    DateTime ObservationDate,
    int InstructionRating,
    int EngagementRating,
    int ClassroomManagementRating,
    int ProfessionalPracticeRating,
    string Strengths,
    string AreasForGrowth,
    string NextSteps
);

public record UpdateStatusDto(ObservationStatus Status);