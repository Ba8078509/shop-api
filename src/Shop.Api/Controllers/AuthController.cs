using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Api.DTOs;
using Shop.Domain.Entities;
using Shop.Infrastructure.Persistence;
using Shop.Infrastructure.Services;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]  // → /api/auth
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly JwtTokenService _jwt;

    public AuthController(ApplicationDbContext db, JwtTokenService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    // POST /api/auth/register
    // React: authApi.register(email, password)
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        // Проверка: email уже занят?
        if (await _db.Users.AnyAsync(u => u.Email == request.Email))
            return BadRequest(new { message = "Email уже зарегистрирован" });

        var user = new User
        {
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = "User"

        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Регистрация успешна" });
    }

    // POST /api/auth/login
    // React: loginUser → ожидает { token, email }
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email);

        // Одинаковое сообщение — чтобы не раскрывать, есть ли email в БД
        if (user == null ||
            !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized(new { message = "Неверный email или пароль" });
        }

        var token = _jwt.GenerateToken(user);

        // Формат ответа ДОЛЖЕН совпадать с AuthContext:
        // localStorage.setItem('token', data.token)
        // setUser({ email: data.email })
        return Ok(new LoginResponse(token, user.Email, user.Role));
    }

    // GET /api/auth/me
    // React: getMe() с заголовком Authorization: Bearer <token>
    [Authorize]  // ← без валидного токена вернёт 401
    [HttpGet("me")]
    public IActionResult Me()
    {
        // ASP.NET сам распарсил JWT и положил claims в User
        var email = User.FindFirst(ClaimTypes.Email)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        return Ok(new MeResponse(email!, role!));
    }
}