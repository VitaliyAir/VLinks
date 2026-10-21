using System.Net;
using VLinks.Domain.Enums;

namespace VLinks.Application.Abstractions.Services
{
    /// <summary>Очередь записи кликов: запись в БД идёт в фоне, чтобы редирект не ждал базу.</summary>
    public interface IClickQueue
    {
        void Enqueue(ClickRecord click);
    }

    public sealed record ClickRecord(
        Guid LinkId,
        Guid? ShortLinkId,
        ClickSource Source,
        DateTime ClickedAt,
        Guid? VisitorUserId,
        IPAddress? IpAddress,
        string? Referer,
        string? UserAgent);
}
