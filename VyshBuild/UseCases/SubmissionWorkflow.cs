using Refit;
using VyshBuild.ExternalServices;

namespace VyshBuild.UseCases;

internal sealed class SubmissionWorkflow(IStoreServiceApi store, IBuildServiceApi build)
{
    public async Task<SubmissionWithReport> SubmitAsync(
        string studentId, string assignmentId, Stream file, string fileName,
        string idempotencyKey, CancellationToken cancellationToken)
    {
        var part = new StreamPart(file, fileName, "application/octet-stream");
        var submission = await ServiceCall.ExecuteAsync(
            () => store.SaveAsync(studentId, assignmentId, part, idempotencyKey, cancellationToken),
            "Store", cancellationToken);

        var report = await AnalyzeAsync(submission.Id, cancellationToken);
        return new SubmissionWithReport(submission, report);
    }

    public Task<BuildReportDto> AnalyzeAsync(Guid id, CancellationToken cancellationToken) => ServiceCall.ExecuteAsync(
        () => build.AnalyzeAsync(id, cancellationToken), "Build", cancellationToken, id);

    public Task<SubmissionDto> GetSubmissionAsync(Guid id, CancellationToken cancellationToken) => ServiceCall.ExecuteAsync(
        () => store.GetAsync(id, cancellationToken), "Store", cancellationToken, id);

    public Task<BuildReportDto> GetReportAsync(Guid id, CancellationToken cancellationToken) => ServiceCall.ExecuteAsync(
        () => build.GetReportAsync(id, cancellationToken), "Build", cancellationToken, id);
}
