using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FinSer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly IOptionsSnapshot<ApiSettings> _apiConfig;

          // Inject in constructor
    public TestController(IOptionsSnapshot<ApiSettings> apiConfig)
    {
        _apiConfig = apiConfig;
    }
        
        [HttpGet("getsettings")]
        public IActionResult Test()
        {
            var cfgMaxRetries = _apiConfig.Value.MaxRetries;                        
            return Ok(new { message = $"Test API is working, no of retries={cfgMaxRetries}" });
        }
    

        [HttpGet("getorders")]
        [Authorize]
        public IActionResult GetOrders()
        {
            var username = User.Identity?.Name;
            return Ok(new { message = $"Protected orders for {username}" });
        }
        
        [HttpGet("getproducts")]
        [AllowAnonymous] // Exception: this is public
        public IActionResult GetProducts()
{
    var products = new[]
    {
        new {
            Id = 1,
            Name = "Wireless Headphones",
            Description = "Bluetooth over-ear headphones with noise cancelling.",
            Price = 299.99m,
            InStock = true,
            Category = "Electronics"
        },
        new {
            Id = 2,
            Name = "Running Shoes",
            Description = "Lightweight shoes designed for long-distance running.",
            Price = 129.50m,
            InStock = false,
            Category = "Sportswear"
        }
    };

    return Ok(products);
}


        [HttpGet("create")]    
        [Authorize(Policy = "Products.Create")]
        public IActionResult CreateProducts()
        {
            return Ok(new { message = "Product created (authorize create policy in place)" });
        }
        
    }
}