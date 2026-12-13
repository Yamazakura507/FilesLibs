using IKP.Client.Files.Services;
using System.Collections.Concurrent;

namespace IKP.Client.Files.Models;

/// <summary>
/// Reads the resources of the clients from the storage of the server and keeps them in memory,
/// so that the repeated requests of the same resource do not reach the network.
/// </summary>
public sealed class ResourceCache(FilesApi files)
{
    private readonly ConcurrentDictionary<string, Task<byte[]>> cache = new(StringComparer.Ordinal);

    /// <summary>
    /// Reads a resource and keeps it in the cache.
    /// </summary>
    /// <param name="storageKey">The key of the resource.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The content of the resource.</returns>
    public Task<byte[]> GetAsync(string storageKey, CancellationToken cancellationToken = default)
        => cache.GetOrAdd(storageKey, key => LoadAsync(key, cancellationToken));

    /// <summary>
    /// Removes a resource from the cache.
    /// </summary>
    /// <param name="storageKey">The key of the resource.</param>
    public void Invalidate(string storageKey) => cache.TryRemove(storageKey, out _);

    /// <summary>
    /// Removes every resource from the cache.
    /// </summary>
    public void Clear() => cache.Clear();

    private async Task<byte[]> LoadAsync(string storageKey, CancellationToken cancellationToken)
    {
        (byte[] content, _) = await files.DownloadManagedAsync(storageKey, cancellationToken).ConfigureAwait(false);

        return content;
    }
}
