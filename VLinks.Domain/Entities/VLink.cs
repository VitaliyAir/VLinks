using VLinks.Domain.Enums;

namespace VLinks.Domain.Entities
{
    /// <summary>
    /// Сохранённая (избранная) ссылка. Владелец — CreatedBy.
    /// </summary>
    public class VLink : AuditableEntity
    {
        /// <summary>Адрес в том виде, в каком его прислали</summary>
        public string Url { get; set; } = string.Empty;

        /// <summary>Нормализованный адрес для поиска дубликатов (уникален у владельца среди неудалённых)</summary>
        public string NormalizedUrl { get; set; } = string.Empty;

        /// <summary>Хост без "www.", например github.com — для фильтра и группировки</summary>
        public string Domain { get; set; } = string.Empty;

        /// <summary>Заголовок страницы (от клиента или скачанный сервером)</summary>
        public string? Title { get; set; }

        /// <summary>Описание: заполняется из og:description/meta description, пользователь может изменить</summary>
        public string? Description { get; set; }

        /// <summary>Адрес иконки сайта</summary>
        public string? FaviconUrl { get; set; }

        /// <summary>Картинка-превью (og:image)</summary>
        public string? PreviewImageUrl { get; set; }

        /// <summary>Текст, выделенный на странице при сохранении (расширение браузера)</summary>
        public string? SelectedText { get; set; }

        /// <summary>Теги (PostgreSQL text[])</summary>
        public string[] Tags { get; set; } = Array.Empty<string>();

        /// <summary>Отмечена звёздочкой</summary>
        public bool IsFavorite { get; set; }

        /// <summary>В архиве (скрыта из основного списка)</summary>
        public bool IsArchived { get; set; }

        /// <summary>Флаг мягкого удаления</summary>
        public bool IsDeleted { get; set; }

        /// <summary>Откуда пришла ссылка</summary>
        public LinkSource Source { get; set; }

        /// <summary>Состояние скачивания метаданных страницы сервером</summary>
        public MetadataStatus MetadataStatus { get; set; }

        // --- Внешние ключи ---

        /// <summary>Папка (null — без папки)</summary>
        public Guid? FolderId { get; set; }

        // --- Навигационные свойства ---

        public virtual VFolder? Folder { get; set; }

        /// <summary>Владелец (по CreatedBy)</summary>
        public virtual VUser Owner { get; set; } = null!;

        public virtual ICollection<VShortLink> ShortLinks { get; set; } = new List<VShortLink>();
    }
}
