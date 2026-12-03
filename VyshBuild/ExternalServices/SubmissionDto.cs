namespace VyshBuild.ExternalServices;

// DTO
public sealed record SubmissionDto(
    Guid Id, string StudentId, string AssignmentId, string FileName, DateTimeOffset ReceivedAt);
