using Microsoft.Extensions.Options;
using VLinks.API.Options;
using VLinks.Application.Abstractions.Services;

namespace VLinks.API.Services
{
    public sealed class ShortUrlBuilder(IOptions<ShortLinkOptions> options) : IShortUrlBuilder
    {
        private readonly string _baseUrl = options.Value.BaseUrl.TrimEnd('/');

        public string Build(string code) => $"{_baseUrl}/{code}";
    }
}
