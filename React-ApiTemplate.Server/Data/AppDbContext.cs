using Microsoft.EntityFrameworkCore;

namespace React_ApiTemplate.Server.Data
{
   public class AppDbContext : DbContext
   {
      public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
      {

      }
      //Add your model/table set
      //public DbSet<> MyProperty { get; set; };
   }
}

