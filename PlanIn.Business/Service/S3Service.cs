using Amazon.S3.Model;
using Amazon.S3;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using PlanIn.Business.Interface;

namespace PlanIn.Business.Service
{
    public class S3Service : IS3Service
    {
        private readonly IConfiguration _config;
        private readonly IAmazonS3 _s3Client;

        public S3Service(IConfiguration config)
        {
            _config = config;

            var accessKey = _config["AWS:AccessKey"];
            var secretKey = _config["AWS:SecretKey"];
            var region = Amazon.RegionEndpoint.GetBySystemName(_config["AWS:Region"]);

            _s3Client = new AmazonS3Client(accessKey, secretKey, region);
        }

        public async Task<string> UploadFileAsync(IFormFile file, string folder = "Events")
        {
            var bucketName = _config["AWS:BucketName"];
            var key = $"{folder}/{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            using var stream = file.OpenReadStream();
            var request = new PutObjectRequest
            {
                BucketName = bucketName,
                Key = key,
                InputStream = stream,
                ContentType = file.ContentType
            };

            await _s3Client.PutObjectAsync(request);
            return $"https://{bucketName}.s3.{_config["AWS:Region"]}.amazonaws.com/{key}";
        }
    }
}
