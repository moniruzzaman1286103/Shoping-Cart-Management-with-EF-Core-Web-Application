using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingCart.Data;
using ShoppingCart.Models;

namespace ShoppingCart.Controllers
{
   public class OrdersController : Controller
   {
      private readonly AppDbContext _context;
      public OrdersController(AppDbContext context)
      {
         _context = context;
      }

      public async Task<IActionResult> Checkout()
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
      public async Task<IActionResult> PlaceOrder()
      {
         var userId = HttpContext.Session.GetInt32("UserId");
         if (userId == null) return RedirectToAction("Login", "Auth");

         var cartItems = await _context.CartItems
             .Include(c => c.Product)
             .Where(c => c.UserId == userId)
             .ToListAsync();

         if (!cartItems.Any()) return RedirectToAction("Index", "Cart");

         var order = new Order
         {
            UserId = userId.Value,
            OrderDate = DateTime.UtcNow,
            Items = cartItems.Select(c => new OrderItem
            {
               ProductId = c.ProductId,
               Quantity = c.Quantity,
               Price = c.Product!.Price
            }).ToList()
         };

         _context.Orders.Add(order);
         _context.CartItems.RemoveRange(cartItems);

         await _context.SaveChangesAsync();
         return RedirectToAction("Index", "Products");
      }
   }
}
