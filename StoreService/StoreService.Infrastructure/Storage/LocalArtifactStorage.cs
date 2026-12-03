using System.Security.Cryptography;
using StoreService.UseCases.Submissions;

namespace StoreService.Infrastructure.Storage;

internal sealed class LocalArtifactStorage(string directory) : IArtifactStorage
{
    public async Task<string> SaveAsync(Guid id, Stream content, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(directory);
        var path = GetPath(id);

        var file = new FileStream(
            path, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None, 64 * 1024, useAsync: true);

        try
        {
            await using (file)
            {
                await content.CopyToAsync(file, cancellationToken);
                file.Position = 0;
                var hash = await SHA256.HashDataAsync(file, cancellationToken);
                return Convert.ToHexString(hash);
            }
        }
        catch
        {
            File.Delete(path);
            throw;
        }
    }

    public Stream OpenRead(Guid id) => File.OpenRead(GetPath(id));

    public void Delete(Guid id) => File.Delete(GetPath(id));

    private string GetPath(Guid id) => Path.Combine(directory, id.ToString("N"));
}
