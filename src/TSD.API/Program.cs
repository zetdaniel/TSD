using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Serilog;
using TSD.API.Behaviors;
using TSD.Core.Data;
using TSD.Core.Interfaces;
using TSD.Core.Repositories;
using TSD.Core.Services;

var builder = WebApplication.CreateBuilder(args);

// ============================================
// Configuración de Serilog
// ============================================
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithEnvironmentName()
    .Enrich.WithThreadId()
    .WriteTo.Console(
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

builder.Host.UseSerilog();

// ============================================
// Configuración de servicios
// ============================================

// Obtener el proveedor de BD configurado (SQLite o PostgreSQL)
var databaseProvider = builder.Configuration.GetValue<string>("DatabaseProvider") ?? "SQLite";

// DbContext con soporte multi-proveedor
builder.Services.AddDbContext<TsdDbContext>(options =>
{
    if (databaseProvider.Equals("PostgreSQL", StringComparison.OrdinalIgnoreCase))
    {
        // Habilitar comportamiento legacy de timestamps para PostgreSQL
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        options.UseNpgsql(connectionString, npgsqlOptions =>
        {
            npgsqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorCodesToAdd: null);
            npgsqlOptions.MigrationsAssembly("TSD.API");
        });
        Log.Information("Usando proveedor de base de datos: PostgreSQL");
    }
    else
    {
        // SQLite - base de datos embebida (equivalente a H2 en Java)
        var connectionString = builder.Configuration.GetConnectionString("SqliteConnection") ?? "Data Source=tsd.db";
        options.UseSqlite(connectionString, sqliteOptions =>
        {
            sqliteOptions.MigrationsAssembly("TSD.API");
        });
        Log.Information("Usando proveedor de base de datos: SQLite ({ConnectionString})", connectionString);
    }
});

// ============================================
// MediatR + CQRS
// ============================================
builder.Services.AddMediatR(cfg => 
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

// Pipeline Behaviors para MediatR
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// FluentValidation - registrar todos los validadores del assembly
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

// Repository Pattern - Repositorios
builder.Services.AddScoped<IPersonaRepository, PersonaRepository>();
builder.Services.AddScoped<IFacturaRepository, FacturaRepository>();

// Servicios de negocio
// Directorio: Servicio de negocio para gestionar información de personas
builder.Services.AddScoped<IDirectorioService, DirectorioService>();
// Ventas: Servicio de negocio para gestionar información de facturación
builder.Services.AddScoped<IVentasService, VentasService>();

// Controllers (REST Services)
// DirectorioRestService: Componente que expone el servicio REST (relación 1:1 con Directorio)
// VentasRestService: Componente que expone el servicio REST (relación 0,1 con Ventas y FacturaRepository)
builder.Services.AddControllers();

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "TSD API",
        Version = "v1",
        Description = "API REST para gestión de personas y facturación - GE Technologies MX. Implementa CQRS con MediatR.",
        Contact = new()
        {
            Name = "GE Technologies MX",
            Email = "lruiz@getechnologiesmx.com"
        }
    });
});

// CORS para el cliente WPF
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Health checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<TsdDbContext>();

var app = builder.Build();

// ============================================
// Configuración del pipeline HTTP
// ============================================

// Serilog request logging
app.UseSerilogRequestLogging(options =>
{
    options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
});

// Swagger siempre habilitado para facilitar pruebas
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "TSD API v1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

// Endpoint raíz
app.MapGet("/", () => Results.Redirect("/swagger"));

// ============================================
// Inicialización de la base de datos
// ============================================
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<TsdDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    
    try
    {
        logger.LogInformation("Creando/verificando base de datos...");
        await dbContext.Database.EnsureCreatedAsync();
        logger.LogInformation("Base de datos lista");
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Error al aplicar migraciones, intentando crear base de datos...");
        await dbContext.Database.EnsureCreatedAsync();
        logger.LogInformation("Base de datos creada exitosamente");
    }
}

Log.Information("TSD API iniciada en {Urls}", string.Join(", ", app.Urls));

app.Run();
