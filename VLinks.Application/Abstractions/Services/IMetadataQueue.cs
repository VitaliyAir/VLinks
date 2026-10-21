namespace VLinks.Application.Abstractions.Services
{
    /// <summary>Очередь фонового скачивания метаданных страницы (заголовок, описание, иконка, превью).</summary>
    public interface IMetadataQueue
    {
        /// <param name="overwrite">true — перезаписать уже заполненные поля (ручное обновление), false — заполнить только пустые</param>
        void Enqueue(Guid linkId, bool overwrite = false);
    }
}
