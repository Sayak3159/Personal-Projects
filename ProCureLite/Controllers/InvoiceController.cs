using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProCureLite.Models.Request;
using ProCureLite.Services.Interfaces;

namespace ProCureLite.Controllers
{
    // API Controller
    [ApiController]
    [Route("api/invoice")]
    [Authorize]
    public class InvoiceApiController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;
        private readonly ILogger<InvoiceApiController> _logger;

        public InvoiceApiController(IInvoiceService invoiceService,
                                    ILogger<InvoiceApiController> logger)
        {
            _invoiceService = invoiceService;
            _logger = logger;
        }

        [HttpPost("submit")]
        [Authorize(Roles = "Vendor")]
        public async Task<IActionResult> Submit([FromBody] SubmitInvoiceRequest request)
        {
            _logger.LogInformation("Invoice submission by VendorId: {VendorId}",
                                    request.VendorId);
            var result = await _invoiceService.SubmitInvoiceAsync(request);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("vendor/{vendorId}")]
        [Authorize(Roles = "Vendor,Finance,Admin")]
        public async Task<IActionResult> GetVendorInvoices(int vendorId)
        {
            _logger.LogInformation("Fetching invoices for VendorId: {VendorId}", vendorId);
            var result = await _invoiceService.GetVendorInvoicesAsync(vendorId);
            return Ok(result);
        }

        [HttpPut("review")]
        [Authorize(Roles = "Finance,Admin")]
        public async Task<IActionResult> Review([FromBody] ReviewInvoiceRequest request)
        {
            _logger.LogInformation("Invoice review by: {ReviewedBy}", request.ReviewedBy);
            var result = await _invoiceService.ReviewInvoiceAsync(request);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }
    }

    // MVC Controller
    public class InvoiceController : Controller
    {
        public IActionResult Submit()
        {
            if (HttpContext.Session.GetString("Token") == null)
                return RedirectToAction("Login", "Auth");
            return View();
        }

        public IActionResult Review()
        {
            if (HttpContext.Session.GetString("Token") == null)
                return RedirectToAction("Login", "Auth");
            return View();
        }

        public IActionResult History()
        {
            if (HttpContext.Session.GetString("Token") == null)
                return RedirectToAction("Login", "Auth");
            return View();
        }
    }
}