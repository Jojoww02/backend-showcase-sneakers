using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Security.Cryptography;
using BackendShowcaseSneakers.Data;
using BackendShowcaseSneakers.Models;
using BackendShowcaseSneakers.Models.Dto;
using BackendShowcaseSneakers.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using BCrypt.Net;

namespace BackendShowcaseSneakers.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly IEmailService _emailService;

    public AuthController(ApplicationDbContext context, IConfiguration configuration, IEmailService emailService)
    {
        _context = context;
        _configuration = configuration;
        _emailService = emailService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        if (await _context.Users.AnyAsync(u => u.Email == registerDto.Email))
        {
            return BadRequest(new { message = "Email sudah terdaftar" });
        }

        var user = new User
        {
            Email = registerDto.Email,
            FullName = registerDto.FullName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Registrasi berhasil" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
        {
            return Unauthorized(new { message = "Email atau password salah" });
        }

        var token = GenerateJwtToken(user);
        return Ok(new { token });
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto forgotPasswordDto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == forgotPasswordDto.Email);
        if (user == null)
        {
            return Ok(new { message = "Jika email terdaftar, instruksi reset password telah dikirim." });
        }

        var otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        user.ResetToken = otp;
        user.ResetTokenExpiry = DateTime.UtcNow.AddMinutes(15);
        await _context.SaveChangesAsync();

        var body = $"Kode OTP Anda: {otp}\nOTP berlaku 15 menit.";
        await _emailService.SendEmailAsync(user.Email, "Kode OTP Reset Password", body);

        return Ok(new { message = "Jika email terdaftar, kode OTP telah dikirim ke email.", otp });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto resetPasswordDto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == resetPasswordDto.Email);

        if (user == null || user.ResetToken != resetPasswordDto.Token || user.ResetTokenExpiry < DateTime.UtcNow)
        {
            return BadRequest(new { message = "Token tidak valid atau sudah kadaluarsa." });
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(resetPasswordDto.NewPassword);
        user.ResetToken = null;
        user.ResetTokenExpiry = null;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Password berhasil diubah. Silakan login kembali." });
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
        {
            return Unauthorized(new { message = "Token tidak valid." });
        }

        if (!int.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized(new { message = "User ID pada token tidak valid." });
        }

        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            return NotFound(new { message = "User tidak ditemukan." });
        }

        var totalArticles = await _context.Articles.CountAsync(a => a.CreatedByUserId == userId);
        var totalGalleryImages = await _context.GalleryImages.CountAsync(g => g.CreatedByUserId == userId);

        return Ok(new
        {
            user.Id,
            user.Email,
            user.FullName,
            user.CreatedAt,
            totalArticles,
            totalGalleryImages
        });
    }
    private string GenerateJwtToken(User user)
    {
        var jwtKey = _configuration["Jwt:Key"];
        var key = Encoding.ASCII.GetBytes(jwtKey ?? "SecretKeyForDevelopmentOnly1234567890");

        var tokenHandler = new JwtSecurityTokenHandler();
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email)
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout()
    {
        return Ok(new { message = "Logout berhasil. Silakan hapus token di client." });
    }
}