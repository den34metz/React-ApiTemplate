using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using React_ApiTemplate.Server.Models;

namespace React_ApiTemplate.Server.Controllers
{
   [Route("api/[controller]")]
   [ApiController]
   public class UserController : ControllerBase
   {

      //Dummy Data
      static private List<UserInfo> users = new List<UserInfo>
      {
         new UserInfo
         {
            UserId = 1,
            Name = "Den",
            Email = "den@gmail.com",
            CreatedDate = DateTime.Now,
            UpdatedDate = DateTime.Now

         },
         new UserInfo
         {
            UserId = 2,
            Name = "D",
            Email = "den@gmail.com",
            CreatedDate = DateTime.Now,
            UpdatedDate = DateTime.Now

         },
         new UserInfo
         {
            UserId = 1,
            Name = "Sandy",
            Email = "den@gmail.com",
            CreatedDate = DateTime.Now,
            UpdatedDate = DateTime.Now

         }
      };


      [HttpGet]
      public ActionResult<List<UserInfo>> GetUsers()
      {
         return Ok(users);
      }
   }
}
