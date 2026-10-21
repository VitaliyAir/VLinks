using System.Threading.Channels;
using VLinks.Application.Abstractions.Services;

namespace VLinks.Infrastructure.Clicks
{
    /// <summary>
    /// Очередь кликов в памяти. Ограничена 10 000 записей: при наплыве ботов лишние клики отбрасываются,
    /// а не съедают память. Потеря очереди при падении процесса допустима.
    /// </summary>
    internal sealed class ClickQueue : IClickQueue
    {
        private readonly Channel<ClickRecord> _channel = Channel.CreateBounded<ClickRecord>(
            new BoundedChannelOptions(10_000) { SingleReader = true, FullMode = BoundedChannelFullMode.DropWrite });

        public ChannelReader<ClickRecord> Reader => _channel.Reader;

        public void Enqueue(ClickRecord click) => _channel.Writer.TryWrite(click);
    }
}
