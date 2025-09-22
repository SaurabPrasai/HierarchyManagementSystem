using MultiLevelErp.Models;
using Microsoft.AspNetCore.Mvc;
using MultiLevelErp.ViewModel;
using MultiLevelErp.DLL.src.Data;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using MultiLevelErp.DLL.src.Configuration;

namespace MultiLevelErp.Controllers
{
    public class AuthController:Controller
    {

        private readonly AppDbContext _context;
        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
          
            return View();
        }

        [HttpPost]
        public async  Task<IActionResult> Login(LoginViewModel user)
        {

            if (!ModelState.IsValid)
            {
                return View(user);
            }
          

            var User = _context.Users
             .Include(x => x.Role)
               .FirstOrDefault(x => x.Email == user.Email && x.Password == user.Password);

            if (User != null)
            {
                var Claims = new List<Claim>
                {

                    new Claim(ClaimTypes.Name, User.Name),
                    new Claim(ClaimTypes.Role,User.Role.Name),
                };
          

                var Identity=new ClaimsIdentity(Claims,CookieAuthenticationDefaults.AuthenticationScheme);
                var Principal=new ClaimsPrincipal(Identity);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, Principal);
                return RedirectToAction("Index", "Admin");
            }
            // Login failed
            ModelState.AddModelError("Email", "Invalid email or password.");
            return View(user);


        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Auth");

        }


    }
}
