using Microsoft.EntityFrameworkCore;

namespace Product.Webapi.Data
{
    public class ProductDBContextClass : DbContext
    {
        public ProductDBContextClass(DbContextOptions<ProductDBContextClass> options) : base(options)
        {
        }
        public DbSet<Products> Products { get; set; }        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<Products>(entity =>
            {
                entity.HasKey(e => e.ProductId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                entity.Property(e => e.StockQuantity).IsRequired();
                entity.Property(e => e.ImageUrl).HasMaxLength(200);              
            });      

        }
    }
}
