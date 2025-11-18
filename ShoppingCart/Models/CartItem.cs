using System.ComponentModel.DataAnnotations;

namespace ShoppingCart.Models
{
   public class CartItem
   {
      public int Id { get; set; }

      [Required]
      public int ProductId { get; set; }
      public Product? Product { get; set; }

      [Required]
      [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
      public int Quantity { get; set; }

      [Required]
      public int UserId { get; set; }
      public User? User { get; set; }
   }
}
