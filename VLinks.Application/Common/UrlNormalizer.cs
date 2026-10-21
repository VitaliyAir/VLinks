namespace VLinks.Application.Common
{
    public sealed record NormalizedUrl(string Url, string Normalized, string Domain);

    /// <summary>
    /// Нормализация адреса для поиска дубликатов: только http/https, схема и хост в нижнем регистре,
    /// без порта по умолчанию, без #фрагмента и без параметров отслеживания (utm_*, fbclid, gclid ...).
    /// </summary>
    public static class UrlNormalizer
    {
        private static readonly HashSet<string> TrackingParameters = new(StringComparer.OrdinalIgnoreCase)
        {
            "fbclid", "gclid", "dclid", "yclid", "msclkid", "mc_cid", "mc_eid", "igshid", "_ga", "ref_src"
        };

        public static bool TryNormalize(string? url, out NormalizedUrl result)
        {
            result = null!;

            if (string.IsNullOrWhiteSpace(url)
                || !Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)
                || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
                || string.IsNullOrEmpty(uri.Host))
            {
                return false;
            }

            var query = string.Join("&", uri.Query.TrimStart('?')
                .Split('&', StringSplitOptions.RemoveEmptyEntries)
                .Where(pair => !IsTracking(pair.Split('=', 2)[0])));

            var normalized = new UriBuilder(uri)
            {
                Scheme = uri.Scheme.ToLowerInvariant(),
                Host = uri.Host.ToLowerInvariant(),
                Port = uri.IsDefaultPort ? -1 : uri.Port,
                Query = query,
                Fragment = string.Empty
            }.Uri.AbsoluteUri;

            var host = uri.Host.ToLowerInvariant();
            var domain = host.StartsWith("www.", StringComparison.Ordinal) ? host[4..] : host;

            result = new NormalizedUrl(url.Trim(), normalized, domain);
            return true;
        }

        private static bool IsTracking(string name) =>
            name.StartsWith("utm_", StringComparison.OrdinalIgnoreCase) || TrackingParameters.Contains(name);
    }
}
