using Microsoft.EntityFrameworkCore;
using ProductoAPI.Application.Commands;
using ProductoAPI.Application.Validators;
using ProductoAPI.Application.Behaviors;
using ProductoAPI.Domain.Repositories;
using ProductoAPI.Infrastructure.Data;
using ProductoAPI.Infrastructure.Repositories;
using System.Reflection;
using FluentValidation;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Producto API",
        Version = "v1",
        Description = "API RESTful para gestión de productos con arquitectura limpia, CQRS y patrón repositorio. " +
                      "Esta API permite realizar operaciones CRUD (Crear, Leer, Actualizar, Eliminar) sobre productos.",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Producto API",
            Email = "support@productoapi.com"
        },
        License = new Microsoft.OpenApi.Models.OpenApiLicense
        {
            Name = "MIT",
            Url = new Uri("https://opensource.org/licenses/MIT")
        }
    });
    
    // Incluir comentarios XML si están disponibles
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
    
    // Configurar esquemas para mejor documentación
    c.CustomSchemaIds(type => type.FullName);
});

// Database Configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Repository Pattern
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductoCommandValidator>();

// MediatR for CQRS
builder.Services.AddMediatR(cfg => 
{
    cfg.RegisterServicesFromAssembly(typeof(CreateProductoCommand).Assembly);
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
// Swagger siempre disponible (debe ir antes de otros middlewares)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Producto API V1");
    c.RoutePrefix = "swagger"; // Swagger UI en /swagger
    c.DisplayRequestDuration();
    c.EnableDeepLinking();
    c.EnableFilter();
    c.ShowExtensions();
    c.EnableValidator();
    c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
});

app.UseHttpsRedirection();

app.UseAuthorization();

// Global Exception Handler Middleware (debe ir después de UseAuthorization pero antes de MapControllers)
app.UseMiddleware<ProductoAPI.API.Middleware.ExceptionHandlingMiddleware>();

app.MapControllers();

// Ensure database is created (Entity Framework Core creará las tablas automáticamente)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    
    try
    {
        // Verificar si la tabla existe
        var canConnect = await dbContext.Database.CanConnectAsync();
        if (canConnect)
        {
            // Intentar crear la tabla si no existe
            var created = await dbContext.Database.EnsureCreatedAsync();
            if (created)
            {
                logger.LogInformation("✓ Tabla 'Productos' creada exitosamente");
            }
            else
            {
                // Verificar si la tabla realmente existe
                try
                {
                    var count = await dbContext.Productos.CountAsync();
                    logger.LogInformation("✓ Tabla 'Productos' existe ({Count} registros)", count);
                }
                catch
                {
                    // Si no puede contar, la tabla no existe, crearla manualmente
                    logger.LogWarning("La tabla 'Productos' no existe. Creándola...");
                }
            }
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error al inicializar la base de datos: {Message}", ex.Message);
    }
}

app.Run();

