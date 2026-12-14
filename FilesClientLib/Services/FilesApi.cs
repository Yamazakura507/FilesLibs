using IKP.Client.Api.Services;
using IKP.Client.Files.Models.Responses;
using System.Net.Http.Headers;

namespace IKP.Client.Files.Services;

/// <summary>
/// The file operations of the server.
/// </summary>
public sealed class FilesApi(ApiClient client)
{
    /// <summary>
    /// Uploads the content of a file and returns the metadata of the stored file.
    /// </summary>
    /// <param name="content">The content of the file.</param>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="contentType">The media type of the file.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The metadata of the stored file.</returns>
    public async Task<StoredFileResponse> UploadAsync(byte[] content, string fileName, string contentType = "application/octet-stream", CancellationToken cancellationToken = default)
    {
        using ByteArrayContent body = new(content);
        body.Headers.ContentType = new MediaTypeHeaderValue(contentType);

        return await client.UploadWithHeadersAsync<StoredFileResponse>(
            "api/files",
            body,
            new Dictionary<string, string>
            {
                ["X-File-Name"] = fileName,
                ["X-File-Expected-Size"] = content.Length.ToString(System.Globalization.CultureInfo.InvariantCulture)
            },
            cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Downloads the content of a file.
    /// </summary>
    /// <param name="fileId">The identifier of the file.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The content of the file and its media type.</returns>
    public Task<(byte[] Content, string ContentType)> DownloadAsync(Guid fileId, CancellationToken cancellationToken = default)
        => client.DownloadAsync($"api/files/{fileId}/content", cancellationToken);

    /// <summary>
    /// Deletes a file.
    /// </summary>
    /// <param name="fileId">The identifier of the file.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public Task DeleteAsync(Guid fileId, CancellationToken cancellationToken = default)
        => client.DeleteAsync($"api/files/{fileId}", cancellationToken);

    /// <summary>
    /// Downloads an object of the storage by its key. The objects of the storage are the resources
    /// of the clients: the icons, the animations, the language packages and the templates.
    /// </summary>
    /// <param name="storageKey">The key of the object, for example <c>Clients/Common/Resources/Icons/logo.svg</c>.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The content of the object and its media type.</returns>
    public Task<(byte[] Content, string ContentType)> DownloadManagedAsync(string storageKey, CancellationToken cancellationToken = default)
        => client.DownloadAsync($"api/files/managed/{Uri.EscapeDataString(storageKey)}", cancellationToken);
}
