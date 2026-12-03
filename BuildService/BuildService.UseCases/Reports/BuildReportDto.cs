using BuildService.Entities.Models;

namespace BuildService.UseCases.Reports;

// DTO
public sealed record BuildReportDto(Guid SubmissionId, bool Success, string Details, DateTimeOffset CheckedAt)
{
    public string Status => Success ? "passed" : "failed";

    internal static BuildReportDto From(BuildReport report) =>
        new(report.SubmissionId, report.Success, report.Details, report.CheckedAt);
}
