using VLinks.Domain.Abstractions;

namespace VLinks.Domain.Errors
{
    public static class VShortLinkErrors
    {
        public static Error NotFound(Guid id) => new(
            "VShortLink.NotFound",
            $"Короткая ссылка с идентификатором '{id}' не найдена");

        public static readonly Error CodeNotFound = new(
            "VShortLink.CodeNotFound",
            "Короткая ссылка не найдена, выключена или истекла");

        public static readonly Error CodeGenerationFailed = new(
            "VShortLink.CodeGenerationFailed",
            "Не удалось подобрать свободный код короткой ссылки");
    }
}
