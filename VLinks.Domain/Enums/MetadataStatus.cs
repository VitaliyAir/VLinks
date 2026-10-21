namespace VLinks.Domain.Enums
{
    /// <summary>Состояние скачивания метаданных страницы</summary>
    public enum MetadataStatus
    {
        Pending = 0,
        Fetched = 1,
        Failed = 2,
        /// <summary>Клиент прислал заголовок сам — скачивать не нужно</summary>
        Skipped = 3
    }
}
