using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProCureLite.Services.Interfaces;

namespace ProCureLite.Controllers
{
    // API Controller
    [ApiController]
    [Route("api/dashboard")]
    [Authorize]
    public class DashboardApiController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;
        private readonly ILogger<DashboardApiController> _logger;

        public DashboardApiController(IDashboardService dashboardService,
                                      ILogger<DashboardApiController> logger)
        {
            _dashboardService = dashboardService;
            _logger = logger;
        }

        [HttpGet("summary")]
        [Authorize(Roles = "Finance,Admin")]
        public async Task<IActionResult> GetSummary()
        {
            _logger.LogInformation("Dashboard summary requested.");
            var result = await _dashboardService.GetDashboardSummaryAsync();
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }
    }

    // MVC Controller
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Token") == null)
                return RedirectToAction("Login", "Auth");
            return View();
        }
    }
}