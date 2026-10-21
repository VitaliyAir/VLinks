using VLinks.Domain.Enums;

namespace VLinks.Application.Clicks.Common
{
    public sealed class ClickResponse
    {
        public long Id { get; init; }
        public ClickSource Source { get; init; }
        public Guid? ShortLinkId { get; init; }
        public string? ShortCode { get; init; }
        public DateTime ClickedAt { get; init; }
        public string? IpAddress { get; init; }
        public string? Referer { get; init; }
        public string? Browser { get; init; }
        public string? Os { get; init; }
        public DeviceType DeviceType { get; init; }
        public string? CountryCode { get; init; }
    }
}
