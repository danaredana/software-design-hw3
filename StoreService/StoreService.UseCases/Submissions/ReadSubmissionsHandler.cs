namespace StoreService.UseCases.Submissions;

// Use case
public sealed class ReadSubmissionsHandler(ISubmissionRepository submissions, IArtifactStorage artifacts)
{
    public async Task<SubmissionDto?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var submission = await submissions.FindAsync(id, cancellationToken);
        return submission is null ? null : SubmissionDto.From(submission);
    }

    public async Task<IReadOnlyList<SubmissionDto>> ListAsync(string assignmentId, CancellationToken cancellationToken)
    {
        var items = await submissions.ListAsync(assignmentId, cancellationToken);
        return items.Select(SubmissionDto.From).ToArray();
    }

    public async Task<Stream?> OpenArtifactAsync(Guid id, CancellationToken cancellationToken)
    {
        var submission = await submissions.FindAsync(id, cancellationToken);
        return submission is null ? null : artifacts.OpenRead(submission.Id);
    }
}
