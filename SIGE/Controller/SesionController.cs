using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;

namespace SIGE.Controllers;

[Route("sesion")]
public class SesionController : Controller
{
    private readonly IHttpClientFactory _factory;

    public SesionController(IHttpClientFactory factory)
    {
        _factory = factory;
    }

    [HttpPost("iniciar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Iniciar(
        [FromForm] LoginDatos datos)
    {
        if (string.IsNullOrWhiteSpace(datos.Email) ||
            string.IsNullOrWhiteSpace(datos.Password))
        {
            return Redirect("/login?error=credenciales");
        }

        try
        {
            var api = _factory.CreateClient("SIGE_API_AUTH");

            using var respuesta = await api.PostAsJsonAsync(
                "api/auth/login",
                new
                {
                    email = datos.Email.Trim(),
                    password = datos.Password
                });

            if (!respuesta.IsSuccessStatusCode)
            {
                return Redirect("/login?error=credenciales");
            }

            var login = await respuesta.Content
                .ReadFromJsonAsync<LoginApiRespuesta>();

            if (login == null ||
                string.IsNullOrWhiteSpace(login.AccessToken) ||
                login.ExpiresAtUtc <= DateTimeOffset.UtcNow)
            {
                return Redirect("/login?error=servidor");
            }

            // Verificar el token con la propia API
            using var solicitud = new HttpRequestMessage(
                HttpMethod.Get, "api/auth/perfil");

            solicitud.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer", login.AccessToken);

            using var respuestaPerfil =
                await api.SendAsync(solicitud);

            if (!respuestaPerfil.IsSuccessStatusCode)
            {
                return Redirect("/login?error=servidor");
            }

            var perfil = await respuestaPerfil.Content
                .ReadFromJsonAsync<PerfilApiRespuesta>();

            if (perfil == null ||
                string.IsNullOrWhiteSpace(perfil.Id) ||
                string.IsNullOrWhiteSpace(perfil.Email) ||
                string.IsNullOrWhiteSpace(perfil.Rol))
            {
                return Redirect("/login?error=servidor");
            }

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier, perfil.Id),

                new Claim(
                    ClaimTypes.Email, perfil.Email),

                new Claim(
                    ClaimTypes.Role, perfil.Rol),

                new Claim(
                    "sige_api_token", login.AccessToken)
            };

            var identidad = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identidad),
                new AuthenticationProperties
                {
                    IsPersistent = false,
                    ExpiresUtc = login.ExpiresAtUtc
                });

            return perfil.Rol == "ADMIN"
                ? Redirect("/usuarios")
                : Redirect("/");
        }
        catch (HttpRequestException)
        {
            return Redirect("/login?error=servidor");
        }
        catch (TaskCanceledException)
        {
            return Redirect("/login?error=servidor");
        }
    }

    [HttpGet("estado")]
    public IActionResult Estado()
    {
        return Ok(new
        {
            autenticado = User.Identity?.IsAuthenticated == true,
            rol = User.FindFirstValue(ClaimTypes.Role)
        });
    }

    [HttpPost("salir")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Salir()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return Redirect("/login");
    }
}

public class LoginDatos
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}

public record LoginApiRespuesta(
    string AccessToken,
    DateTimeOffset ExpiresAtUtc,
    string Rol
);

public record PerfilApiRespuesta(
    string Id,
    string Email,
    string Rol
);
