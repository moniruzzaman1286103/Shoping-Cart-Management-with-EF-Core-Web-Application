using System.ComponentModel.DataAnnotations;

namespace ShoppingCart.Models
{
   public class User
   {
      public int Id { get; set; }

      [Required(ErrorMessage = "Username is required")]
      [StringLength(50)]
      public string Username { get; set; } = string.Empty;

      [Required(ErrorMessage = "Password is required")]
      [DataType(DataType.Password)]
      [StringLength(100, MinimumLength = 6)]
      public string Password { get; set; } = string.Empty;

      [Required]
      [StringLength(20)]
      public string Role { get; set; } = "Customer";

      public bool IsActive { get; set; } = true;
   }
}
