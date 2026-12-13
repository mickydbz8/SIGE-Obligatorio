<<<<<<< HEAD

=======
using Microsoft.AspNetCore.Authentication.JwtBearer;
>>>>>>> origin/main
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SIGE.Api.Interfaces;
using SIGE.Api.Repository;
using SIGE.Api.Services;
using SIGE.Data;
using SIGE.Services;
<<<<<<< HEAD
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

=======
using System.Text;
>>>>>>> origin/main

var builder = WebApplication.CreateBuilder(args);

// Controladores de la API
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// Documentación OpenAPI
builder.Services.AddOpenApi();
// Autenticación JWT
var jwtKey = builder.Configuration["Jwt:Key"]!;

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey)
        ),

        ClockSkew = TimeSpan.Zero
    };
});

// Conexión a MySQL
builder.Services.AddDbContext<SigeDbContext>(options =>
    options.UseMySQL(
        builder.Configuration.GetConnectionString("DefaultConnection")!
    )
);

// Repositorios
builder.Services.AddScoped<
    IUsuarioRepository, UsuarioRepository>();

builder.Services.AddScoped<
    IUnidadeRepository, UnidadeRepository>();

builder.Services.AddScoped<
    IResumenRepository, ResumenRepository>();

<<<<<<< HEAD
builder.Services.AddScoped<
    IContratoRepository, ContratoRepository>();

builder.Services.AddScoped<IPagoRepository, PagoRepository>();

// Servicios
builder.Services.AddScoped<UsuariosService>();

builder.Services.AddScoped<AuthService>();

builder.Services.AddScoped<UnidadesService>();

builder.Services.AddScoped<
    IContratoService, ContratoService>();

builder.Services.AddScoped<IPagoService, PagoService>();

builder.Services.AddScoped<
    IGastosComunesRepository, GastosComunesRepository>();

builder.Services.AddScoped<
    IGastosComunesService, GastosComunesService>();

builder.Services.AddScoped<IProveedorRepository, ProveedorRepository>();

builder.Services.AddScoped<IProveedorService, ProveedorService>();
=======
builder.Services.AddScoped<SolicitudesService>();



var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Falta Jwt:Key");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("Falta Jwt:Issuer");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("Falta Jwt:Audience");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,

                ValidateAudience = true,
                ValidAudience = jwtAudience,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey)),

                ClockSkew = TimeSpan.FromMinutes(1)
            };
    });

builder.Services.AddAuthorization();

>>>>>>> origin/main

var app = builder.Build();

// Configuración de OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// HTTPS
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
