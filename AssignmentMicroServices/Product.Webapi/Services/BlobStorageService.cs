using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Options;
using Product.Webapi.Models;

namespace Product.Webapi.Services
{
    public class BlobStorageService : IBlobStorageService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string _containerName;

        public BlobStorageService(IOptions<AzureBlobOptionsModel> options)
        {
            var blobClientOptions = new BlobClientOptions(BlobClientOptions.ServiceVersion.V2023_11_03);

            _blobServiceClient = new BlobServiceClient(options.Value.ConnectionString, blobClientOptions);

            _containerName = options.Value.ContainerName;
        }

        public async Task<ProductImageModel> UploadAsync(IFormFile file, string blobName)
        {
            var container = _blobServiceClient.GetBlobContainerClient(_containerName);

            await container.CreateIfNotExistsAsync(PublicAccessType.Blob);

            var blob = container.GetBlobClient(blobName);

            await using var stream = file.OpenReadStream();
            await blob.UploadAsync(stream, overwrite: true);

            return new ProductImageModel
            {
                ImageUrl = blob.Uri.ToString(),
                BlobName = blobName
            };
        }
    }
}
