namespace VLinks.Application.Abstractions.Services
{
    /// <summary>Полный адрес короткой ссылки по коду (база берётся из конфигурации API).</summary>
    public interface IShortUrlBuilder
    {
        string Build(string code);
    }
}
