using EC_Auth_Service.Models;
using EC_Auth_Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Net.Http.Json;

namespace EC_Auth_Service.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthDbContext _context;
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;

        public AuthController(AuthDbContext context, IConfiguration config, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _config = config;
            _httpClient = httpClientFactory.CreateClient(); // HttpClient par défaut
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserViewModel model)
        {
            if (_context.Users.Any(u => u.Email == model.Email))
                return Conflict("Un compte avec cet email existe déjà.");

            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                Password = model.Password,
                Adresse = model.Adresse,
                Telephone = model.Telephone,
                Role = model.Role ?? "Client"
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            // Appel à UserService pour créer le profil utilisateur (après SaveChanges pour avoir l’Id)
            var userDto = new
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Adresse = user.Adresse,
                Telephone = user.Telephone
            };

            try
            {
                await _httpClient.PostAsJsonAsync("http://localhost:5002/api/users", userDto);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de l’appel à UserService : " + ex.Message);
            }

            return Ok("Inscription réussie.");
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginViewModel model)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == model.Email && u.Password == model.Password);

            if (user == null)
                return Unauthorized("Email ou mot de passe incorrect.");

            var token = GenerateJwtToken(user);
            return Ok(new
            {
                token,
                user = new
                {
                    user.Id,
                    user.Name,
                    user.Email,
                    user.Role
                }
            });
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Role, user.Role ?? "Client")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
