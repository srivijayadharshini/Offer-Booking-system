using Microsoft.AspNetCore.Mvc;
using OfferBookingAPI.Data;
using OfferBookingAPI.DTOs;
using OfferBookingAPI.Models;
using OfferBookingAPI.Services;

namespace OfferBookingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly JwtService _jwtService;

    public AuthController(
        AppDbContext context,
        JwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    [HttpPost("register")]
    public IActionResult Register(RegisterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) ||
            string.IsNullOrWhiteSpace(dto.Email) ||
            string.IsNullOrWhiteSpace(dto.Password) ||
            string.IsNullOrWhiteSpace(dto.Role))
        {
            return BadRequest(
                new
                {
                    message = "All fields are required"
                });
        }

        var existingUser = _context.Users
            .FirstOrDefault(x => x.Email == dto.Email);

        if (existingUser != null)
        {
            return BadRequest(
                new
                {
                    message = "Email already exists"
                });
        }

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            Password = dto.Password,
            Role = dto.Role
        };

        _context.Users.Add(user);

        _context.SaveChanges();

        return Ok(
            new
            {
                message = "User registered successfully"
            });
    }

    [HttpPost("login")]
    public IActionResult Login(LoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) ||
            string.IsNullOrWhiteSpace(dto.Password))
        {
            return BadRequest(
                new
                {
                    message = "Email and Password required"
                });
        }

        var user = _context.Users.FirstOrDefault(
            x => x.Email == dto.Email &&
                 x.Password == dto.Password);

        if (user == null)
        {
            return Unauthorized(
                new
                {
                    message = "Invalid credentials"
                });
        }

        var token =
            _jwtService.GenerateToken(user);

        return Ok(
            new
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
}