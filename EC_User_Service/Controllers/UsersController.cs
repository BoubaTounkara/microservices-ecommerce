using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EC_User_Service.Data;
using EC_User_Service.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EC_User_Service.Controllers
{
    [ApiController]
    [Route("[controller]")]

    public class UsersController : ControllerBase
    {
        private readonly UserDbContext _context;

        public UsersController(UserDbContext context)
        {
            _context = context;
        }

        // ✅ POST /api/users — utilisé par AuthService après inscription
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] User user)
        {
            var exists = await _context.Users.AnyAsync(u => u.Id == user.Id || u.Email == user.Email);
            if (exists)
                return Conflict("Utilisateur déjà existant.");

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMe), new { }, user);
        }

        // ✅ GET /api/users/me — voir son profil
        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<User>> GetMe()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
                return NotFound();

            return user;
        }

        // ✅ PUT /api/users/me — modifier tout son profil
        [Authorize]
        [HttpPut("me")]
        public async Task<IActionResult> UpdateMe([FromBody] User updated)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
                return NotFound();

            user.Name = updated.Name;
            user.Adresse = updated.Adresse;
            user.Telephone = updated.Telephone;
            user.Password = updated.Password;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ✅ PATCH /api/users/me — modifier partiellement
        [Authorize]
        [HttpPatch("me")]
        public async Task<IActionResult> PatchMe([FromBody] User patch)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
                return NotFound();

            if (!string.IsNullOrEmpty(patch.Name))
                user.Name = patch.Name;

            if (!string.IsNullOrEmpty(patch.Adresse))
                user.Adresse = patch.Adresse;

            if (!string.IsNullOrEmpty(patch.Telephone))
                user.Telephone = patch.Telephone;

            if (!string.IsNullOrEmpty(patch.Password))
                user.Password = patch.Password;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ✅ DELETE /api/users/me — supprimer son profil
        [Authorize]
        [HttpDelete("me")]
        public async Task<IActionResult> DeleteMe()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
                return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
