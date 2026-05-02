using Microsoft.EntityFrameworkCore;
using LibreriaDigitalApi.Data;
using LibreriaDigitalApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Configuración de Servicios
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // Esto activa Swagger

// Base de datos y Repositorios
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("LibreriaDb"));

builder.Services.AddScoped<IBookRepository, BookRepository>();

var app = builder.Build();

// Configuración de la interfaz visual (Swagger)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Libreria Digital API V1");
        c.RoutePrefix = string.Empty; // Esto hará que la API bonita salga apenas abras el link
    });
}

app.UseAuthorization();
app.MapControllers();

app.Run();