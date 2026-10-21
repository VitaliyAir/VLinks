using UAParser;
using VLinks.Domain.Enums;

namespace VLinks.Infrastructure.Clicks
{
    /// <summary>
    /// Разбор User-Agent: браузер, ОС, тип устройства. Боты (поисковики, превью ссылок в мессенджерах,
    /// curl/скрипты) получают DeviceType.Bot.
    /// </summary>
    internal sealed class UserAgentClassifier
    {
        private static readonly string[] BotMarkers =
        {
            "bot", "crawler", "spider", "preview", "facebookexternalhit", "whatsapp", "slack", "discord",
            "telegram", "skype", "curl", "wget", "python-requests", "headless"
        };

        private readonly Parser _parser = Parser.GetDefault();

        public (string? Browser, string? Os, DeviceType DeviceType) Classify(string? userAgent)
        {
            if (string.IsNullOrWhiteSpace(userAgent))
            {
                return (null, null, DeviceType.Unknown);
            }

            var info = _parser.Parse(userAgent);
            var browser = info.UA.Family == "Other" ? null : info.UA.Family;
            var os = info.OS.Family == "Other" ? null : info.OS.Family;

            if (info.Device.IsSpider || BotMarkers.Any(m => userAgent.Contains(m, StringComparison.OrdinalIgnoreCase)))
            {
                return (browser, os, DeviceType.Bot);
            }

            var deviceType = os switch
            {
                null => DeviceType.Unknown,
                "iOS" when info.Device.Family == "iPad" => DeviceType.Tablet,
                "Android" when !userAgent.Contains("Mobile", StringComparison.OrdinalIgnoreCase) => DeviceType.Tablet,
                "iOS" or "Android" => DeviceType.Mobile,
                _ => DeviceType.Desktop
            };

            return (browser, os, deviceType);
        }
    }
}
