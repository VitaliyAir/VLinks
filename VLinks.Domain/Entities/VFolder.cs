namespace VLinks.Domain.Entities
{
    /// <summary>
    /// Папка для ссылок, вложенность не ограничена. Владелец — CreatedBy.
    /// </summary>
    public class VFolder : AuditableEntity
    {
        /// <summary>Название (уникально среди папок одного родителя без учёта регистра)</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Ключ иконки из фиксированного набора (см. FolderIcons)</summary>
        public string? Icon { get; set; }

        /// <summary>Родительская папка (null — корневая)</summary>
        public Guid? ParentId { get; set; }

        /// <summary>Порядок среди папок одного родителя</summary>
        public int OrderIndex { get; set; }

        /// <summary>Флаг мягкого удаления</summary>
        public bool IsDeleted { get; set; }

        public virtual VFolder? Parent { get; set; }

        /// <summary>Владелец (по CreatedBy)</summary>
        public virtual VUser Owner { get; set; } = null!;

        public virtual ICollection<VFolder> Children { get; set; } = new List<VFolder>();
        public virtual ICollection<VLink> Links { get; set; } = new List<VLink>();
    }
}
