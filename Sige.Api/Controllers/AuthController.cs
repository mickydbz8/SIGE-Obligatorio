<<<<<<< HEAD
﻿using Microsoft.AspNetCore.Mvc;
using SIGE.Api.Models;
using SIGE.Api.Services;
=======
﻿using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SIGE.Api.Interfaces;
using SIGE.Api.Models;
using SIGE.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
>>>>>>> origin/main

namespace SIGE.Api.Controllers;

[ApiController]
<<<<<<< HEAD
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest("El email y la contraseña son obligatorios.");
        }

        var resultado = await _authService.IniciarSesionAsync(
            request.Email,
            request.Password
        );

        if (resultado == null)
        {
            return Unauthorized("Email o contraseña incorrectos, o usuario inactivo.");
        }

        return Ok(resultado);
    }
=======
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUsuarioRepository _repository;
    private readonly IConfiguration _configuration;

    public AuthController(
        IUsuarioRepository repository,
        IConfiguration configuration)
    {
        _repository = repository;
        _configuration = configuration;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest datos)
    {
        var usuario = await _repository.GetByEmailAsync(
            datos.Email.Trim()
        );

        if (usuario == null ||
            usuario.activo != true ||
            string.IsNullOrWhiteSpace(usuario.password_hash))
        {
            return Unauthorized(
                "Credenciales incorrectas.");
        }

        var hasher = new PasswordHasher<usuario>();

        var resultado = hasher.VerifyHashedPassword(
            usuario,
            usuario.password_hash,
            datos.Password
        );

        if (resultado == PasswordVerificationResult.Failed)
        {
            return Unauthorized(
                "Credenciales incorrectas.");
        }

        var clave = _configuration["Jwt:Key"]!;
        var emisor = _configuration["Jwt:Issuer"]!;
        var audiencia = _configuration["Jwt:Audience"]!;

        var rol = usuario.rol == "ADMIN"
            ? "ADMIN"
            : "INQUILINO";

        var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                usuario.id.ToString()),

            new Claim(
                ClaimTypes.Email,
                usuario.email),

            new Claim(
                ClaimTypes.Role,
                rol),

            new Claim(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString())
        };

        var expiracion = DateTime.UtcNow.AddMinutes(30);

        var token = new JwtSecurityToken(
            issuer: emisor,
            audience: audiencia,
            claims: claims,
            expires: expiracion,
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(clave)),
                SecurityAlgorithms.HmacSha256)
        );

        return Ok(new
        {
            accessToken = new JwtSecurityTokenHandler()
                .WriteToken(token),
            expiresAtUtc = expiracion,
            rol
        });


    }


    // Comprobar que el usuario inició sesión
    [Authorize]
    [HttpGet("perfil")]
    public IActionResult ObtenerPerfil()
    {
        return Ok(new
        {
            Id = User.FindFirstValue(
                ClaimTypes.NameIdentifier),

            Email = User.FindFirstValue(
                ClaimTypes.Email),

            Rol = User.FindFirstValue(
                ClaimTypes.Role)
        });
    }

    // Solo los administradores pueden acceder
    [Authorize(Roles = "ADMIN")]
    [HttpGet("admin")]
    public IActionResult SoloAdmin()
    {
        return Ok(new
        {
            mensaje = "Acceso autorizado como ADMIN"
        });
    }

>>>>>>> origin/main
}
