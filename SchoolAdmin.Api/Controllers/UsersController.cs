using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolAdmin.Core.Entities;

namespace SchoolAdmin.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;

    public UsersController(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    // GET /api/users/teachers — returns all users with Teacher role
    [HttpGet("teachers")]
    public async Task<IActionResult> GetTeachers()
    {
        var teachers = await _userManager.GetUsersInRoleAsync("Teacher");

        return Ok(teachers.Select(t => new
        {
            t.Id,
            t.FullName,
            t.Email,
            t.Department
        }).OrderBy(t => t.FullName));
    }

    // GET /api/users — returns all users (admin only)
    [HttpGet]
    [Authorize(Policy = "AdminOrPrincipal")]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userManager.Users
            .OrderBy(u => u.FullName)
            .ToListAsync();

        var result = new List<object>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            result.Add(new
            {
                user.Id,
                user.FullName,
                user.Email,
                user.Department,
                user.HireDate,
                user.IsActive,
                Role = roles.FirstOrDefault()
            });
        }

        return Ok(result);
    }
}