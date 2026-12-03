using BuildService.UseCases.Reports;
using Microsoft.Extensions.DependencyInjection;

namespace BuildService.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services) => services
        .AddScoped<AnalyzeSubmissionHandler>()
        .AddScoped<ReadReportsHandler>();
}
