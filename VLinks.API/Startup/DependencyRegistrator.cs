using VLinks.API.Auth;
using VLinks.API.Options;
using VLinks.API.Services;
using VLinks.Application.Abstractions.Services;

namespace VLinks.API.Startup
{
    public static class DependencyRegistrator
    {
        public static void AddDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpContextAccessor();
            services.AddTransient<ICurrentUserService, CurrentUserService>();
            services.AddSingleton<UserProvisioner>();
            services.Configure<ShortLinkOptions>(configuration.GetSection(ShortLinkOptions.SectionName));
            services.AddSingleton<IShortUrlBuilder, ShortUrlBuilder>();
        }
    }
}
