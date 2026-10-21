namespace VLinks.Domain.Entities
{
    /// <summary>
    /// Короткая ссылка на сохранённую ссылку (у одной VLink может быть несколько). Владелец — CreatedBy.
    /// Код уникален навсегда: удалённые и выключенные коды повторно не выдаются.
    /// </summary>
    public class VShortLink : AuditableEntity
    {
        /// <summary>Код в адресе: /{Code}</summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>true — код задан пользователем (алиас), false — сгенерирован</summary>
        public bool IsCustomCode { get; set; }

        /// <summary>Выключенная ссылка отвечает 404</summary>
        public bool IsActive { get; set; } = true;

        /// <summary>Срок действия (null — бессрочно)</summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary>Флаг мягкого удаления</summary>
        public bool IsDeleted { get; set; }

        public Guid LinkId { get; set; }

        public virtual VLink Link { get; set; } = null!;

        /// <summary>Владелец (по CreatedBy)</summary>
        public virtual VUser Owner { get; set; } = null!;

        public virtual ICollection<VClick> Clicks { get; set; } = new List<VClick>();
    }
}
