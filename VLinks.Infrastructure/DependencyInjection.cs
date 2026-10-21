using System.Net;
using Microsoft.Extensions.DependencyInjection;
using VLinks.Application.Abstractions.Services;
using VLinks.Infrastructure.Clicks;
using VLinks.Infrastructure.Metadata;

namespace VLinks.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddSingleton<MetadataQueue>();
            services.AddSingleton<IMetadataQueue>(sp => sp.GetRequiredService<MetadataQueue>());
            services.AddSingleton<ClickQueue>();
            services.AddSingleton<IClickQueue>(sp => sp.GetRequiredService<ClickQueue>());
            services.AddSingleton<UserAgentClassifier>();

            services.AddHttpClient<PageMetadataFetcher>(client =>
                {
                    client.Timeout = TimeSpan.FromSeconds(10);
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (compatible; VLinksBot/1.0)");
                })
                .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
                {
                    AllowAutoRedirect = true,
                    MaxAutomaticRedirections = 5,
                    AutomaticDecompression = DecompressionMethods.All,
                    ConnectCallback = PublicAddressGuard.ConnectAsync
                });

            services.AddHostedService<MetadataBackgroundService>();
            services.AddHostedService<ClickWriterService>();

            return services;
        }
    }
}
