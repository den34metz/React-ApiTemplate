using System.ComponentModel.DataAnnotations;

namespace React_ApiTemplate.Server.Models
{
   public class UserAddress
   {
      [Key] 
      public int UserAddressId { get; set; }
      public string? AddressLine1 { get; set; }
      public string? AddressLine2 { get; set; }
      public int StateId { get; set; }
      public int CityId { get; set; }
      public int ZipCode { get; set; }
      public UserInfo? User {  get; set; } //"one" side of relationship

   }
}
