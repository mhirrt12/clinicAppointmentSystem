
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ClinicAppointmentSystem3.Data.Entities;
using Microsoft.IdentityModel.Tokens;

namespace ClinicAppointmentSystem3.BusinesssApi.Services;

public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _configuration;
    public JwtTokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    public string GenerateToken(User user)
    {
        var key = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is missing.");

        var issuer = _configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT Issuer is missing.");

        var audience = _configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT Audience is missing.");

        var duration = _configuration.GetValue<int>( "Jwt:DurationInMinutes");

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));

        var credentials = new SigningCredentials( securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[] {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.Role), new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken( issuer: issuer,audience: audience,claims: claims, expires: DateTime.UtcNow.AddMinutes(duration > 0 ? duration : 60),signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
