namespace IKP.Client.Files.Models.Responses
{
    /// <summary>
    /// Contains the metadata of a stored file.
    /// </summary>
    public sealed class StoredFileResponse
    {
        /// <summary>
        /// Gets or sets the identifier of the file.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        public string OriginalFileName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the media type of the file.
        /// </summary>
        public string ContentType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the size of the file in bytes.
        /// </summary>
        public long Size { get; set; }

        /// <summary>
        /// Gets or sets the checksum of the content.
        /// </summary>
        public string ContentHash { get; set; } = string.Empty;
    }
}
