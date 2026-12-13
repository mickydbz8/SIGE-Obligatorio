using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SIGE.Data;
using SIGE.Models;

namespace SIGE.Services;

public sealed class JwtMovil
{
    private const string Emisor = "Sige.Api";
    private const string Audiencia = "SIGE-Mobile";
    private const string ClaimRol = "role";
    private readonly SymmetricSecurityKey? _clave;

    public JwtMovil(IConfiguration configuracion)
    {
        var valor = configuracion["Jwt:SigningKey"];
        if (string.IsNullOrWhiteSpace(valor)) return;

        try
        {
            var bytes = Convert.FromBase64String(valor);
            if (bytes.Length >= 32) _clave = new SymmetricSecurityKey(bytes);
        }
        catch (FormatException)
        {
            // La clave se configura como Base64 en los secretos de la API.
        }
    }

    public bool Configurado => _clave is not null;

    public TokenValidationParameters ParametrosValidacion() => new()
    {
        ValidIssuer = Emisor,
        ValidAudience = Audiencia,
        IssuerSigningKey = _clave,
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
        RoleClaimType = ClaimRol,
        ClockSkew = TimeSpan.FromSeconds(30)
    };

    public string Emitir(usuario cuenta)
    {
        var clave = _clave ?? throw new InvalidOperationException("Falta configurar JWT.");
        var ahora = DateTime.UtcNow;

        var token = new JwtSecurityToken(
            issuer: Emisor,
            audience: Audiencia,
            claims:
            [
                new Claim(JwtRegisteredClaimNames.Sub, cuenta.id.ToString(CultureInfo.InvariantCulture)),
                new Claim(ClaimRol, cuenta.rol)
            ],
            notBefore: ahora,
            expires: ahora.AddHours(1),
            signingCredentials: new SigningCredentials(clave, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public static int? ObtenerUsuarioId(ClaimsPrincipal? usuario) =>
        int.TryParse(usuario?.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) && id > 0
            ? id
            : null;

    public static async Task ValidarUsuarioAsync(TokenValidatedContext contexto)
    {
        var id = ObtenerUsuarioId(contexto.Principal);
        if (id is null)
        {
            contexto.Fail("Identidad de sesión inválida.");
            return;
        }

        var db = contexto.HttpContext.RequestServices.GetRequiredService<SigeDbContext>();
        var rol = await db.usuarios.AsNoTracking()
            .Where(u => u.id == id && u.activo == true)
            .Select(u => u.rol)
            .SingleOrDefaultAsync(contexto.HttpContext.RequestAborted);

        if (rol is null || contexto.Principal?.IsInRole(rol) != true)
        {
            contexto.Fail("La cuenta o su rol ya no están vigentes.");
        }
    }
}