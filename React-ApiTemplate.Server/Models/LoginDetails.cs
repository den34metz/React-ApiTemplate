using System.ComponentModel.DataAnnotations;

namespace React_ApiTemplate.Server.Models
{
   public class LoginDetails
   {
      [Key]
      public int LoginId { get; set; }
      public string? LoginName { get; set; }
      public string? Password { get; set; }
      public string? ConfirmPassword { get; set; }
      public DateTime LastLoginDate { get; set; }
      public int UserId { get; set; } 
   }
}
