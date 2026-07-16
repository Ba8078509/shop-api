using Shop.Domain.Common;
namespace Shop.Domain.Entities;

public class UserProfile : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}