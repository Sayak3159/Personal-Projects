using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProCureLite.Models.Request;
using ProCureLite.Services.Interfaces;

namespace ProCureLite.Controllers
{
    // API Controller
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminApiController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly ILogger<AdminApiController> _logger;

        public AdminApiController(IAdminService adminService,
                                  ILogger<AdminApiController> logger)
        {
            _adminService = adminService;
            _logger = logger;
        }

        [HttpGet("vendors")]
        public async Task<IActionResult> GetAllVendors([FromQuery] string? status)
        {
            _logger.LogInformation("Admin fetching vendors with status: {Status}", status);
            var result = await _adminService.GetAllVendorsAsync(status);
            return Ok(result);
        }

        [HttpPut("vendor/status")]
        public async Task<IActionResult> UpdateVendorStatus([FromBody] UpdateVendorStatusRequest request)
        {
            _logger.LogInformation("Admin updating vendor status: {VendorId}", request.VendorId);
            var result = await _adminService.UpdateVendorStatusAsync(request);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            _logger.LogInformation("Admin fetching all users.");
            var result = await _adminService.GetAllUsersAsync();
            return Ok(result);
        }

        [HttpPost("user/create")]
        public async Task<IActionResult> CreateFinanceUser([FromBody] CreateFinanceUserRequest request)
        {
            _logger.LogInformation("Admin creating finance user: {Email}", request.Email);
            var result = await _adminService.CreateFinanceUserAsync(request);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpPut("user/deactivate")]
        public async Task<IActionResult> DeactivateUser([FromBody] DeactivateUserRequest request)
        {
            _logger.LogInformation("Admin deactivating user: {UserId}", request.UserId);
            var result = await _adminService.DeactivateUserAsync(request);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("audit-logs")]
        public async Task<IActionResult> GetAuditLogs([FromQuery] GetAuditLogsRequest request)
        {
            _logger.LogInformation("Admin fetching audit logs.");
            var result = await _adminService.GetAuditLogsAsync(request);
            return Ok(result);
        }
    }

    // MVC Controller
    public class AdminController : Controller
    {
        public IActionResult Vendors()
        {
            if (HttpContext.Session.GetString("Token") == null)
                return RedirectToAction("Login", "Auth");
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            return View();
        }

        public IActionResult Users()
        {
            if (HttpContext.Session.GetString("Token") == null)
                return RedirectToAction("Login", "Auth");
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            return View();
        }

        public IActionResult AuditLogs()
        {
            if (HttpContext.Session.GetString("Token") == null)
                return RedirectToAction("Login", "Auth");
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            return View();
        }
    }
}