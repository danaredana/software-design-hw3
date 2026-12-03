namespace BuildService.Entities.Models;

// Aggregate root
public sealed class BuildReport
{
    public BuildReport(Guid submissionId, bool success, string details, DateTimeOffset checkedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(details);

        SubmissionId = submissionId;
        Success = success;
        Details = details;
        CheckedAt = checkedAt;
    }

    public Guid SubmissionId { get; }
    public bool Success { get; }
    public string Details { get; }
    public DateTimeOffset CheckedAt { get; }
}
