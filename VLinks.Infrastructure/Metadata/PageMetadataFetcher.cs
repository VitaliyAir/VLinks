using AngleSharp.Html.Parser;

namespace VLinks.Infrastructure.Metadata
{
    internal sealed record PageMetadata(string? Title, string? Description, string? FaviconUrl, string? PreviewImageUrl);

    /// <summary>Скачивает HTML (не больше 1 МБ) и достаёт заголовок, описание, иконку и картинку-превью (Open Graph).</summary>
    internal sealed class PageMetadataFetcher(HttpClient httpClient)
    {
        private const int MaxHtmlBytes = 1024 * 1024;

        public async Task<PageMetadata> FetchAsync(Uri url, CancellationToken cancellationToken)
        {
            using var response = await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            response.EnsureSuccessStatusCode();

            // Адрес после редиректов — от него считаются относительные ссылки.
            var pageUri = response.RequestMessage?.RequestUri ?? url;

            var mediaType = response.Content.Headers.ContentType?.MediaType;
            if (mediaType is not null && !mediaType.Contains("html", StringComparison.OrdinalIgnoreCase))
            {
                return new PageMetadata(null, null, new Uri(pageUri, "/favicon.ico").AbsoluteUri, null);
            }

            await using var body = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var html = new MemoryStream();
            var buffer = new byte[81920];
            int read;
            while (html.Length < MaxHtmlBytes
                   && (read = await body.ReadAsync(buffer.AsMemory(0, (int)Math.Min(buffer.Length, MaxHtmlBytes - html.Length)), cancellationToken)) > 0)
            {
                html.Write(buffer, 0, read);
            }

            html.Position = 0;
            var document = await new HtmlParser().ParseDocumentAsync(html, cancellationToken);

            string? Meta(string key) =>
                Clean(document.QuerySelector($"meta[property='{key}'], meta[name='{key}']")?.GetAttribute("content"));

            string? Absolute(string? href) =>
                href is not null && Uri.TryCreate(pageUri, href, out var absolute)
                    && (absolute.Scheme == Uri.UriSchemeHttp || absolute.Scheme == Uri.UriSchemeHttps)
                    ? absolute.AbsoluteUri
                    : null;

            var title = Meta("og:title") ?? Clean(document.Title);
            var description = Meta("og:description") ?? Meta("description");
            var image = Absolute(Meta("og:image"));
            var icon = Absolute(Clean(document.QuerySelector("link[rel~='icon']")?.GetAttribute("href")))
                ?? new Uri(pageUri, "/favicon.ico").AbsoluteUri;

            return new PageMetadata(title, description, icon, image);
        }

        private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
