namespace React_ApiTemplate.Server.Models
{
   public class StateCode
   {
      public int StateId { get; set; }
      public string? StateName { get; set; }

      public CityCode? CityCode { get; set; } //One side of relationship
   }
}
