using Product.Webapi.Models;

namespace Product.Webapi.Services
{
    public interface IBlobStorageService
    {
        public Task<ProductImageModel> UploadAsync(IFormFile file, string blobName);

    }
}
