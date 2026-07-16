using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Entities;
using Shop.Infrastructure.Persistence;

namespace Shop.Api.Controllers;

public record UpdateProfileRequest(
    string FirstName,
    string LastName,
    string AvatarUrl,
    string Bio
);

[ApiController]
[Authorize]
public class UserController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public UserController(ApplicationDbContext db)
    {
        _db = db;
    }

    private int GetUserId()
    {
        return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    }

    [HttpGet("api/user/profile")]
    public async Task<IActionResult> GetProfile()
    {
        var userId = GetUserId();

        var profile = await _db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

        if (profile == null)
            return Ok(new {message = "Профиль еще не создан!"});

        return Ok(profile);
    }

    [HttpPut("api/user/profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var userId = GetUserId();
        var profile = await _db.UserProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (profile == null)
        {
            profile = new UserProfile
            {
                UserId = userId,
                FirstName = request.FirstName,
                LastName = request.LastName,
                AvatarUrl = request.AvatarUrl,
                Bio = request.Bio
            };
            _db.UserProfiles.Add(profile);
        }
        else
        {
            profile.FirstName = request.FirstName;
            profile.LastName = request.LastName;
            profile.AvatarUrl = request.AvatarUrl;
            profile.Bio = request.Bio;
        }

        await _db.SaveChangesAsync();
        return Ok(profile);
    }

    [HttpPost("api/courses/{courseId}/purchase")]
    public async Task<IActionResult> PurchaseCourse(int courseId)
    {
        var userId = GetUserId();

        var course = await _db.Courses.FindAsync(courseId);
        if (course == null)
            return NotFound(new { message = "Курс не найден"});

        var purchase = new UserCourse
        {
            UserId = userId,
            CourseId = courseId,
            PurchasedAt = DateTime.UtcNow
        };

        _db.UserCourses.Add(purchase);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Курс успешно куплен"});
    }

    [HttpGet("api/user/courses")]
    public async Task<IActionResult> GetMyCourses()
    {
        var userId = GetUserId();

        var courses = await _db.UserCourses
            .Where(uc => uc.UserId == userId)
            .Include(uc => uc.Course)
            .ThenInclude(c => c.Lessons.OrderBy(l => l.OrderIndex))
            .Select(uc => uc.Course)
            .ToListAsync();

        return Ok(courses);
    }
}
