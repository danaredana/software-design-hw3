using StoreService.Entities.Models;

namespace StoreService.UseCases.Submissions;

// Repository
public interface ISubmissionRepository
{
    Task<Submission> GetOrAddAsync(Submission submission, CancellationToken cancellationToken);
    Task<Submission?> FindAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Submission>> ListAsync(string assignmentId, CancellationToken cancellationToken);
}
