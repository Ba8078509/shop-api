using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Shop.Domain.Entities;
using Shop.Infrastructure.Persistence;
using Shop.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// ─── База данных ───
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// ─── JWT сервис ───
builder.Services.AddScoped<JwtTokenService>();

// ─── JWT аутентификация ───
// Говорим ASP.NET: «принимай токены из заголовка Authorization: Bearer ...»
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,       // проверять срок действия
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization();

// ─── CORS для React (localhost:5173) ───
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors("AllowReact");

// ⚠️ ПОРЯДОК ВАЖЕН: Authentication → Authorization → Controllers
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();  // ← ВНЕ if (Development)!

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!db.Users.Any(u => u.Email == "admin@admin.com"))
    {
        var admin = new User
        {
            Email = "admin@admin.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            Role = "Admin"
        };
        db.Users.Add(admin);
        db.SaveChanges();
    }

    // ─── Seed: создаём начальные курсы, если их нет ───
    if (!db.Courses.Any())
    {
        var courses = new List<Course>
        {
            new Course
            {
                Title = "Основы Монтажа",
                Description = "В этом курсе вы узнаете основы монтажа",
                Image = "https://static.vecteezy.com/system/resources/thumbnails/023/803/056/small_2x/video-editor-studio-video-maker-online-course-tiny-people-footage-editing-and-making-multimedia-content-production-in-laptop-app-modern-flat-cartoon-style-illustration-on-white-background-vector.jpg",
                Price = 1999,
                Lessons = new List<Lesson>
                {
                    new Lesson { Title = "Введение в основы монтажа часть 1", VideoUrl = "https://www.youtube.com/embed/ZTrELWgEtUI", OrderIndex = 1 },
                    new Lesson { Title = "Введение в основы монтажа часть 2", VideoUrl = "https://www.youtube.com/embed/4TtOuiRSC0Y", OrderIndex = 2 }
                }
            },
            new Course
            {
                Title = "Основы программирования",
                Description = "В этом курсе вы узнаете основы программирования",
                Image = "https://avatars.mds.yandex.net/i?id=0cfdae928ddb68e5a3810c9e467a59e8a8270b03-4347450-images-thumbs&n=13",
                Price = 2999,
                Lessons = new List<Lesson>
                {
                    new Lesson { Title = "Введение в C# часть 1", VideoUrl = "https://www.youtube.com/embed/fHl7UyRjOf0", OrderIndex = 1 },
                    new Lesson { Title = "Введение в C# часть 2", VideoUrl = "https://www.youtube.com/embed/ujsgFnm2VKw", OrderIndex = 2 }
                }
            },
            new Course
            {
                Title = "Frontend основы",
                Description = "HTML, CSS, JavaScript базовый курс",
                Image = "https://avatars.mds.yandex.net/i?id=0cfdae928ddb68e5a3810c9e467a59e8a8270b03-4347450-images-thumbs&n=13",
                Price = 1499,
                Lessons = new List<Lesson>
                {
                    new Lesson { Title = "HTML основы", VideoUrl = "https://www.youtube.com/embed/fHl7UyRjOf0", OrderIndex = 1 },
                    new Lesson { Title = "CSS основы", VideoUrl = "https://www.youtube.com/embed/ujsgFnm2VKw", OrderIndex = 2 }
                }
            }
        };

        db.Courses.AddRange(courses);
        db.SaveChanges();
    }
}

app.Run();