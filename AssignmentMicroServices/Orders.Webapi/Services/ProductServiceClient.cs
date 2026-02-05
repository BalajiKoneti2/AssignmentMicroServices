using Orders.Webapi.Models;

namespace Orders.Webapi.Services
{
    public class ProductServiceClient : IProductServiceClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ProductServiceClient> _logger;

        public ProductServiceClient(HttpClient httpClient, ILogger<ProductServiceClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ProductAvailabilityResponseModel> CheckAvailabilityAsync(int productId)
        {
            var baseUrl= _httpClient.BaseAddress?.ToString() ?? "unknown";
            _logger.LogInformation("ProductServiceClient: Checking availability for Product ID {ProductId} at {Url}", productId, baseUrl);

            var prodUrl=baseUrl + $"api/products/{productId}/availability";
            _logger.LogInformation("ProductServiceClient: Full URL for Product ID {ProductId} is {ProductUrl}", productId, prodUrl);

            var response =
                await _httpClient.GetAsync(prodUrl);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogInformation("ProductServiceClient: Product with ID {ProductId} is not available.", productId);
                return new ProductAvailabilityResponseModel
                {
                    ProductId = productId,
                    IsAvailable = false,
                    AvailableStock = 0
                };

            }

            var result = await response.Content.ReadFromJsonAsync<ProductAvailabilityResponseModel>();
            if (result is null)
            {
                _logger.LogInformation("ProductServiceClient: Product with ID {ProductId} is not available (null response).", productId);
                return new ProductAvailabilityResponseModel
                {
                    ProductId = productId,
                    IsAvailable = false,
                    AvailableStock = 0
                };
            }              

            return result;
        }
    }
}
