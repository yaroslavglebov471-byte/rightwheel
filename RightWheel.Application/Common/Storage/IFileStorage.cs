namespace RightWheel.Application.Common.Storage
{
    public interface IFileStorage
    {
        Task UploadAsync(string key, Stream content, string contentType, CancellationToken ct);
        Task DeleteAsync(string key, CancellationToken ct);
        string GetUrl(string key);
    }
}
