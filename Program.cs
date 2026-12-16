using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------- Register services into the DI container ----------

// Database: EF Core with the Pomelo MySQL provider.
// The connection string comes from configuration (user-secrets / appsettings),
// never from source code.
var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Business logic: one instance per HTTP request (Scoped lifetime).
builder.Services.AddScoped<IStudentService, StudentService>();

builder.Services.AddControllers();            // Web API controllers (return JSON)
builder.Services.AddControllersWithViews();   // MVC controllers (return HTML pages)

// Swagger: generates the OpenAPI spec + the test UI at /swagger.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ---------- Middleware pipeline: runs top-to-bottom on every request ----------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles(); // serves files from wwwroot (Bootstrap, site.css, site.js)

// Conventional MVC routing: "/" opens the Dashboard, "/Students" the list.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllers();

app.Run();
