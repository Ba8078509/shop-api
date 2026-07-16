using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Entities;
using Shop.Infrastructure.Persistence;

namespace Shop.Api.Controllers;

public record CreateCourseRequest(
    string Title,
    string Description,
    string Image,
    decimal Price
);

public record CreateLessonRequest(
    string Title,
    string VideoUrl,
    int OrderIndex,
    int CourseId
);

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]

public class AdminController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public AdminController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet("courses")]
    public async Task<IActionResult> GetCourses()
    {
        var courses = await _db.Courses
            .Include(c =>  c.Lessons.OrderBy(l => l.OrderIndex))
            .ToListAsync();
        return Ok(courses);
    }

    [HttpPost("courses")]
    public async Task<IActionResult> CreateCourse([FromBody] CreateCourseRequest request)
    {
        var course = new Course 
        {
            Title = request.Title,
            Description = request.Description,
            Image = request.Image,
            Price = request.Price
        };

        _db.Courses.Add(course);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCourses), new { id = course.Id }, course);
    }

    [HttpPut("courses/{id}")]
    public async Task<IActionResult> UpdateCourse(int id, [FromBody] CreateCourseRequest request)
    {
        var course = await _db.Courses.FindAsync(id);
        if (course == null) 
            return NotFound(new {message = "Курс не найден"});

        course.Title = request.Title;
        course.Description = request.Description;
        course.Image = request.Image;
        course.Price = request.Price;

        await _db.SaveChangesAsync();
        return Ok(course);
    }

    [HttpDelete("courses/{id}")]
    public async Task<IActionResult> DeleteCourse(int id)
    {   
        var course = await _db.Courses.FindAsync(id);
        if (course == null)
            return NotFound(new { message = "Курс не найден"});

        _db.Courses.Remove(course);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Курс удалён"});
    }

    [HttpPost("lessons")]
    public async Task<IActionResult> CreateLesson([FromBody] CreateLessonRequest request)
    {
        var course = await _db.Courses.FindAsync(request.CourseId);
        if(course == null)
            return NotFound(new { message = "Курс не найден"});
        
        var lesson = new Lesson
        {
            Title = request.Title,
            VideoUrl = request.VideoUrl,
            OrderIndex = request.OrderIndex,
            CourseId = request.CourseId
        };

        _db.Lessons.Add(lesson);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCourses), new { id = lesson.Id }, lesson);
    }

    [HttpPut("lessons/{id}")] 
    public async Task<IActionResult> UpdateLesson(int id, [FromBody] CreateLessonRequest request)
    {
        var lesson = await _db.Lessons.FindAsync(id);
        if(lesson == null)
            return NotFound(new { message = "Урок не найден"});

            lesson.Title = request.Title;
            lesson.VideoUrl = request.VideoUrl;
            lesson.OrderIndex = request.OrderIndex;
            lesson.CourseId = request.CourseId;

            await _db.SaveChangesAsync();
            return Ok(lesson);
    }

    [HttpDelete("lessons/{id}")]
    public async Task<IActionResult> DeleteLesson(int id)
    {
        var lesson = await _db.Lessons.FindAsync(id);
        if (lesson == null)
            return NotFound( new {message = "Урок не найден"});
    
        _db.Lessons.Remove(lesson);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Урок удалён"});
    }
}

