using Lab08.Core;
using Lab08.Models;
using Lab08.Repositories.Implementations;
using Lab08.Repositories.Interfaces;
using Lab08.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configuración de Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Inyección de Dependencias de Repositorios y Servicios
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderDetailRepository, OrderDetailRepository>();
builder.Services.AddScoped<IReportService, ReportService>();

// Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Configuración de la Base de Datos (MySQL)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<LinqDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

var app = builder.Build();

// --- CONFIGURACIÓN DE SWAGGER ---
// IMPORTANTE: Movemos esto FUERA del "if (IsDevelopment)" para que se vea en Render
app.UseSwagger();
app.UseSwaggerUI(c => 
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Lab08 API V1");
    c.RoutePrefix = string.Empty; // Esto hace que Swagger aparezca en la raíz (midominio.com/)
});

// Redirección HTTPS y autorización
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();