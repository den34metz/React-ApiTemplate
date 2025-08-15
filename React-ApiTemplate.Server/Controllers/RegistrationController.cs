using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using React_ApiTemplate.Server.Data;
using React_ApiTemplate.Server.Models;

namespace React_ApiTemplate.Server.Controllers
{
   [Route("api/[controller]")]
   [ApiController]
   public class RegistrationController : ControllerBase
   {
      private readonly AppDbContext _context;

      public RegistrationController(AppDbContext context)
      {
         _context = context;
      }
      [HttpGet]
      public async Task<IActionResult> GetStates()
      {
         var states = await _context.StateCodes.ToListAsync();

         if(states != null)
         {
            return Ok(states);
         }else
         {
            return BadRequest();
         }
         
      }

      //Get the state id and all cities in that state
      [HttpGet]
      [Route("{id}")]
      public async Task<IActionResult> GetCities(int id)
      {
         var cities = await _context.CityCodes.Where(x => x.StateId == id ).OrderBy(x => x.City).ToListAsync();

         if(cities != null)
         {
            return Ok(cities);
         }else
         {
            return BadRequest();
         }
      }
   }
}
