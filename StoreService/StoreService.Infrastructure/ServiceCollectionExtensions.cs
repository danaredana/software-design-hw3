using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StoreService.Infrastructure.Data;
using StoreService.Infrastructure.Storage;
using StoreService.UseCases.Submissions;

namespace StoreService.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connection = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Set ConnectionStrings:DefaultConnection.");
        var directory = configuration["ArtifactStorage:Directory"]
            ?? throw new InvalidOperationException("Set ArtifactStorage:Directory.");

        return services.AddDbContext<StoreDbContext>(options => options.UseNpgsql(connection))
            .AddScoped<ISubmissionRepository, EfSubmissionRepository>()
            .AddSingleton<IArtifactStorage>(new LocalArtifactStorage(directory))
            .AddHostedService<MigrationRunner>();
    }
}
