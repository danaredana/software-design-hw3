using System.IO.Compression;

namespace BuildService.UseCases.Reports;

internal static class CheckProjectArchive
{
    public static (bool Success, string Details) Check(Stream content, CancellationToken cancellationToken)
    {
        try
        {
            using var archive = new ZipArchive(content, ZipArchiveMode.Read, leaveOpen: true);
            var hasProject = false;
            var hasSource = false;

            foreach (var entry in archive.Entries)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (entry.Name.Length == 0)
                    continue;

                var extension = Path.GetExtension(entry.Name);
                hasProject |= extension.Equals(".csproj", StringComparison.OrdinalIgnoreCase);
                hasSource |= extension.Equals(".cs", StringComparison.OrdinalIgnoreCase);

                if (hasProject && hasSource)
                    return (true, "The ZIP contains a C# project file and source code.");
            }

            return (false, (hasProject, hasSource) switch
            {
                (false, false) => "Missing .csproj and .cs files.",
                (false, true) => "Missing a .csproj file.",
                _ => "Missing a .cs file."
            });
        }
        catch (InvalidDataException)
        {
            return (false, "The file is not a readable ZIP archive.");
        }
    }
}
