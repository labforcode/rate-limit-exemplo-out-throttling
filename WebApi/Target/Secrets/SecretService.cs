using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Target.Secrets;

public class SecretService : ISecretService
{
    private readonly IConfiguration _configuration;
    
    public SecretService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GerarToken(string sistema)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, sistema),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var secret = _configuration.GetSection("Secrets:Key").Value;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expires = DateTime.Now.AddMinutes(1);
        
        var token = new JwtSecurityToken(
            issuer: "Target",       // Emissor do token
            audience: "Client",     // Destinatário do token
            claims: claims,
            expires: expires,
            signingCredentials: creds
        );
        
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}