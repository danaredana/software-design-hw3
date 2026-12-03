using Microsoft.AspNetCore.Mvc;
using VyshBuild.ExternalServices;
using VyshBuild.UseCases;
using VyshBuild.UseCases.Assignments;

namespace VyshBuild.Presentation;

internal static class SubmissionEndpoints
{
    public const int MaxFileBytes = 10 * 1024 * 1024;

    public static void MapSubmissionEndpoints(this WebApplication app)
    {
        app.MapPost("/submissions", SubmitAsync).DisableAntiforgery()
            .Produces<SubmissionWithReport>(StatusCodes.Status201Created)
            .ProducesProblem(400).ProducesProblem(409).ProducesProblem(413)
            .ProducesProblem(502).ProducesProblem(503).ProducesProblem(504)
            .WithSummary("Upload a C# project ZIP and check its structure.");

        app.MapPost("/submissions/{id:guid}/analysis", AnalyzeAsync)
            .Produces<BuildReportDto>().ProducesProblem(404)
            .ProducesProblem(502).ProducesProblem(503).ProducesProblem(504)
            .WithSummary("Run or resume analysis for a stored submission.");

        app.MapGet("/submissions/{id:guid}", GetSubmissionAsync)
            .Produces<SubmissionDto>().ProducesProblem(404).ProducesProblem(503).ProducesProblem(504)
            .WithSummary("Read the submission metadata.");

        app.MapGet("/submissions/{id:guid}/report", GetReportAsync)
            .Produces<BuildReportDto>().ProducesProblem(404).ProducesProblem(503).ProducesProblem(504)
            .WithName("GetSubmissionReport")
            .WithSummary("Read the report for one submission.");

        app.MapGet("/assignments/{assignmentId}/reports", GetAssignmentReportsAsync)
            .Produces<AssignmentReports>().ProducesProblem(400).ProducesProblem(503).ProducesProblem(504)
            .WithSummary("Read the reports and totals for an assignment.");
    }

    private static async Task<IResult> SubmitAsync(
        [FromForm] string studentId, [FromForm] string assignmentId, IFormFile file,
        [FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
        SubmissionWorkflow workflow, CancellationToken cancellationToken)
    {
        studentId = studentId.Trim();
        assignmentId = assignmentId.Trim();
        var fileName = Path.GetFileName(file.FileName.Replace('\\', '/'));
        if (!IsValid(studentId, 128) || !IsValid(assignmentId, 128) ||
            !IsValid(fileName, 255) || !IsValid(idempotencyKey, 128))
        {
            return Results.Problem(statusCode: 400, title: "Invalid submission metadata.");
        }

        if (file.Length > MaxFileBytes)
            return Results.Problem(statusCode: 413, title: "The upload exceeds 10 MiB.");

        await using var stream = file.OpenReadStream();
        return await ExecuteAsync(async () =>
        {
            var result = await workflow.SubmitAsync(
                studentId, assignmentId, stream, fileName, idempotencyKey, cancellationToken);
            return Results.CreatedAtRoute("GetSubmissionReport", new { id = result.Submission.Id }, result);
        });
    }

    private static Task<IResult> AnalyzeAsync(Guid id, SubmissionWorkflow workflow, CancellationToken cancellationToken) =>
        ExecuteAsync(async () => Results.Ok(await workflow.AnalyzeAsync(id, cancellationToken)));

    private static Task<IResult> GetSubmissionAsync(Guid id, SubmissionWorkflow workflow, CancellationToken cancellationToken) =>
        ExecuteAsync(async () => Results.Ok(await workflow.GetSubmissionAsync(id, cancellationToken)));

    private static Task<IResult> GetReportAsync(Guid id, SubmissionWorkflow workflow, CancellationToken cancellationToken) =>
        ExecuteAsync(async () => Results.Ok(await workflow.GetReportAsync(id, cancellationToken)));

    private static Task<IResult> GetAssignmentReportsAsync(
        string assignmentId, GetAssignmentReportsHandler handler, CancellationToken cancellationToken)
    {
        assignmentId = assignmentId.Trim();
        if (!IsValid(assignmentId, 128))
            return Task.FromResult(Results.Problem(statusCode: 400, title: "Invalid assignment ID."));

        return ExecuteAsync(async () => Results.Ok(await handler.HandleAsync(assignmentId, cancellationToken)));
    }

    private static async Task<IResult> ExecuteAsync(Func<Task<IResult>> action)
    {
        try
        {
            return await action();
        }
        catch (DependencyException exception)
        {
            var extensions = new Dictionary<string, object?>();
            if (exception.SubmissionId is { } id)
                extensions["submissionId"] = id;

            return Results.Problem(statusCode: exception.StatusCode, title: exception.Message, extensions: extensions);
        }
    }

    private static bool IsValid(string value, int maxLength) =>
        value.Length <= maxLength && !string.IsNullOrWhiteSpace(value) && !value.Any(char.IsControl);
}
