using StoreService.Entities.Models;

namespace StoreService.UseCases.Submissions;

// DTO
public sealed record SubmissionDto(
    Guid Id, string StudentId, string AssignmentId, string FileName, DateTimeOffset ReceivedAt)
{
    internal static SubmissionDto From(Submission submission) => new(
        submission.Id, submission.StudentId, submission.AssignmentId, submission.FileName, submission.ReceivedAt);
}
