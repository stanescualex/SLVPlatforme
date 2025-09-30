using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace MyApp.Controllers
{
    public class AccountController : Controller
    {



        private readonly IConfiguration _configuration;

                public AccountController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

            [HttpGet]
            public IActionResult Login()
            {
                return View();
            }


        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
             var storedUsername = _configuration["AdminCredentials:Username"];
            var storedPasswordHash = _configuration["AdminCredentials:PasswordHash"];

            if (username == storedUsername)
            {
                var passwordHasher = new PasswordHasher<string>();
                var result = passwordHasher.VerifyHashedPassword(null, storedPasswordHash, password);
                if(result == PasswordVerificationResult.Success){
                    var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, username)
                };

                var identity = new ClaimsIdentity(claims, "CookieAuth");
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync("CookieAuth", principal);

                return RedirectToAction("Index", "Product");
                }
                
            }

            ViewBag.Error = "Date incorecte.";
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return Content("Acces interzis.");
        }
    }
}