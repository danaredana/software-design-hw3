using StoreService.Entities.Models;

namespace StoreService.UseCases.Submissions;

// Use case
public sealed class SaveSubmissionHandler(
    ISubmissionRepository submissions, IArtifactStorage artifacts, TimeProvider clock)
{
    public async Task<SaveSubmissionResult> HandleAsync(
        string studentId, string assignmentId, string fileName, string idempotencyKey,
        Stream content, CancellationToken cancellationToken)
    {
        var id = Guid.NewGuid();
        var hash = await artifacts.SaveAsync(id, content, cancellationToken);
        var receivedAt = DateTimeOffset.FromUnixTimeMilliseconds(clock.GetUtcNow().ToUnixTimeMilliseconds());
        var candidate = new Submission(id, studentId, assignmentId, fileName, receivedAt, idempotencyKey, hash);
        var stored = await submissions.GetOrAddAsync(candidate, cancellationToken);

        if (stored.Id != id)
            artifacts.Delete(id);

        return stored.Matches(candidate)
            ? new SaveSubmissionResult(SubmissionDto.From(stored))
            : new SaveSubmissionResult(null);
    }
}

public sealed record SaveSubmissionResult(SubmissionDto? Submission);
