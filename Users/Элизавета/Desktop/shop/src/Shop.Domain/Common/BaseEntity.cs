using System;

#nullable enable

namespace Shop.Domain.Common
{
    /// <summary>
    /// Абстрактный базовый класс для всех сущностей в домене.
    /// Содержит общие свойства, такие как Id, дата создания и дата последнего изменения.
    /// </summary>
    public abstract class BaseEntity
    {
        /// <summary>
        /// Уникальный идентификатор сущности.
        /// </summary>
        public int Id { get; set; }
        
        /// <summary>
        /// Дата и время создания сущности.
        /// Устанавливается автоматически при создании экземпляра.
        /// </summary>
        public DateTime Created { get; private set; } = DateTime.UtcNow;
        
        /// <summary>
        /// Дата и время последнего изменения сущности.
        /// Может быть null, если изменений не было.
        /// </summary>
        public DateTime? LastModified { get; set; }
        
        // Конструктор для обеспечения правильной инициализации свойства Created
        protected BaseEntity()
        {
            Created = DateTime.UtcNow;
        }
        
        /// <summary>
        /// Обновляет дату и время последнего изменения на текущее UTC время.
        /// Вызывается при каждом обновлении сущности.
        /// </summary>
        public void UpdateLastModified()
        {
            LastModified = DateTime.UtcNow;
        }
    }
}