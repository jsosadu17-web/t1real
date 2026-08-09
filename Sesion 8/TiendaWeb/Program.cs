using TiendaWeb.Data;
using TiendaWeb.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<ConexionBD>();
builder.Services.AddScoped<IProductoRepositorio, ProductoRepositorio>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTodo", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddHttpClient("api", c =>
{
    c.BaseAddress = new Uri("http://localhost:5000/");
});

// ===== gRPC =====
builder.Services.AddGrpc();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Home/Error");

app.UseStaticFiles();
app.UseRouting();
app.UseCors("PermitirTodo");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapControllers();

// Publicar el servicio gRPC (usa HTTP/2; funciona sobre el endpoint https)
app.MapGrpcService<ProductoGrpcService>();

app.Run();
