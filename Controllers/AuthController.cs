using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MoviesManager.Models;
using MoviesManager.Services;

namespace MoviesManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly MongoDBService _mongo;
        private readonly JwtService _jwt;
        private readonly ILogger<AuthController> _logger;

        public AuthController(MongoDBService mongo, JwtService jwt, ILogger<AuthController> logger)
        {
            _mongo = mongo;
            _jwt = jwt;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            _logger.LogInformation("Register attempt for username: {Username}", req.Username);

            var exists = await _mongo.Users.Find(u => u.Username == req.Username).AnyAsync();
            if (exists)
            {
                _logger.LogWarning("Registration failed - username already taken: {Username}", req.Username);
                return BadRequest("Username already taken.");
            }

            var user = new User
            {
                Username = req.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
            };

            await _mongo.Users.InsertOneAsync(user);
            _logger.LogInformation("User registered successfully: {Username}", req.Username);
            return Ok("User registered successfully.");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            _logger.LogInformation("Login attempt for username: {Username}", req.Username);

            var user = await _mongo.Users.Find(u => u.Username == req.Username).FirstOrDefaultAsync();
            if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            {
                _logger.LogWarning("Login failed for username: {Username}", req.Username);
                return Unauthorized("Invalid credentials.");
            }

            var token = _jwt.GenerateToken(user);
            _logger.LogInformation("Login successful for username: {Username}", req.Username);
            return Ok(new LoginResponse { Token = token });
        }
    }
}