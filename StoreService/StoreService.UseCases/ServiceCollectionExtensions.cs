using Microsoft.Extensions.DependencyInjection;
using StoreService.UseCases.Submissions;

namespace StoreService.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services) => services
        .AddScoped<SaveSubmissionHandler>()
        .AddScoped<ReadSubmissionsHandler>();
}
