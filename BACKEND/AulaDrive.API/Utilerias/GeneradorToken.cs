using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AulaDrive.API.Configuracion;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AulaDrive.API.Utilerias;

public class GeneradorToken
{
    private readonly JwtConfiguracion _jwtConfig;

    public GeneradorToken(IOptions<JwtConfiguracion> jwtOptions)
    {
        _jwtConfig = jwtOptions.Value;
    }

    public string Generar(int usuarioId, string usuario, string nombreCompleto, string rol)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuarioId.ToString()),
            new(JwtRegisteredClaimNames.Sub, usuarioId.ToString()),
            new("usuario", usuario),
            new(ClaimTypes.Name, nombreCompleto),
            new(ClaimTypes.Role, rol)
        };

        var llave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtConfig.Key));
        var credenciales = new SigningCredentials(llave, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtConfig.Issuer,
            audience: _jwtConfig.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtConfig.ExpiracionMinutos),
            signingCredentials: credenciales
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}