using Orders.Webapi.Models;

namespace Orders.Webapi.Services
{
    public interface IProductServiceClient
    {
        Task<ProductAvailabilityResponseModel> CheckAvailabilityAsync(int productId);
    }
}
