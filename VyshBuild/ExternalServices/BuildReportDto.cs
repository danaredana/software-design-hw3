namespace VyshBuild.ExternalServices;

// DTO
public sealed record BuildReportDto(
    Guid SubmissionId, bool Success, string Details, DateTimeOffset CheckedAt, string Status);
