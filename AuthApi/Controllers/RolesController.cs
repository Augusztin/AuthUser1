using AuthApi.Models;
using AuthApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthApi.Controllers
{
    [Route("roles")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly AuthuserContext _context;

        public RolesController(AuthuserContext context)
        {
            _context = context;
        }

        [HttpPost("new")]
        public async Task<IActionResult> NewRole([FromBody] NewRoleDto newRoleDto)
        {
            try
            {
                var role = new Role
                {
                    Id = Guid.NewGuid(),
                    Name = newRoleDto.Name,
                    RegTime = DateTime.Now
                };

                if (role is null)
                {
                    return NotFound(new { message = "Nincs találat" });
                }

                await _context.Roles.AddAsync(role);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Felvéve" });
            }
            catch (Exception e)
            {
                return BadRequest(new { message = e.Message });
            }
            
        }

        [HttpGet("all")]

        public async Task<IActionResult> AllRoles()
        {

            try
            {
                var roles = await _context.Roles.ToListAsync();

                if (roles is null)
                {
                    return NotFound(new { message = "Nincs találat" });
                }
            
                return Ok(roles);
            }
            catch (Exception e)
            {
                return BadRequest(new { message = e.Message });
            }
            
        }

        [HttpGet("byId")]

        public async Task<IActionResult> RolesById([FromQuery] Guid id)
        {
            try
            {
                var role = await _context.Roles.SingleOrDefaultAsync(r => r.Id == id);

                if (role is null)
                {
                    return NotFound(new { message = "Nincs találat" });
                }
                
                return Ok(role);
                
            }
            catch (Exception e)
            {
                return BadRequest(new { message = e.Message });
            }
            
        }
        
        

        [HttpPut("update")]
        public async Task<IActionResult> UpdateRole([FromQuery] Guid id, [FromBody] UpdateRoleDto updateRoleDto)
        {

            try
            {
                var role = await _context.Roles.SingleOrDefaultAsync( role => role.Id == id);

                if (role is null)
                {
                    return NotFound( new { message = "Nincs ilyen szerepkör"});
                }
            
                role.Name = updateRoleDto.Name;
            
                _context.Roles.Update(role);
                await _context.SaveChangesAsync();
            
                return Ok(new { message = "Frissítve" });
            }
            catch (Exception e)
            {
                return BadRequest(new { message = e.Message });
            }
            
            
            
        }

        [HttpDelete("delete")]

        public object DeleteRole([FromQuery] Guid id)
        {
            try
            {
                var role = _context.Roles.SingleOrDefault(r => r.Id == id);

                if (role is null)
                {
                    NotFound(new { message = "Nincs ilyen szerepkör" });
                }
            
                _context.Roles.Remove(role);
                _context.SaveChanges();
            
                return Ok(new { message = "Törölve" });
            }
            catch (Exception e)
            {
                return BadRequest(new { message = e.Message });
            }
            
        }
        
    }
}
