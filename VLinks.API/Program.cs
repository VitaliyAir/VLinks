using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using VLinks.API.Startup;
using VLinks.Application;
using VLinks.Application.Abstractions.Data;
using VLinks.Infrastructure;
using VLinks.Infrastructure.Persistence.Database;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers(options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.IncludeFields = true;
    });

builder.Services.AddDbContextFactory<VLinksDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("VLinksDbConnection"), npgsqlOptions =>
    {
        npgsqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorCodesToAdd: null);
    });

    // VClick не фильтруется по IsDeleted, а его VLink фильтруется: клики удалённых ссылок остаются намеренно.
    options.ConfigureWarnings(w => w.Ignore(CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning));
});

builder.Services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<VLinksDbContext>());
builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.AddDependencies(builder.Configuration);
builder.Services.AddKeycloakAuthentication(builder.Configuration);
builder.Services.AddKeycloakAuthorization(builder.Configuration);

// Настоящий IP посетителя короткой ссылки за прокси. По умолчанию доверяем только loopback. В Docker короткие ссылки
// идут прямо в API (опубликованный порт), а через nginx UI — только /api без IP, поэтому сеть Docker не доверяем.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
});

var app = builder.Build();

app.UseForwardedHeaders();

if (!app.Environment.IsProduction())
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<VLinksDbContext>().Database.Migrate();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
