using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace React_ApiTemplate.Server.Models
{
   public class CityCode
   {
      [Key]
      public int CityId { get; set; }
      public int StateId { get; set; } //many side of relationship
      public string? City { get; set; }
      public string? County { get; set; }
      public decimal Latitude { get; set; }
      public decimal Longitude { get; set; }
   }
}
