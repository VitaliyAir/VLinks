using System.Net;
using VLinks.Domain.Enums;

namespace VLinks.Domain.Entities
{
    /// <summary>
    /// Переход по ссылке: по короткой ссылке (анонимный посетитель) или открытие сохранённой ссылки владельцем
    /// из приложения/расширения. Только добавление, без аудита.
    /// </summary>
    public class VClick
    {
        public long Id { get; set; }

        /// <summary>Ссылка — заполнена всегда</summary>
        public Guid LinkId { get; set; }

        /// <summary>Короткая ссылка — только для Source = ShortLink</summary>
        public Guid? ShortLinkId { get; set; }

        public ClickSource Source { get; set; }

        public DateTime ClickedAt { get; set; }

        /// <summary>Кто открыл (только App/Extension)</summary>
        public Guid? VisitorUserId { get; set; }

        /// <summary>IP посетителя (только ShortLink)</summary>
        public IPAddress? IpAddress { get; set; }

        /// <summary>Откуда пришёл посетитель (только ShortLink)</summary>
        public string? Referer { get; set; }

        public string? UserAgent { get; set; }

        /// <summary>Браузер, разобранный из User-Agent</summary>
        public string? Browser { get; set; }

        /// <summary>ОС, разобранная из User-Agent</summary>
        public string? Os { get; set; }

        /// <summary>Тип устройства; боты сохраняются и исключаются из статистики</summary>
        public DeviceType DeviceType { get; set; }

        /// <summary>Страна (ISO 3166-1 alpha-2) — позже, через GeoIP</summary>
        public string? CountryCode { get; set; }

        public virtual VLink Link { get; set; } = null!;
        public virtual VShortLink? ShortLink { get; set; }
    }
}
