using Microsoft.EntityFrameworkCore;
using SistemaHospedaje.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Configurar la conexion con SQL Server.
var connectionString = builder.Configuration
    .GetConnectionString("Hospedaje")
    ?? throw new InvalidOperationException(
        "No se encontro la cadena de conexion Hospedaje.");

builder.Services.AddDbContext<HospedajeDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUi(options =>
    {
        options.DocumentPath = "/openapi/v1.json";
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();