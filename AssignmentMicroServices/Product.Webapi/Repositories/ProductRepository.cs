using Microsoft.EntityFrameworkCore;
using Product.Webapi.Data;

namespace Product.Webapi.Repositoris
{
    public class ProductRepository : IProductRepository
    {
        private readonly ProductDBContextClass _context;
        public ProductRepository(ProductDBContextClass context)
        {
            _context = context;
        }
        public async Task<int> CreateProduct(Products product)
        {
            await _context.Products.AddAsync(product);
            return await _context.SaveChangesAsync();
        }

        public async Task<List<Products>> GetAllProducts()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Products?> GetProductById(int id)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.ProductId == id);
        }
        public async Task<int> UpdateProduct(int id, Products product)
        {
            var existingProduct = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == id);
            if (existingProduct == null)
            {
                return 0;
            }
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.StockQuantity = product.StockQuantity;

            _context.Products.Update(existingProduct);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteProduct(int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == id);
            if (product != null)
            {
                _context.Products.Remove(product);
                return await _context.SaveChangesAsync();
            }
            return 0;
        }
    }
}
