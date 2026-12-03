using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using StoreService.UseCases.Submissions;

namespace StoreService.Presentation.Endpoints;

public static class SubmissionEndpoints
{
    public const int MaxFileBytes = 10 * 1024 * 1024;

    public static void MapSubmissionEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/internal/submissions");
        group.MapPost("", SaveAsync).DisableAntiforgery();
        group.MapGet("/{id:guid}", GetAsync);
        group.MapGet("/{id:guid}/artifact", OpenArtifactAsync);
        group.MapGet("", ListAsync);
    }

    private static async Task<IResult> SaveAsync(
        [FromForm] string studentId, [FromForm] string assignmentId, IFormFile file,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        SaveSubmissionHandler handler, CancellationToken cancellationToken)
    {
        studentId = studentId.Trim();
        assignmentId = assignmentId.Trim();
        var fileName = Path.GetFileName(file.FileName.Replace('\\', '/'));
        if (studentId.Length is 0 or > 128 || assignmentId.Length is 0 or > 128 ||
            fileName.Length is 0 or > 255 || idempotencyKey is null || idempotencyKey.Length > 128 ||
            string.IsNullOrWhiteSpace(idempotencyKey) || idempotencyKey.Any(char.IsControl))
        {
            return Results.Problem(statusCode: 400, title: "Invalid submission metadata.");
        }

        if (file.Length > MaxFileBytes)
            return Results.Problem(statusCode: 413, title: "The upload exceeds 10 MiB.");

        await using var stream = file.OpenReadStream();
        var result = await handler.HandleAsync(studentId, assignmentId, fileName, idempotencyKey, stream, cancellationToken);
        return result.Submission is { } submission
            ? Results.Ok(submission)
            : Results.Problem(statusCode: 409, title: "The idempotency key belongs to a different submission.");
    }

    private static async Task<IResult> GetAsync(
        Guid id, ReadSubmissionsHandler handler, CancellationToken cancellationToken)
    {
        var submission = await handler.FindAsync(id, cancellationToken);
        return submission is null ? Results.NotFound() : Results.Ok(submission);
    }

    private static async Task<IResult> OpenArtifactAsync(
        Guid id, ReadSubmissionsHandler handler, CancellationToken cancellationToken)
    {
        var content = await handler.OpenArtifactAsync(id, cancellationToken);
        return content is null ? Results.NotFound() : Results.File(content, "application/octet-stream");
    }

    private static async Task<IResult> ListAsync(
        string assignmentId, ReadSubmissionsHandler handler, CancellationToken cancellationToken) =>
        Results.Ok(await handler.ListAsync(assignmentId, cancellationToken));
}
