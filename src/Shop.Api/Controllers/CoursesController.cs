using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
    [HttpGet]
    public IActionResult GetCourses()
    {
        var courses = new List<object>
        {
            new
            {
                id = 1,
                title = "Основы Монтажа",
                description = "В этом курсе вы узнаете основы монтажа",
                image = "https://static.vecteezy.com/system/resources/thumbnails/023/803/056/small_2x/video-editor-studio-video-maker-online-course-tiny-people-footage-editing-and-making-multimedia-content-production-in-laptop-app-modern-flat-cartoon-style-illustration-on-white-background-vector.jpg",
                lessons = new[]
                {
                    new { id = 1, title = "Введение в основы монтажа часть 1", videoUrl = "https://www.youtube.com/embed/ZTrELWgEtUI" },
                    new { id = 2, title = "Введение в основы монтажа часть 2", videoUrl = "https://www.youtube.com/embed/4TtOuiRSC0Y" }
                }
            },

            new
            {
                id = 2,
                title = "Основы программирования",
                description = "В этом курсе вы узнаете основы программирования",
                image = "https://avatars.mds.yandex.net/i?id=0cfdae928ddb68e5a3810c9e467a59e8a8270b03-4347450-images-thumbs&n=13",
                lessons = new[]
                {
                    new { id = 3, title = "Введение в C# часть 1", videoUrl = "https://www.youtube.com/embed/fHl7UyRjOf0" },
                    new { id = 4, title = "Введение в C# часть 2", videoUrl = "https://www.youtube.com/embed/ujsgFnm2VKw" }
                }
            },

            new
            {
                id = 3,
                title = "Frontend основы",
                description = "HTML, CSS, JavaScript базовый курс",
                image = "https://avatars.mds.yandex.net/i?id=0cfdae928ddb68e5a3810c9e467a59e8a8270b03-4347450-images-thumbs&n=13",
                lessons = new[]
                {
                    new { id = 5, title = "HTML основы", videoUrl = "https://www.youtube.com/embed/fHl7UyRjOf0" },
                    new { id = 6, title = "CSS основы", videoUrl = "https://www.youtube.com/embed/ujsgFnm2VKw" }
                }
            }
        };

        return Ok(courses);
    }
}