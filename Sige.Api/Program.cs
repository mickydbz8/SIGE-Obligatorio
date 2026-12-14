
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SIGE.Api.Interfaces;
using SIGE.Api.Repository;
using SIGE.Api.Services;
using SIGE.Data;
using SIGE.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ====================================
// CONTROLADORES Y OPENAPI
// ====================================

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// ====================================
// CONEXIÓN A MYSQL
// ====================================

builder.Services.AddDbContext<SigeDbContext>(options =>
    options.UseMySQL(
        builder.Configuration
            .GetConnectionString("DefaultConnection")!
    )
);

// ====================================
// USUARIOS
// ====================================

builder.Services.AddScoped<
    IUsuarioRepository,
    UsuarioRepository>();

builder.Services.AddScoped<UsuariosService>();

// ====================================
// UNIDADES
// ====================================

builder.Services.AddScoped<
    IUnidadeRepository,
    UnidadeRepository>();

builder.Services.AddScoped<UnidadesService>();

// ====================================
// RESUMEN / INICIO
// ====================================

builder.Services.AddScoped<
    IResumenRepository,
    ResumenRepository>();

// ====================================
// SOLICITUDES DE MANTENIMIENTO
// ====================================

builder.Services.AddScoped<SolicitudesService>();

// ====================================
// CONTRATOS
// ====================================

builder.Services.AddScoped<
    IContratoRepository,
    ContratoRepository>();

builder.Services.AddScoped<
    IContratoService,
    ContratoService>();

// ====================================
// GASTOS COMUNES
// YA FUNCIONA
// ====================================

builder.Services.AddScoped<
    IGastosComunesRepository,
    GastosComunesRepository>();

builder.Services.AddScoped<
    IGastosComunesService,
    GastosComunesService>();

// ====================================
// PAGOS
// ====================================

builder.Services.AddScoped<
    IPagoRepository,
    PagoRepository>();

builder.Services.AddScoped<
    IPagoService,
    PagoService>();

// ====================================
// PROVEEDORES
// ====================================

builder.Services.AddScoped<
    IProveedorRepository,
    ProveedorRepository>();

builder.Services.AddScoped<
    IProveedorService,
    ProveedorService>();

// ====================================
// CONFIGURACIÓN JWT
// ====================================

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

// ====================================
// CONSTRUIR LA APLICACIÓN
// ====================================

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// ====================================
// AUTENTICACIÓN Y AUTORIZACIÓN
// ====================================

app.UseAuthentication();
app.UseAuthorization();

// ====================================
// ENDPOINTS DE LA API
// ====================================

app.MapControllers();

app.Run();
