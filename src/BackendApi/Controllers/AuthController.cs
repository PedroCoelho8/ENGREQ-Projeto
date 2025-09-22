using BackendApi.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BackendApi.Services;
using BackendApi.Services.Interfaces;
using Domain.Users;
using Microsoft.AspNetCore.Authorization;

namespace BackendApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly BackendContext _context;
        private readonly IConfiguration _configuration;

        private readonly ProdutorService _produtorService;
        private readonly ICoprodutorService _coprodutorService;
        private readonly IGestorService _gestorService;
            
        public AuthController(BackendContext context, IConfiguration configuration,
            ProdutorService produtorService ,ICoprodutorService coprodutorService,
            IGestorService gestorService)
        {
            _context = context;
            _configuration = configuration;
            _produtorService = produtorService;
            _coprodutorService = coprodutorService ?? throw new ArgumentNullException(nameof(coprodutorService)); 
            _gestorService = gestorService ?? throw new ArgumentNullException(nameof(gestorService));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User loginUser)
        {
            var user = _context.Users.SingleOrDefault(u => u.Username == loginUser.Username);

            if (user == null || !VerifyPassword(loginUser.Password, user.Password))
                return Unauthorized("Credenciais inválidas.");

            // var token = GenerateJwtToken(user);

            switch (user.Role)
            {
                case Role.Produtor:
                    var produtor = await _produtorService.GetByIdAsync(user.Id);
                    return Ok(produtor);
                case Role.CoProdutor:
                    var coprodutor = await _coprodutorService.GetCoprodutorByIdAsync(user.Id);
                    return Ok(coprodutor);
                case Role.Gestor:
                default:
                    var gestor = await _gestorService.GetGestorById(user.Id);
                    return Ok(gestor);
            }
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] User newUser)
        {
            if (_context.Users.Any(u => u.Username == newUser.Username))
                return Conflict("O nome de utilizador já existe.");

            var user = new User(newUser.Username, HashPassword(newUser.Password), newUser.Role);
            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok("Utilizador registado com sucesso.");
        }

        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        private bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }

        private string GenerateJwtToken(User user)
        {
            var key = _configuration["JwtSettings:Key"];
            var issuer = _configuration["JwtSettings:Issuer"];
            var audience = _configuration["JwtSettings:Audience"];

            if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(issuer) || string.IsNullOrEmpty(audience))
            {
                throw new ArgumentException("As configurações de JWT (Key, Issuer, Audience) não estão corretamente configuradas.");
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var symKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var creds = new SigningCredentials(symKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
