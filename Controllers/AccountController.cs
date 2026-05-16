using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using asp_project.Data;
using asp_project.Models;

namespace asp_project.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= LOGIN =================

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(
            string email,
            string password)
        {
            var user = _context.Users
                .FirstOrDefault(u =>
                    u.Email == email &&
                    u.Password == password);

            if(user == null)
            {
                ViewBag.Error = "Invalid email or password";

                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.FullName)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            return RedirectToAction("Index", "Home");
        }

        // ================= REGISTER =================

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(
            string fullName,
            string email,
            string password)
        {
            var existingUser = _context.Users
                .FirstOrDefault(u => u.Email == email);

            if(existingUser != null)
            {
                ViewBag.Error = "Email already exists";

                return View();
            }

            User user = new User
            {
                FullName = fullName,
                Email = email,
                Password = password
            };

            _context.Users.Add(user);

            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        // ================= LOGOUT =================

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction("Index", "Home");
        }


        // public async Task<IActionResult> Login(string email, string password)
        // {
            // Fake Login مؤقتًا

        //     var claims = new List<Claim>
        //     {
        //         new Claim(ClaimTypes.Name, "Seif")
        //     };

        //     var identity = new ClaimsIdentity(
        //         claims,
        //         CookieAuthenticationDefaults.AuthenticationScheme
        //     );

        //     var principal = new ClaimsPrincipal(identity);

        //     await HttpContext.SignInAsync(
        //         CookieAuthenticationDefaults.AuthenticationScheme,
        //         principal
        //     );

        //     return RedirectToAction("Index", "Home");
        // }

        
           
    }
}