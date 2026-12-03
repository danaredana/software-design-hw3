namespace BuildService.UseCases.Reports;

// Use case
public sealed class ReadReportsHandler(IBuildReportRepository reports)
{
    public async Task<BuildReportDto?> FindAsync(Guid submissionId, CancellationToken cancellationToken)
    {
        var report = await reports.FindAsync(submissionId, cancellationToken);
        return report is null ? null : BuildReportDto.From(report);
    }

    public async Task<IReadOnlyList<BuildReportDto>> ListAsync(Guid[] submissionIds, CancellationToken cancellationToken)
    {
        var found = await reports.ListAsync(submissionIds, cancellationToken);
        return found.Select(BuildReportDto.From).ToArray();
    }
}
