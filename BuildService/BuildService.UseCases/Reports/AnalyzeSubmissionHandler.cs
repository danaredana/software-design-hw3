using BuildService.Entities.Models;

namespace BuildService.UseCases.Reports;

// Use case
public sealed class AnalyzeSubmissionHandler(
    IBuildReportRepository reports, IArtifactSource artifacts, TimeProvider clock)
{
    public async Task<BuildReportDto?> HandleAsync(Guid submissionId, CancellationToken cancellationToken)
    {
        var existing = await reports.FindAsync(submissionId, cancellationToken);
        if (existing is not null)
            return BuildReportDto.From(existing);

        await using var content = await artifacts.OpenAsync(submissionId, cancellationToken);
        if (content is null)
            return null;

        var (success, details) = CheckProjectArchive.Check(content, cancellationToken);
        var checkedAt = DateTimeOffset.FromUnixTimeMilliseconds(clock.GetUtcNow().ToUnixTimeMilliseconds());
        var report = new BuildReport(submissionId, success, details, checkedAt);
        var saved = await reports.GetOrAddAsync(report, cancellationToken);
        return BuildReportDto.From(saved);
    }
}
