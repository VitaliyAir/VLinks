using System.Net;
using System.Net.Sockets;

namespace VLinks.Infrastructure.Metadata
{
    /// <summary>
    /// Защита от SSRF: сервер скачивает страницы только с публичных адресов (не localhost, не локальная сеть,
    /// не адрес метаданных облака 169.254.169.254). Проверяется каждое соединение, в том числе после редиректа,
    /// и подключение идёт именно к проверенному IP (DNS rebinding не проходит).
    /// </summary>
    internal static class PublicAddressGuard
    {
        public static async ValueTask<Stream> ConnectAsync(SocketsHttpConnectionContext context, CancellationToken cancellationToken)
        {
            var host = context.DnsEndPoint.Host;
            var addresses = await Dns.GetHostAddressesAsync(host, cancellationToken);
            var address = addresses.FirstOrDefault(IsPublic)
                ?? throw new HttpRequestException($"Адрес '{host}' не публичный — запрос запрещён");

            var socket = new Socket(address.AddressFamily, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
            try
            {
                await socket.ConnectAsync(new IPEndPoint(address, context.DnsEndPoint.Port), cancellationToken);
                return new NetworkStream(socket, ownsSocket: true);
            }
            catch
            {
                socket.Dispose();
                throw;
            }
        }

        internal static bool IsPublic(IPAddress address)
        {
            if (address.IsIPv4MappedToIPv6)
            {
                address = address.MapToIPv4();
            }

            if (IPAddress.IsLoopback(address))
            {
                return false;
            }

            if (address.AddressFamily == AddressFamily.InterNetworkV6)
            {
                return !(address.IsIPv6LinkLocal || address.IsIPv6SiteLocal || address.IsIPv6UniqueLocal
                    || address.IsIPv6Multicast || address.Equals(IPAddress.IPv6Any));
            }

            var b = address.GetAddressBytes();
            return b[0] switch
            {
                0 or 10 or 127 => false,
                100 when b[1] >= 64 && b[1] <= 127 => false,   // CGNAT 100.64.0.0/10
                169 when b[1] == 254 => false,                 // link-local, метаданные облака
                172 when b[1] >= 16 && b[1] <= 31 => false,
                192 when b[1] == 168 => false,
                >= 224 => false,                               // multicast и зарезервированные
                _ => true
            };
        }
    }
}
