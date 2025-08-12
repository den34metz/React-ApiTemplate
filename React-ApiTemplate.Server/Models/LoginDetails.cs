namespace React_ApiTemplate.Server.Models
{
   public class LoginDetails
   {
      public int LoginId { get; set; }
      public string? LoginName { get; set; }
      public string? Password { get; set; }
      public string? ConfirmPassword { get; set; }
      public DateTime LastLoginDate { get; set; }
   }
}
