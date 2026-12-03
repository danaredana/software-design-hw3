namespace StoreService.Entities.Models;

// Aggregate root
public sealed class Submission
{
    public Submission(
        Guid id, string studentId, string assignmentId, string fileName,
        DateTimeOffset receivedAt, string idempotencyKey, string fileHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(studentId);
        ArgumentException.ThrowIfNullOrWhiteSpace(assignmentId);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        ArgumentException.ThrowIfNullOrWhiteSpace(idempotencyKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileHash);

        Id = id;
        StudentId = studentId;
        AssignmentId = assignmentId;
        FileName = fileName;
        ReceivedAt = receivedAt;
        IdempotencyKey = idempotencyKey;
        FileHash = fileHash;
    }

    public Guid Id { get; }
    public string StudentId { get; }
    public string AssignmentId { get; }
    public string FileName { get; }
    public DateTimeOffset ReceivedAt { get; }
    public string IdempotencyKey { get; }
    public string FileHash { get; }

    public bool Matches(Submission submission) =>
        StudentId == submission.StudentId &&
        AssignmentId == submission.AssignmentId &&
        FileName == submission.FileName &&
        FileHash == submission.FileHash;
}
