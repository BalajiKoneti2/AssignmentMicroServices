using Microsoft.AspNetCore.Mvc;
using Product.Webapi.Data;
using Product.Webapi.Models;
using Product.Webapi.Repositoris;

namespace Product.Webapi.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository productRepository;
        private readonly IBlobStorageService blobStorageService;    
        public ProductService(IProductRepository productRepository, IBlobStorageService blobStorageService)
        {
            this.productRepository = productRepository;
            this.blobStorageService = blobStorageService;
        }
        public Task<int> CreateProduct(ProductModel product)
        {
            Products products = new()
            {
                Name = product.Name,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                ImageUrl = product.ImageUrl
            };

            return productRepository.CreateProduct(products);
        }

        public Task<int> DeleteProduct(int id)
        {
            return productRepository.DeleteProduct(id);
        }

        public async Task<List<ProductModel>> GetAllProducts()
        {
            var products = await productRepository.GetAllProducts();

            var productModels = products.Select(p => new ProductModel
            {
                ProductId = p.ProductId,
                Name = p.Name,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                ImageUrl = p.ImageUrl
            }).ToList();    
            return productModels;
        }

        public async Task<ProductModel?> GetProductById(int id)
        {
            var product = await productRepository.GetProductById(id);
            var productModel = product == null ? null : new ProductModel
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                ImageUrl = product.ImageUrl
            };
            return productModel;
        }

        public Task<int> UpdateProduct(int id, ProductModel product)
        {
            Products products = new Products()
            {
                ProductId = id,
                Name = product.Name,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                ImageUrl = product.ImageUrl
            };

            return productRepository.UpdateProduct(id, products);
        }

        public async Task<ProductImageModel> UploadImage(int id, IFormFile file)
        {
            var product = await productRepository.GetProductById(id);
            if (product == null)
            {
                return null;
            }
            var blobName = $"products/{id}/{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var result = await blobStorageService.UploadAsync(file, blobName);

            product.ImageUrl = result.ImageUrl;
            product.BlobName = result.BlobName;
            await productRepository.UpdateProduct(id, product);

            return result;
        }
    }
}
