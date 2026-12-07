using System.Net.Http.Headers;
using System.Text;
using Caffoa;
using MoreAppBuilder;

namespace CdIts.MoreAppBuilder.Tests;

public class MoreAppFileServiceTests
{
    /// <summary>
    /// Hand written fake: returns fixed content without any HTTP call and records the requests.
    /// </summary>
    private sealed class FakeFileService(byte[] content, string contentType) : IMoreAppFileService
    {
        public List<(string FileId, CancellationToken Token)> Requests { get; } = new();

        public async Task<Stream> DownloadSubmissionFile(string fileId, CancellationToken cancellationToken = default)
        {
            var result = await DownloadSubmissionFileWithHeaders(fileId, cancellationToken);
            return result.Stream;
        }

        public Task<CaffoaStreamResult> DownloadSubmissionFileWithHeaders(string fileId,
            CancellationToken cancellationToken = default)
        {
            Requests.Add((fileId, cancellationToken));
            var httpContent = new ByteArrayContent(content);
            httpContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
            using var response = new HttpResponseMessage();
            return Task.FromResult(new CaffoaStreamResult(new MemoryStream(content), httpContent.Headers,
                response.Headers));
        }
    }

    /// <summary>
    /// Example consumer code that only depends on the interface.
    /// </summary>
    private sealed class PhotoReader(IMoreAppFileService fileService)
    {
        public async Task<string> ReadText(string reference, CancellationToken cancellationToken)
        {
            await using var stream = await fileService.DownloadSubmissionFile(reference, cancellationToken);
            using var reader = new StreamReader(stream);
            return await reader.ReadToEndAsync(cancellationToken);
        }

        public async Task<string?> ReadContentType(string reference, CancellationToken cancellationToken)
        {
            var result = await fileService.DownloadSubmissionFileWithHeaders(reference, cancellationToken);
            return result.ContentHeaders.ContentType?.MediaType;
        }
    }

    [Fact]
    public void MoreAppService_ImplementsIMoreAppFileService()
    {
        Assert.True(typeof(IMoreAppFileService).IsAssignableFrom(typeof(MoreAppService)));
    }

    [Fact]
    public async Task DownloadSubmissionFile_WithFake_ReturnsContentWithoutHttp()
    {
        var fake = new FakeFileService(Encoding.UTF8.GetBytes("photo-content"), "image/jpeg");
        using var cts = new CancellationTokenSource();

        var text = await new PhotoReader(fake).ReadText("gridfs://registrationFiles/id1", cts.Token);

        Assert.Equal("photo-content", text);
        var request = Assert.Single(fake.Requests);
        Assert.Equal("gridfs://registrationFiles/id1", request.FileId);
        Assert.Equal(cts.Token, request.Token);
    }

    [Fact]
    public async Task DownloadSubmissionFileWithHeaders_WithFake_ReturnsHeaders()
    {
        var fake = new FakeFileService([1, 2, 3], "image/png");

        var contentType = await new PhotoReader(fake).ReadContentType("id1", CancellationToken.None);

        Assert.Equal("image/png", contentType);
    }
}
