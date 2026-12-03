using BuildService.Entities.Models;

namespace BuildService.UseCases.Reports;

// Repository
public interface IBuildReportRepository
{
    Task<BuildReport?> FindAsync(Guid submissionId, CancellationToken cancellationToken);
    Task<BuildReport> GetOrAddAsync(BuildReport report, CancellationToken cancellationToken);
    Task<IReadOnlyList<BuildReport>> ListAsync(Guid[] submissionIds, CancellationToken cancellationToken);
}
