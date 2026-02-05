using Product.Webapi.Data;

namespace Product.Webapi.Repositoris
{
    public interface IProductRepository
    {
        public Task<List<Products>> GetAllProducts();
        public Task<Products?> GetProductById(int id);
        public Task<int> CreateProduct(Products product);
        public Task<int> UpdateProduct(int id, Products product);
        public Task<int> DeleteProduct(int id);
    }
}
