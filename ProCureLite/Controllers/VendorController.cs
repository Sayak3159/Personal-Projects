using Microsoft.AspNetCore.Mvc;
using ProCureLite.Models.Request;
using ProCureLite.Services.Interfaces;

namespace ProCureLite.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VendorController : ControllerBase
    {
        private readonly IVendorService _vendorService;
        private readonly ILogger<VendorController> _logger;

        public VendorController(IVendorService vendorService,
                                ILogger<VendorController> logger)
        {
            _vendorService = vendorService;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] VendorRegisterRequest request)
        {
            _logger.LogInformation("Vendor registration attempt: {Email}", request.Email);
            var result = await _vendorService.RegisterVendorAsync(request);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            _logger.LogInformation("Login attempt: {Email}", request.Email);
            var result = await _vendorService.LoginAsync(request);
            if (!result.Success)
                return Unauthorized(result);
            return Ok(result);
        }
    }
}