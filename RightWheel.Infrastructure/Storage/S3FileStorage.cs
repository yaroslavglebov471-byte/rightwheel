using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Configuration;
using RightWheel.Application.Common.Storage;

namespace RightWheel.Infrastructure.Storage
{
    public class S3FileStorage : IFileStorage
    {
        private readonly IAmazonS3 _s3;
        private readonly IConfiguration _configuration;
        private readonly string _bucket; 

        public S3FileStorage(IAmazonS3 s3, IConfiguration configuration) 
        {
            _s3 = s3;
            _configuration = configuration;
            _bucket = configuration["S3:Bucket"] ?? throw new InvalidOperationException("Не задан S3:Bucket");
        }

        public async Task UploadAsync(string key, Stream content, string contentType, CancellationToken ct)
        {
            var request = new PutObjectRequest
            {
                BucketName = _bucket,
                Key = key,
                InputStream = content,
                ContentType = contentType
            };
            await _s3.PutObjectAsync(request, ct);
        }

        public async Task DeleteAsync(string key, CancellationToken ct)
        {
            var request = new DeleteObjectRequest
            {
                BucketName = _bucket,
                Key = key
            };
            await _s3.DeleteObjectAsync(request, ct);
        }

        public string GetUrl(string key)
        {
            var request = new GetPreSignedUrlRequest
            {
                BucketName = _bucket,
                Key = key,
                Expires = DateTime.UtcNow.AddHours(1)
            };
            return _s3.GetPreSignedURL(request);
        }
    }
}
