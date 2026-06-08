using Microsoft.AspNetCore.Mvc;
using SabeinGLMS.Web.Services;
using SabeinGLMS.Web.ViewModels;

namespace SabeinGLMS.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly IGlmsApiService _api;

        public AuthController(IGlmsApiService api)
        {
            _api = api;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);

            var token = await _api.LoginAsync(model.Username, model.Password);
            if (token == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password.");
                return View(model);
            }

            HttpContext.Session.SetString("JwtToken", token);
            HttpContext.Session.SetString("Username", model.Username);

            return Redirect(returnUrl ?? "/");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
