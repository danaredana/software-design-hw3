using VyshBuild.ExternalServices;

namespace VyshBuild.UseCases.Assignments;

// Use case
internal sealed class GetAssignmentReportsHandler(IStoreServiceApi store, IBuildServiceApi build)
{
    public async Task<AssignmentReports> HandleAsync(string assignmentId, CancellationToken cancellationToken)
    {
        var submissions = await ServiceCall.ExecuteAsync(
            () => store.ListAsync(assignmentId, cancellationToken), "Store", cancellationToken);

        if (submissions.Length == 0)
            return new AssignmentReports(assignmentId, 0, 0, 0, []);

        var ids = submissions.Select(submission => submission.Id).ToArray();
        var reports = await ServiceCall.ExecuteAsync(
            () => build.ListAsync(ids, cancellationToken), "Build", cancellationToken);
        var reportsById = reports.ToDictionary(report => report.SubmissionId);

        var items = submissions.Select(submission =>
        {
            var report = reportsById.GetValueOrDefault(submission.Id);
            return new AssignmentSubmission(submission, report?.Status ?? "awaiting_analysis", report?.Success, report);
        }).ToArray();

        return new AssignmentReports(
            assignmentId,
            items.Count(item => item.Success == true),
            items.Count(item => item.Success == false),
            items.Count(item => item.Success is null),
            items);
    }
}
