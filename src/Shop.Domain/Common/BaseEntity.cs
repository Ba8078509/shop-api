namespace Shop.Domain.Common;

/// <summary>
/// Базовый класс для всех сущностей домена.
/// Содержит общие поля: Id, даты создания и изменения.
/// </summary>
public abstract class BaseEntity
{
    public class course
    {
        public int id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string image {  get; set; }

        public List<Lesson> Lessons { get; set; }
    }

    public class Lesson
    {
        public int id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string VideoUrl { get; set; }
    }
}