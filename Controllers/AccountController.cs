using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UserAuthProject.Models;
using UserAuthProject.ViewModels;

namespace UserAuthProject.Controllers {
    public class AccountController : Controller {
        private readonly AppDbContext _context;
        public AccountController(AppDbContext context) { _context = context; }

        [HttpGet] public IActionResult Register() => View();

        [HttpPost] public IActionResult Register(RegisterViewModel model) {
            if (ModelState.IsValid) {
                if (_context.Users.Any(u => u.Username == model.Username)) {
                    ModelState.AddModelError("", "Bu kullanıcı adı alınmış.");
                    return View(model);
                }
                string hashed = BCrypt.Net.BCrypt.HashPassword(model.Password);
                _context.Users.Add(new User { Username = model.Username, Email = model.Email, PasswordHash = hashed });
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Kayıt başarılı! Giriş yapabilirsiniz.";
                return RedirectToAction("Login");
            }
            return View(model);
        }

        [HttpGet] public IActionResult Login() => View();

        [HttpPost] public async Task<IActionResult> Login(LoginViewModel model) {
            if (ModelState.IsValid) {
                var user = _context.Users.FirstOrDefault(u => u.Username == model.Username);
                if (user != null && BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash)) {
                    var claims = new List<Claim> { new Claim(ClaimTypes.Name, user.Username), new Claim(ClaimTypes.Email, user.Email) };
                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
                    return RedirectToAction("Index", "Home");
                }
                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
            }
            return View(model);
        }

        public async Task<IActionResult> Logout() {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}
