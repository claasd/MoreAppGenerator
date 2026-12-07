using Caffoa;

namespace MoreAppBuilder;

/// <summary>
/// Access to files of submissions (photos, documents, ...).
/// </summary>
public interface IMoreAppFileService
{
    /// <summary>
    /// Downloads a submission file.
    /// </summary>
    /// <param name="fileId">The file id or the full reference (e.g. gridfs://registrationFiles/{id}).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<Stream> DownloadSubmissionFile(string fileId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads a submission file including the response headers (e.g. content type).
    /// </summary>
    /// <param name="fileId">The file id or the full reference (e.g. gridfs://registrationFiles/{id}).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<CaffoaStreamResult> DownloadSubmissionFileWithHeaders(string fileId,
        CancellationToken cancellationToken = default);
}
