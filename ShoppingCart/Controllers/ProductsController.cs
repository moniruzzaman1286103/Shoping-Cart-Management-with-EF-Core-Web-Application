using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingCart.Data;
using ShoppingCart.Models;

namespace ShoppingCart.Controllers
{
   public class ProductsController : Controller
   {
      private readonly AppDbContext _context;
      private readonly IWebHostEnvironment _env;

      public ProductsController(AppDbContext context, IWebHostEnvironment env)
      {
         _context = context;
         _env = env;
      }

      public async Task<IActionResult> Index()
      {
         return View(await _context.Products.ToListAsync());
      }

      public async Task<IActionResult> Details(int id)
      {
         var product = await _context.Products.FindAsync(id);
         if (product == null) return NotFound();
         return View(product);
      }

      public IActionResult Create()
      {
         if (HttpContext.Session.GetString("UserRole") != "Admin") return Unauthorized();
         return View();
      }

      [HttpPost]
      public async Task<IActionResult> Create(Product product)
      {
         if (!ModelState.IsValid) return View(product);

         if (product.ImageFile != null)
         {
            string wwwRootPath = _env.WebRootPath;
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(product.ImageFile.FileName);
            string path = Path.Combine(wwwRootPath + "/images/", fileName);
            using (var fileStream = new FileStream(path, FileMode.Create))
            {
               await product.ImageFile.CopyToAsync(fileStream);
            }
            product.ImageUrl = fileName;
         }


         _context.Products.Add(product);
         await _context.SaveChangesAsync();
         return RedirectToAction("Index");
      }

      public async Task<IActionResult> Edit(int id)
      {
         if (HttpContext.Session.GetString("UserRole") != "Admin") return Unauthorized();

         var product = await _context.Products.FindAsync(id);
         if (product == null) return NotFound();
         return View(product);
      }

      [HttpPost]
      public async Task<IActionResult> Edit(Product product)
      {
         if (!ModelState.IsValid) return View(product);

         var dbProduct = await _context.Products.FindAsync(product.Id);
         if (dbProduct == null) return NotFound();

         dbProduct.Name = product.Name;
         dbProduct.Description = product.Description;
         dbProduct.Price = product.Price;

         if (product.ImageFile != null)
         {
            string wwwRootPath = _env.WebRootPath;
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(product.ImageFile.FileName);
            string path = Path.Combine(wwwRootPath + "/images/", fileName);
            using (var fileStream = new FileStream(path, FileMode.Create))
            {
               await product.ImageFile.CopyToAsync(fileStream);
            }
            dbProduct.ImageUrl = fileName;
         }

         _context.Update(dbProduct);
         await _context.SaveChangesAsync();
         return RedirectToAction("Index");
      }

      public async Task<IActionResult> Delete(int id)
      {
         if (HttpContext.Session.GetString("UserRole") != "Admin") return Unauthorized();

         var product = await _context.Products.FindAsync(id);
         if (product == null) return NotFound();
         return View(product);
      }

      [HttpPost, ActionName("Delete")]
      public async Task<IActionResult> DeleteConfirmed(int id)
      {
         var product = await _context.Products.FindAsync(id);
         if (product != null)
         {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
         }
         return RedirectToAction("Index");
      }
   }
}
