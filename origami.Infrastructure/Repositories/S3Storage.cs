using Amazon.Runtime;
using Amazon.Runtime.Endpoints;
using Amazon.Runtime.Internal.Util;
using Amazon.S3;
using Amazon.S3.Transfer;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace origami.Infrastructure.Repositories
{
    public class S3Storage : IS3Storage
    {
        private static IAmazonS3 s3Client;
        private readonly IConfiguration _config;
        public S3Storage(IConfiguration config)
        {
            _config = config;
            var accessKey = _config["S3:AccessKeyId"];
            var secretKey = _config["S3:SecretAccessKey"];
            var credentials = new BasicAWSCredentials(accessKey, secretKey);
            s3Client = new AmazonS3Client(credentials, new AmazonS3Config
            {
                ServiceURL = _config["S3:Endpoint"],
                AuthenticationRegion = "auto"
            });
        }
        private async Task<bool> S3ObjectExistsAsync(string key)
        {
            try
            {
                await s3Client.GetObjectMetadataAsync("origami", key);
                return true;
            }
            catch (AmazonS3Exception ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                return false;
            }
        }
        public async Task<string> AddFileToBucketAsync(MemoryStream fileStream)
        {
            fileStream.Position = 0;
            byte[] hashBytes = MD5.HashData(fileStream);
            string md5Hash = Convert.ToHexString(hashBytes).ToLower();
            string url = $"https://storage.origami.fyi/{md5Hash}";
            if (await S3ObjectExistsAsync(md5Hash)) return url;
            fileStream.Position = 0;
            var uploadRequest = new TransferUtilityUploadRequest
            {
                InputStream = fileStream,
                Key = md5Hash,
                BucketName = "origami",
                DisablePayloadSigning = true,
                DisableDefaultChecksumValidation = true
            };
            var fileTransferUtility = new TransferUtility(s3Client);
            await fileTransferUtility.UploadAsync(uploadRequest);
            return url;
        }
    }
}
