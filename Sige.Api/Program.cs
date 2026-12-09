using Microsoft.EntityFrameworkCore;
using SIGE.Api.Interfaces;
using SIGE.Api.Repository;
using SIGE.Data;
using SIGE.Services;

var builder = WebApplication.CreateBuilder(args);

// Controladores de la API
builder.Services.AddControllers();

// Documentacion OpenAPI
builder.Services.AddOpenApi();

// Conexion a MySQL
builder.Services.AddDbContext<SigeDbContext>(options =>
    options.UseMySQL(
        builder.Configuration.GetConnectionString("DefaultConnection")!
    )
);

// Servicio de solicitudes de mantenimiento
builder.Services.AddScoped<
    IUsuarioRepository, UsuarioRepository>();

builder.Services.AddScoped<UsuariosService>();

builder.Services.AddScoped<
    IUnidadeRepository, UnidadeRepository>();

builder.Services.AddScoped<
    IResumenRepository, ResumenRepository>();

builder.Services.AddScoped<SolicitudesService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}


app.UseAuthorization();

app.MapControllers();

app.Run();
