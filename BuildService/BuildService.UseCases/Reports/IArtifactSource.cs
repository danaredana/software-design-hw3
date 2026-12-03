namespace BuildService.UseCases.Reports;

public interface IArtifactSource
{
    Task<Stream?> OpenAsync(Guid submissionId, CancellationToken cancellationToken);
}
