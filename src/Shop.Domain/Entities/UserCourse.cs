using Shop.Domain.Common;
namespace Shop.Domain.Entities;

public class UserCourse : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;
}