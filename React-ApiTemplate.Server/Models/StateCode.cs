using System.ComponentModel.DataAnnotations;

namespace React_ApiTemplate.Server.Models
{
   public class StateCode
   {
      [Key]
      public int StateId { get; set; }
      public string StateAbrev { get; set; }
      public string? StateName { get; set; }

      public CityCode? CityCode { get; set; } //One side of relationship
   }
}
