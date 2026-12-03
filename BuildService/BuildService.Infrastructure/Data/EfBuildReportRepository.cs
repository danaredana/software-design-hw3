using BuildService.Entities.Models;
using BuildService.UseCases.Reports;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BuildService.Infrastructure.Data;

// Repository implementation
internal sealed class EfBuildReportRepository(BuildDbContext db) : IBuildReportRepository
{
    public Task<BuildReport?> FindAsync(Guid submissionId, CancellationToken cancellationToken) =>
        db.Reports.AsNoTracking().SingleOrDefaultAsync(item => item.SubmissionId == submissionId, cancellationToken);

    public async Task<BuildReport> GetOrAddAsync(BuildReport report, CancellationToken cancellationToken)
    {
        db.Reports.Add(report);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return report;
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: "PK_build_reports" })
        {
            db.Entry(report).State = EntityState.Detached;
            return await db.Reports.AsNoTracking()
                .SingleAsync(item => item.SubmissionId == report.SubmissionId, cancellationToken);
        }
    }

    public async Task<IReadOnlyList<BuildReport>> ListAsync(Guid[] submissionIds, CancellationToken cancellationToken) =>
        await db.Reports.AsNoTracking().Where(item => submissionIds.Contains(item.SubmissionId))
            .ToListAsync(cancellationToken);
}
