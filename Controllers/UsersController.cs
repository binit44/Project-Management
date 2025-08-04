using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagementAPI.Data;
using ProjectManagementAPI.Models;
using System.Security.Claims;

namespace ProjectManagementAPI.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        public UsersController(AppDbContext context) => _context = context;

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAllUsers() => Ok(_context.Users.ToList());

        [HttpPut("{id}/role")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateUserRole(Guid id, [FromBody] UserRole role)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();
            user.Role = role;
            _context.SaveChanges();
            return Ok(user);
        }

        [HttpGet("profile")]
        [Authorize]
        public IActionResult GetProfile()
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            return Ok(_context.Users.FirstOrDefault(u => u.Email == email));
        }
    }
}
