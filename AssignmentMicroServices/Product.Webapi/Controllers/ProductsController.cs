using Microsoft.AspNetCore.Mvc;
using Product.Webapi.Models;
using Product.Webapi.Services;
using static System.Net.Mime.MediaTypeNames;

namespace Product.Webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService productService;
        private readonly ILogger<ProductsController> logger;
        private readonly IBlobStorageService blobStorageService;

        public ProductsController(IProductService productService, ILogger<ProductsController> logger, IBlobStorageService blobStorageService)
        {
            this.productService = productService;
            this.logger = logger;
            this.blobStorageService = blobStorageService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var products = await productService.GetAllProducts();
                return Ok(products);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while getting all products.");
                return StatusCode(500, ex.Message);
            }            
        }

        [HttpGet("{id}")]   
        public async Task<IActionResult> GetProductById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid product ID.");
                }
                var product = await productService.GetProductById(id);
                if (product == null)
                {
                    return NotFound();
                }
                return Ok(product);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while getting product by ID.");
                return StatusCode(500, ex.Message);
            }           
        }

        [HttpGet("{id}/availability")]
        public async Task<IActionResult> GetAvailability(int id)
        {
            try
            {
                logger.LogInformation("Checking availability for product ID: {ProductId}", id);
                if (id <= 0)
                {
                    logger.LogWarning("Invalid product ID: {ProductId}", id);
                    return BadRequest("Invalid product ID.");
                }
                var product = await productService.GetProductById(id);
                if (product == null)
                {
                    logger.LogWarning("Product with ID: {ProductId} not found.", id);   
                    return NotFound();
                }
                var availability = new ProductAvailabilityResponseModel
                {
                    ProductId = product.ProductId,
                    IsAvailable = product.StockQuantity > 0,
                    AvailableStock = product.StockQuantity
                };
                logger.LogInformation("Product ID: {ProductId}, IsAvailable: {IsAvailable}, AvailableStock: {AvailableStock}",
                    availability.ProductId, availability.IsAvailable, availability.AvailableStock);
                return Ok(availability);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while checking product availability.");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] Models.ProductModel product)
        {
            try
            {
                var result = await productService.CreateProduct(product);
                if (result > 0)
                {
                    return CreatedAtAction(nameof(GetProductById), new { id = product.ProductId }, product);
                }
                return BadRequest();
            }
            catch(Exception ex)
            {
                logger.LogError(ex, "An error occurred while creating a product.");
                return StatusCode(500, ex.Message);
            }
            
        }
        [HttpPut("{id}")]   
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] Models.ProductModel product)
        {
            try
            {
                var result = await productService.UpdateProduct(id, product);
                if (result > 0)
                {
                    return NoContent();
                }
                return BadRequest();
            }
            catch(Exception ex)
            {
                logger.LogError(ex, "An error occurred while updating a product.");
                return StatusCode(500, ex.Message);
            }
           
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var result = await productService.DeleteProduct(id);
                if (result > 0)
                {
                    return NoContent();
                }
                return NotFound();
            }
            catch(Exception ex)
            {
                logger.LogError(ex, "An error occurred while deleting a product.");
                return StatusCode(500, ex.Message);
            }            
        }

        [HttpPost("{id}/image")]
        public async Task<IActionResult> UploadImage(int id, IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("Image file is required");

                var result = await blobStorageService.UploadAsync(file, $"products/{id}/{Guid.NewGuid()}{Path.GetExtension(file.FileName)}");

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while uploading product image.");
                return StatusCode(500, ex.Message);
            }
        }
    }
}
