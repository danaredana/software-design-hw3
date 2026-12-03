using Microsoft.EntityFrameworkCore;
using Npgsql;
using StoreService.Entities.Models;
using StoreService.UseCases.Submissions;

namespace StoreService.Infrastructure.Data;

// Repository implementation
internal sealed class EfSubmissionRepository(StoreDbContext db) : ISubmissionRepository
{
    public async Task<Submission> GetOrAddAsync(Submission submission, CancellationToken cancellationToken)
    {
        db.Submissions.Add(submission);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return submission;
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: "IX_submissions_IdempotencyKey" })
        {
            db.Entry(submission).State = EntityState.Detached;
            return await db.Submissions.AsNoTracking()
                .SingleAsync(item => item.IdempotencyKey == submission.IdempotencyKey, cancellationToken);
        }
    }

    public Task<Submission?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        db.Submissions.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Submission>> ListAsync(string assignmentId, CancellationToken cancellationToken) =>
        await db.Submissions.AsNoTracking().Where(item => item.AssignmentId == assignmentId)
            .OrderBy(item => item.ReceivedAt).ThenBy(item => item.Id).ToListAsync(cancellationToken);
}
