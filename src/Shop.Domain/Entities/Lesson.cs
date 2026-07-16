using Shop.Domain.Common;
namespace Shop.Domain.Entities;

public class Lesson : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string VideoUrl { get; set; } = string.Empty;
    public int OrderIndex { get; set; }
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
}  