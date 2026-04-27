using CrudUsuarios.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ─── SERVICIOS ────────────────────────────────────────────────────────────────

builder.Services.AddControllersWithViews();

// Conexión a la base de datos
// ⚠️ Cambia el string de conexión por el de tu DB en DBeaver (appsettings.json)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
    // Si usas PostgreSQL:
    // options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
    // Si usas MySQL:
    // options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"), ServerVersion.AutoDetect(...))
);

// ─── APP ──────────────────────────────────────────────────────────────────────

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Ruta por defecto → va directo a Users/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Users}/{action=Index}/{id?}");

app.Run();
