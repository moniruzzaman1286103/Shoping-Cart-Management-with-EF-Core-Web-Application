using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingCart.Data;
using ShoppingCart.Models;

namespace ShoppingCart.Controllers
{
   public class CartController : Controller
   {
      private readonly AppDbContext _context;
      public CartController(AppDbContext context)
      {
         _context = context;
      }

      public async Task<IActionResult> Index()
      {
         var userId = HttpContext.Session.GetInt32("UserId");
         if (userId == null) return RedirectToAction("Login", "Auth");

         var cartItems = await _context.CartItems
             .Include(c => c.Product)
             .Where(c => c.UserId == userId)
             .ToListAsync();

         return View(cartItems);
      }

      [HttpPost]
      public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
      {
         var userId = HttpContext.Session.GetInt32("UserId");
         if (userId == null) return RedirectToAction("Login", "Auth");

         var existing = await _context.CartItems
             .FirstOrDefaultAsync(c => c.ProductId == productId && c.UserId == userId);

         if (existing != null)
         {
            existing.Quantity += quantity;
         }
         else
         {
            _context.CartItems.Add(new CartItem
            {
               ProductId = productId,
               Quantity = quantity,
               UserId = userId.Value
            });
         }

         await _context.SaveChangesAsync();
         return RedirectToAction("Index");
      }

      [HttpPost]
      public async Task<IActionResult> Remove(int id)
      {
         var item = await _context.CartItems.FindAsync(id);
         if (item != null)
         {
            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
         }
         return RedirectToAction("Index");
      }

      [HttpPost]
      public async Task<IActionResult> Update(int id, int quantity)
      {
         var item = await _context.CartItems.FindAsync(id);
         if (item != null)
         {
            item.Quantity = quantity;
            _context.Update(item);
            await _context.SaveChangesAsync();
         }
         return RedirectToAction("Index");
      }
   }
}
