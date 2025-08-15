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
            UserId = 3,
            Name = "Sandy",
            Email = "den@gmail.com",
            CreatedDate = DateTime.Now,
            UpdatedDate = DateTime.Now

         }
      };

      //Using ActionResult gets a status code ex: 200
      [HttpGet]
      public ActionResult<List<UserInfo>> GetUsers()
      {
         return Ok(users);
      }

      [HttpGet("{id}")]
      public ActionResult<UserInfo> GetUserById(int id)
      {
         var user = users.FirstOrDefault(x => x.UserId == id);//Get the users id from the data

         if(user != null)
         {
            return Ok(user);
         }else
         {
            return NotFound();
         }
         
      }

      [HttpPost]
      public ActionResult<UserInfo> AddUser(UserInfo user)
      {
         if (user == null)
            return BadRequest();
         users.Add(user);
         //the user was created method
         return CreatedAtAction(nameof(GetUserById), new {id = user.UserId}, user);
      }

      //Use IActionResult because not returning an object, just the status code
      [HttpPut("{id}")]
      public IActionResult UpdateUser(int id, UserInfo newUser)
      {
         var user = users.FirstOrDefault(x  => x.UserId == id);
         if(user == null) 
            return NotFound();

         user.UserId = newUser.UserId;
         user.Name = newUser.Name;
         user.Email = newUser.Email;
         user.UpdatedDate = newUser.UpdatedDate;

         return NoContent();
      }

      [HttpDelete("{id}")]
      public IActionResult DeleteUser(int id)
      {
         var user = users.FirstOrDefault(x => x.UserId==id);

         if (user == null)
            return NotFound();
         users.Remove(user);
         return NoContent();
      }

   }
}
