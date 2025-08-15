using Microsoft.EntityFrameworkCore;
using React_ApiTemplate.Server.Models;

namespace React_ApiTemplate.Server.Data
{
   public class AppDbContext : DbContext
   {
      public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
      {

      }
      //Add your model/table set
      public DbSet<UserInfo>  Users { get; set; }
      public DbSet<UserAddress> UserAddresses { get; set; }
      public DbSet<CityCode> CityCodes{ get; set; }
      public DbSet<StateCode> StateCodes{ get; set; }
      public DbSet<LoginDetails> LoginDetails{ get; set; }
   }
}

