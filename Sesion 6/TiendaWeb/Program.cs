using TiendaWeb.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<ConexionBD>();
builder.Services.AddScoped<IProductoRepositorio, ProductoRepositorio>();

// ===== CORS: permitir que otras aplicaciones consuman nuestro API =====
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTodo", policy =>
        policy.AllowAnyOrigin()     // cualquier dominio
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Home/Error");

app.UseStaticFiles();
app.UseRouting();

app.UseCors("PermitirTodo");   // <- activar la política CORS

// Rutas MVC (vistas)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Rutas por atributo del Web API ([Route("api/...")])
app.MapControllers();

app.Run();
