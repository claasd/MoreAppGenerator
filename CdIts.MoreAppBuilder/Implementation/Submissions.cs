using Caffoa;
using MoreAppBuilder.Implementation.Client;

namespace MoreAppBuilder.Implementation;

internal class Submissions
{
    internal static async Task<CaffoaStreamResult> DownloadSubmissionFile(RestClient client, string fileId,
        CancellationToken cancellationToken = default)
    {
        var submissionClient = new MoreAppSubmissionsClient(client.HttpClient);
        fileId = fileId.Split('/').Last();
        return await submissionClient.GetFileAsync(client.CustomerId, fileId, cancellationToken);
    }
}