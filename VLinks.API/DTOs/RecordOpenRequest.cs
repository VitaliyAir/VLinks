using VLinks.Domain.Enums;

namespace VLinks.API.DTOs
{
    public sealed class RecordOpenRequest
    {
        public ClickSource Source { get; init; } = ClickSource.App;
    }
}
