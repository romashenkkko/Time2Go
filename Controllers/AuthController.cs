using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Time2Go.Data;
using Time2Go.DTOs;
using Time2Go.Enums;
using Time2Go.Models;
using Time2Go.Services;
using RegisterRequest = Time2Go.DTOs.RegisterRequest;

namespace Time2Go.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User> _hasher;
        private readonly JwtTokenService _jwtService;

        public AuthController(AppDbContext context, JwtTokenService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
            _hasher = new PasswordHasher<User>();
        }

        // POST: api/auth/register
        [HttpPost("register")]
        public IActionResult Register(RegisterRequest request)
        {
            // Check if user exists
            var exists = _context.Users.Any(x => x.Email == request.Email);
            if (exists)
                return BadRequest("Email already exists");

            var user = new User
            {
                Email = request.Email,
                Role = request.Role
            };

            user.PasswordHash =
                _hasher.HashPassword(user, request.Password);

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok("User registered successfully");
        }
        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            var user = _context.Users.FirstOrDefault(x => x.Email == request.Email);
            if (user == null)
                return Unauthorized("Invalid credentials");

            var result = _hasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password
            );

            if (result == PasswordVerificationResult.Failed)
                return Unauthorized("Invalid credentials");

            var token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                token,
                user.Role
            });
        }

    }

}