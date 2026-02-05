namespace Product.Webapi.Data
{
    public class Products
    {
        public int ProductId { get; set; }
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string? ImageUrl { get; set; }
        public string? BlobName { get; set; }
    }
}
