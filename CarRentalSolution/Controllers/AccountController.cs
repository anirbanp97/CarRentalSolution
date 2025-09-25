using Application.Interfaces;
using CarRentalSolution.Models;
using Infrastructure.Security;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalSolution.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        private readonly CookieAuthHelper _cookieAuth;

        public AccountController(IAuthService authService, CookieAuthHelper cookieAuth)
        {
            _authService = authService;
            _cookieAuth = cookieAuth;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = _authService.Login(model.Username, model.Password);
            if (user == null)
            {
                ModelState.AddModelError("", "Invalid login attempt.");
                return View(model);
            }

            await _cookieAuth.SignInAsync(HttpContext, user.Value.userId, user.Value.username, user.Value.role);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var success = _authService.Register(model.Username, model.Password, model.Role ?? "User");
            if (!success)
            {
                ModelState.AddModelError("", "User already exists!");
                return View(model);
            }

            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await _cookieAuth.SignOutAsync(HttpContext);
            return RedirectToAction("Login");
        }
    }
}
