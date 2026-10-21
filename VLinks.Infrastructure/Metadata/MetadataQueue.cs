using System.Threading.Channels;
using VLinks.Application.Abstractions.Services;

namespace VLinks.Infrastructure.Metadata
{
    internal sealed record MetadataRequest(Guid LinkId, bool Overwrite);

    /// <summary>Очередь в памяти процесса; при перезапуске Pending-ссылки ставятся заново (MetadataBackgroundService).</summary>
    internal sealed class MetadataQueue : IMetadataQueue
    {
        private readonly Channel<MetadataRequest> _channel =
            Channel.CreateUnbounded<MetadataRequest>(new UnboundedChannelOptions { SingleReader = true });

        public ChannelReader<MetadataRequest> Reader => _channel.Reader;

        public void Enqueue(Guid linkId, bool overwrite = false) =>
            _channel.Writer.TryWrite(new MetadataRequest(linkId, overwrite));
    }
}
