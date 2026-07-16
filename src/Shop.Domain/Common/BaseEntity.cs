namespace Shop.Domain.Common;

/// <summary>
/// Базовый класс для всех сущностей домена.
/// Содержит общие поля: Id, даты создания и изменения.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}