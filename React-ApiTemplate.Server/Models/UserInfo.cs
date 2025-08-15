using System.ComponentModel.DataAnnotations;

namespace React_ApiTemplate.Server.Models
{
   public class UserInfo
   {
      [Key]
      public int UserId { get; set; }
      [Required]
      public string? Name { get; set; }
      [Required]
      public string? Email { get; set; }
      public DateTime CreatedDate { get; set; }
      public DateTime UpdatedDate { get; set; }

      public int UserAddressId { get; set; } //Foreign key - many side of the relationship

      public LoginDetails? LoginDetails { get; set; }

   }
}
