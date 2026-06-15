using Microsoft.AspNetCore.Mvc;

namespace ProCureLite.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SaveSession([FromBody] SessionRequest request)
        {
            HttpContext.Session.SetString("Token", request.Token);
            HttpContext.Session.SetString("Role", request.Role);
            HttpContext.Session.SetString("Email", request.Email);
         
            return Ok();

        }
    }

    public class SessionRequest
    {
        public string Token { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        
    }
}