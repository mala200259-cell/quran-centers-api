using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuranCenters.Api.Data;

namespace QuranCenters.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    // POST: api/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Identifier) || string.IsNullOrWhiteSpace(request.Password))
        {
            return UnprocessableEntity(new { message = "يرجى إدخال البريد الإلكتروني أو رقم الهاتف وكلمة المرور." });
        }

        var normalized = request.Identifier.Trim().ToLower();

        var user = await _context.Users.FirstOrDefaultAsync(u =>
            (u.Email != null && u.Email.ToLower() == normalized) ||
            (u.Phone != null && u.Phone.ToLower() == normalized) ||
            u.UserCode.ToLower() == normalized);

        if (user == null)
        {
            return Unauthorized(new { message = "بيانات الدخول غير صحيحة." });
        }

        if (!user.IsActive)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "هذا الحساب غير مفعّل حالياً." });
        }

        bool validPassword = false;
        try
        {
            validPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
        }
        catch
        {
            validPassword = false;
        }

        if (!validPassword)
        {
            return Unauthorized(new { message = "بيانات الدخول غير صحيحة." });
        }

        var token = GenerateJwtToken(user);

        return Ok(new
        {
            message = "تم تسجيل الدخول بنجاح.",
            token,
            user = new
            {
                user.UserCode,
                user.BranchCode,
                user.FullName,
                user.Email,
                user.Phone,
                user.Role,
                user.AttendanceMode,
                user.IsActive
            }
        });
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSection = _configuration.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserCode),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, user.Role),
            new("branch_code", user.BranchCode)
        };

        if (!string.IsNullOrWhiteSpace(user.Email))
            claims.Add(new Claim(ClaimTypes.Email, user.Email));

        var expireMinutes = int.TryParse(jwtSection["ExpireMinutes"], out var mins) ? mins : 1440;

        var tokenDescriptor = new JwtSecurityToken(
            issuer: jwtSection["Issuer"],
            audience: jwtSection["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expireMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
    }
}

public class LoginRequest
{
    public string Identifier { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}