using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FinEdge.Api.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace FinEdge.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private static readonly HashSet<string> AllowedRoles = new(StringComparer.OrdinalIgnoreCase)
    {
        "Customer",
        "Underwriter",
        "Admin"
    };

    private readonly IConfiguration _config;

    public AuthController(IConfiguration config)
    {
        _config = config;
    }

    [HttpPost("token")]
    public ActionResult<AuthResponse> IssueToken([FromBody] LoginRequest request)
    {
        var role = AllowedRoles.FirstOrDefault(r => r.Equals(request.Role.Trim(), StringComparison.OrdinalIgnoreCase));
        if (role is null)
        {
            return BadRequest(new { error = "Role must be Customer, Underwriter, or Admin." });
        }

        var secret = _config["Jwt:Key"] ?? "FinEdge-Dev-Signing-Key-Change-In-Production-32Chars!";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddHours(4);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, request.Username.Trim()),
            new Claim(ClaimTypes.Role, role)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"] ?? "FinEdge.Api",
            audience: _config["Jwt:Audience"] ?? "FinEdge.Angular",
            claims: claims,
            expires: expires,
            signingCredentials: creds
        );

        return Ok(new AuthResponse(
            Token: new JwtSecurityTokenHandler().WriteToken(token),
            Username: request.Username.Trim(),
            Role: role,
            ExpiresAtUtc: expires
        ));
    }
}
