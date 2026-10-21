namespace VLinks.Application.Links.Common
{
    public sealed class SaveLinkResponse
    {
        public Guid Id { get; init; }

        /// <summary>false — такой адрес уже был сохранён, вернули существующую ссылку</summary>
        public bool IsNew { get; init; }

        public string? ShortCode { get; init; }
        public string? ShortUrl { get; init; }
    }
}
