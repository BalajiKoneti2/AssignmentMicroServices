using Microsoft.AspNetCore.Mvc;
using Product.Webapi.Models;

namespace Product.Webapi.Services
{
    public interface IProductService
    {
        public Task<List<ProductModel>> GetAllProducts();
        public Task<ProductModel?> GetProductById(int id);
        public Task<int> CreateProduct(ProductModel product);
        public Task<int> UpdateProduct(int id, ProductModel product);
        public Task<int> DeleteProduct(int id);
        public Task<ProductImageModel> UploadImage(int id, IFormFile file);
    }
}
