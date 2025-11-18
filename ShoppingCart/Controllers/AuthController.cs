using Microsoft.AspNetCore.Mvc;
using ShoppingCart.Data;
using ShoppingCart.Models;
using ShoppingCart.Models.ViewModels;

namespace ShoppingCart.Controllers
{
   public class AuthController : Controller
   {
      private readonly AppDbContext _context;
      public AuthController(AppDbContext context)
      {
         _context = context;
      }

      [HttpGet]
      public IActionResult Login() => View();

      [HttpPost]
      public IActionResult Login(LoginViewModel model)
      {
         if (!ModelState.IsValid) return View(model);

         var user = _context.Users.FirstOrDefault(u => u.Username == model.Username && u.Password == model.Password && u.IsActive);
         if (user == null)
         {
            ModelState.AddModelError("", "Invalid username or password.");
            return View(model);
         }

         HttpContext.Session.SetInt32("UserId", user.Id);
         HttpContext.Session.SetString("Username", user.Username);
         HttpContext.Session.SetString("UserRole", user.Role);

         return RedirectToAction("Index", "Products");
      }

      [HttpGet]
      public IActionResult Register() => View();

      [HttpPost]
      public IActionResult Register(RegisterViewModel model)
      {
         if (!ModelState.IsValid) return View(model);

         if (_context.Users.Any(u => u.Username == model.Username))
         {
            ModelState.AddModelError("", "Username already exists.");
            return View(model);
         }

         var user = new User
         {
            Id = _context.Users.Max(u => (int?)u.Id) + 1 ?? 1,
            Username = model.Username,
            Password = model.Password,
            Role = "Customer",
            IsActive = true
         };

         _context.Users.Add(user);
         _context.SaveChanges();

         return RedirectToAction("Login");
      }

      public IActionResult Logout()
      {
         HttpContext.Session.Clear();
         return RedirectToAction("Login");
      }
   }
}
