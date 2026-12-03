using BuildService.UseCases.Reports;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BuildService.Presentation.Endpoints;

public static class BuildEndpoints
{
    public static void MapBuildEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/internal/reports");
        group.MapPost("/{id:guid}", AnalyzeAsync);
        group.MapGet("/{id:guid}", GetAsync);
        group.MapPost("/query", ListAsync);
    }

    private static async Task<IResult> AnalyzeAsync(
        Guid id, AnalyzeSubmissionHandler handler, CancellationToken cancellationToken)
    {
        try
        {
            var report = await handler.HandleAsync(id, cancellationToken);
            return report is null ? Results.NotFound() : Results.Ok(report);
        }
        catch (HttpRequestException)
        {
            return Results.Problem(statusCode: 502, title: "Build could not read the artifact from Store.");
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Results.Problem(statusCode: 504, title: "Store did not return the artifact in time.");
        }
    }

    private static async Task<IResult> GetAsync(
        Guid id, ReadReportsHandler handler, CancellationToken cancellationToken)
    {
        var report = await handler.FindAsync(id, cancellationToken);
        return report is null ? Results.NotFound() : Results.Ok(report);
    }

    private static async Task<IResult> ListAsync(
        Guid[] submissionIds, ReadReportsHandler handler, CancellationToken cancellationToken) =>
        Results.Ok(await handler.ListAsync(submissionIds, cancellationToken));
}
