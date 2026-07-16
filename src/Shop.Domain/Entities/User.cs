using Shop.Domain.Common;
namespace Shop.Domain.Entities;
// User — пользователь системы
// PasswordHash — НЕ пароль! Это хеш, восстановить пароль нельзя
public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
    public UserProfile? Profile {get; set; }
    public List<UserCourse> PurchasedCourses { get; set; } = new();
}