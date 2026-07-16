using Shop.Domain.Common;
namespace Shop.Domain.Entities;

public class Course : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set;} = string.Empty;
    public string Image { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public List<Lesson> Lessons {get; set;} = new();
    public List<UserCourse> PurchasedByUsers { get; set; } = new();
}