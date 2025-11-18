using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ShoppingCart.Models
{
   public class Product
   {
      public int Id { get; set; }

      [Required(ErrorMessage = "Product name is required")]
      [StringLength(100)]
      public string Name { get; set; } = string.Empty;

      [Required(ErrorMessage = "Description is required")]
      [StringLength(500)]
      public string Description { get; set; } = string.Empty;

      [Required(ErrorMessage = "Price is required")]
      [Column(TypeName = "money")]
      [Range(0.01, double.MaxValue, ErrorMessage = "Price must be positive")]
      public decimal Price { get; set; }

      [StringLength(255)]
      public string ImageUrl { get; set; } = string.Empty;

      public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

      [NotMapped]
      public IFormFile? ImageFile { get; set; }
   }
}
