using VLinks.Domain.Abstractions;

namespace VLinks.Domain.Errors
{
    public static class VLinkErrors
    {
        public static Error NotFound(Guid id) => new(
            "VLink.NotFound",
            $"Ссылка с идентификатором '{id}' не найдена");

        public static readonly Error InvalidUrl = new(
            "VLink.InvalidUrl",
            "Адрес должен быть абсолютной ссылкой http или https");

        public static readonly Error FolderNotFound = new(
            "VLink.FolderNotFound",
            "Папка не найдена");
    }
}
