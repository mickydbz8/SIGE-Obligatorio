
using Microsoft.EntityFrameworkCore;
using SIGE.Components;
using SIGE.Data;
using SIGE.Services;

var builder = WebApplication.CreateBuilder(args);

// Conexion original a MySQL
builder.Services.AddDbContext<SigeDbContext>(options =>
    options.UseMySQL(
        builder.Configuration.GetConnectionString("DefaultConnection")!
    )
);

// Servicio original de solicitudes
builder.Services.AddScoped<SolicitudesService>();

// NUEVO: Servicio para comunicarnos con Sige.Api
builder.Services.AddHttpClient<SolicitudesApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7057/");
});

builder.Services.AddHttpClient<UnidadesApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7057/");
});


builder.Services.AddHttpClient<UsuariosApiService>(
    client =>
    {
        client.BaseAddress =
            new Uri("https://localhost:7057/");
    });


// Componentes Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Controladores existentes
builder.Services.AddControllers();


var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true
);

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapControllers();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
