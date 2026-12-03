using System.Net;
using BuildService.UseCases.Reports;

namespace BuildService.Infrastructure.ExternalServices.StoreService;

internal sealed class StoreArtifactSource(IStoreServiceApi api) : IArtifactSource
{
    public async Task<Stream?> OpenAsync(Guid submissionId, CancellationToken cancellationToken)
    {
        using var response = await api.GetArtifactAsync(submissionId, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        var archive = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        return new MemoryStream(archive, writable: false);
    }
}
