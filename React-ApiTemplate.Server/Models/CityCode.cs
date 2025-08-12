namespace React_ApiTemplate.Server.Models
{
   public class CityCode
   {
      public int CityId { get; set; }
      public int StateId { get; set; } //many side of relationship
      public string? City { get; set; }
      public string? County { get; set; }
      public double Latitude { get; set; }
      public double Longitude { get; set; }
   }
}
