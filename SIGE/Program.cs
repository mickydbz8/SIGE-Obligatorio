using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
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
builder.Services.AddScoped<AsignacionesService>();
builder.Services.AddScoped<NotificacionesService>();
builder.Services.AddScoped<DocumentacionService>();

// NUEVO: Servicio para comunicarnos con Sige.Api
builder.Services.AddHttpClient<SolicitudesApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7057/");
});

builder.Services.AddHttpClient<UnidadesApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7057/");
});


builder.Services.AddHttpClient<GastosComunesApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7057/");
});

builder.Services.AddHttpClient<PagosApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7057/");
});

builder.Services.AddHttpClient<ProveedoresApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7057/");
});

builder.Services.AddHttpClient<UsuariosApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7057/");
});


builder.Services.AddHttpClient<GastosComunesApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7057/");
});

builder.Services.AddHttpClient<PagosApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7057/");
});

builder.Services.AddHttpClient<ProveedoresApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7057/");
});



// Componentes Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Controladores existentes

builder.Services.AddControllersWithViews();



builder.Services
    .AddAuthentication(
        CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/denegado";

        options.Cookie.Name = "SIGE.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy =
            CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;

        options.ExpireTimeSpan =
            TimeSpan.FromMinutes(30);

        options.SlidingExpiration = false;
    });

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddHttpClient("SIGE_API_AUTH", client =>
{
    client.BaseAddress =
        new Uri("https://localhost:7057/");
});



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

app.UseAuthentication();

app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapControllers();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
