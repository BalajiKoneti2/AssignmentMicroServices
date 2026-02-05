namespace Orders.Webapi.Models
{
    public class ProductAvailabilityResponseModel
    {
        public int ProductId { get; set; }
        public bool IsAvailable { get; set; }
        public int AvailableStock { get; set; }
    }
}
