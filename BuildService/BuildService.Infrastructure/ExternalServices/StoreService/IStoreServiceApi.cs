using Refit;

namespace BuildService.Infrastructure.ExternalServices.StoreService;

internal interface IStoreServiceApi
{
    [Get("/internal/submissions/{id}/artifact")]
    Task<HttpResponseMessage> GetArtifactAsync(Guid id, CancellationToken cancellationToken);
}
