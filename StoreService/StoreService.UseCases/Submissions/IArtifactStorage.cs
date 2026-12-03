namespace StoreService.UseCases.Submissions;

public interface IArtifactStorage
{
    Task<string> SaveAsync(Guid id, Stream content, CancellationToken cancellationToken);
    Stream OpenRead(Guid id);
    void Delete(Guid id);
}
