using BuildService.Infrastructure.Data;
using BuildService.Infrastructure.ExternalServices.StoreService;
using BuildService.UseCases.Reports;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Refit;

namespace BuildService.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connection = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Set ConnectionStrings:DefaultConnection.");
        var storeUrl = configuration["StoreApi:BaseUrl"]
            ?? throw new InvalidOperationException("Set StoreApi:BaseUrl.");

        services.AddRefitClient<IStoreServiceApi>().ConfigureHttpClient(client =>
        {
            client.BaseAddress = new Uri(storeUrl);
            client.Timeout = TimeSpan.FromSeconds(5);
        });

        return services.AddDbContext<BuildDbContext>(options => options.UseNpgsql(connection))
            .AddScoped<IBuildReportRepository, EfBuildReportRepository>()
            .AddScoped<IArtifactSource, StoreArtifactSource>()
            .AddHostedService<MigrationRunner>();
    }
}
