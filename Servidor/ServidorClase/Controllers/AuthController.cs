using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ServidorClase.Dtos;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ServidorClase.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly TokenValidationParameters _tokenValidationParameters;

    public AuthController(IOptionsMonitor<JwtBearerOptions> jwtOptions)
    {
        _tokenValidationParameters = jwtOptions
            .Get(JwtBearerDefaults.AuthenticationScheme)
            .TokenValidationParameters;
    }

    [HttpPost]
    public string Login([FromBody] LoginRequest data)
    {
        SecurityTokenDescriptor descriptor = new SecurityTokenDescriptor
        {
            Claims = new Dictionary<string, object>
            {
                { "id", 5 },
                { ClaimTypes.Email, data.Email },
                { ClaimTypes.Role, "user" }
            },
            Expires = DateTime.UtcNow.AddMinutes(30),
            SigningCredentials = new SigningCredentials(
                _tokenValidationParameters.IssuerSigningKey,
                SecurityAlgorithms.HmacSha256Signature)
        };

        JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
        SecurityToken token = tokenHandler.CreateToken(descriptor);
        string jwt = tokenHandler.WriteToken(token);

        return jwt;
    }

    [Authorize(Roles = "admin")]
    [HttpGet]
    public string Secreto()
    {
        return "Secreto";
    }
}
