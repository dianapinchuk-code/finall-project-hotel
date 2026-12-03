using System.Collections.Concurrent;
using Application.Common.Interfaces.Services;

namespace Tests.Common.TestDoubles;

public class InMemoryFileStorage : IFileStorage
{
    public ConcurrentDictionary<string, byte[]> StoredFiles { get; } = new();

    public async Task SaveAsync(string relativePath, Stream content, CancellationToken cancellationToken)
    {
        using var ms = new MemoryStream();
        await content.CopyToAsync(ms, cancellationToken);
        StoredFiles[relativePath] = ms.ToArray();
    }
}