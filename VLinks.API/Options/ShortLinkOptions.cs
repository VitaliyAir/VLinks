namespace VLinks.API.Options
{
    public sealed class ShortLinkOptions
    {
        public const string SectionName = "ShortLinks";

        /// <summary>Публичная база коротких ссылок, например http://localhost:5210 (позже — отдельный короткий домен).</summary>
        public string BaseUrl { get; set; } = string.Empty;
    }
}
