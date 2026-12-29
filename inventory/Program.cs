using Inventory.Infrastructure.Repositories;
using NLog;
using NLog.Web;
using Peliculas.Core.Services;
using System.Diagnostics;
using System.Text;
using ILogger = NLog.ILogger;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Inventory.Core.Interfaces.Services;
using Inventory.Core.Interfaces.Repository;
using Inventory.Core.Services;
using Inventory.Core.Interfaces.Gateway;
using Inventory.Infrastructure.Gateway;
using Inventory.Api.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

// Crear carpeta de logs si no existe
string logPath = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
if (!Directory.Exists(logPath))
{
    try
    {
        Directory.CreateDirectory(logPath);
        Console.WriteLine($"✅ Carpeta de logs creada: {logPath}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠️ No se pudo crear la carpeta de logs: {ex.Message}");
    }
}

var logger = NLogBuilder.ConfigureNLog("nlog.config").GetCurrentClassLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Add NLog to DI
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();

    // Add services to the container.
    builder.Services.AddControllers()
           .AddJsonOptions(options =>
           {

               options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
               options.JsonSerializerOptions.WriteIndented = true;
           });

    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            In = ParameterLocation.Header,
            Name = ApiKeyMiddleware.HeaderName,
            Description = "API Key requerida entre frontend y backend"
        });

        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Token JWT obtenido desde /Login/login"
        });

        options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("ApiKey", document)] = [],
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
    });

    // Configurar autenticación JWT
    var jwtKey = Environment.GetEnvironmentVariable("JWT_KEY")
        ?? builder.Configuration["Security:Jwt:Key"];
    var jwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER")
        ?? builder.Configuration["Security:Jwt:Issuer"]
        ?? "InventoryApi";
    var jwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")
        ?? builder.Configuration["Security:Jwt:Audience"]
        ?? "InventoryFront";

    if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
    {
        throw new InvalidOperationException("JWT_KEY (o Security:Jwt:Key) no está configurada o tiene menos de 32 bytes.");
    }

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtIssuer,
                ValidAudience = jwtAudience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                ClockSkew = TimeSpan.FromMinutes(1)
            };
        });

    builder.Services.AddAuthorization();

    // Registrar HttpClientFactory para APIs externas
    builder.Services.AddHttpClient();

    // Configurar CORS según el entorno
    builder.Services.AddCors(options =>
    {
        if (builder.Environment.IsDevelopment())
        {
            // Desarrollo: Permitir todo
            options.AddPolicy("AllowAll", policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        }
        else
        {
            // Producción: Solo Render y localhost
            options.AddPolicy("AllowAll", policy =>
            {
                policy.WithOrigins(
                    "https://films-app-2klz.onrender.com",
                    "https://films-app-2klz.onrender.com/",
                    "http://localhost:4351",
                    "http://localhost:3000")
                      .AllowAnyMethod()
                      .AllowAnyHeader()
                      .AllowCredentials();
            });
        }
    });


    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

    builder.Services.AddDbContext<DatabaseContext>(options =>
        options.UseNpgsql(connectionString));

    // Registrar servicios
    builder.Services.AddTransient<IFilmService, FilmService>();
    builder.Services.AddTransient<IFilmRepository, filmRepository>();
    builder.Services.AddTransient<IBookService, BookService>();
    builder.Services.AddTransient<IBookRepository, BookRepository>();
    builder.Services.AddTransient<IpersonService, personService>();
    builder.Services.AddTransient<IpersonRepository, personRepository>();
    builder.Services.AddTransient<ICountryService, countryService>();
    builder.Services.AddTransient<ICountryRepository, countryRepository>();
    builder.Services.AddTransient<IGenreService, genreService>();
    builder.Services.AddTransient<IGenreRepository, genreRepository>();
    builder.Services.AddTransient<ILoginService, loginService>();
    builder.Services.AddTransient<ILoginRepository, loginRepository>();
    builder.Services.AddTransient<IJwtService, JwtService>();

    // Registrar Gateway
    builder.Services.AddTransient<IimdbGateway, imdbGateway>();
    builder.Services.AddTransient<IOpenLibraryGateway, OpenLibraryGateway>();

    var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

    var app = builder.Build();

    var foldernamePublish = Directory.GetCurrentDirectory().Substring(Directory.GetCurrentDirectory().LastIndexOf('\\') + 1);

    // Swagger solo habilitado en Desarrollo (oculto en Producción)
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Inventory API V1");
            c.DefaultModelsExpandDepth(-1);
        });
    }

    // Usar CORS antes del middleware de API Key para permitir preflight OPTIONS
    app.UseCors("AllowAll");

    logger.Info($"═══════════════════════════════════════════════════════");
    logger.Info($"🚀 Aplicación iniciada: {foldernamePublish}");
    logger.Info($"📁 Carpeta de logs: {logPath}");
    logger.Info($"🌍 Entorno: {app.Environment.EnvironmentName}");
    if (app.Environment.IsDevelopment())
    {
        logger.Info($"🔗 Swagger: http://localhost:{port}/swagger/index.html");
    }
    logger.Info($"═══════════════════════════════════════════════════════");

    // Validar API Key entre front y back en todos los endpoints
    app.UseMiddleware<ApiKeyMiddleware>();

    // Middleware para capturar el JSON que llega al API (excepto login por seguridad)
    app.Use(async (context, next) =>
    {
        // Solo loguear si es un POST o PUT (donde hay JSON) y no es login
        if ((context.Request.Method == "POST" || context.Request.Method == "PUT") &&
            !context.Request.Path.StartsWithSegments("/login", StringComparison.OrdinalIgnoreCase))
        {
            context.Request.EnableBuffering();

            using (var reader = new StreamReader(context.Request.Body, System.Text.Encoding.UTF8, true, 1024, true))
            {
                var body = await reader.ReadToEndAsync();
                // Usamos el logger de NLog que ya tienes definido
                logger.Info($"📥 JSON RECIBIDO [{context.Request.Path}]: {body}");

                // Importante: Reiniciar el stream para que el Controller pueda leerlo
                context.Request.Body.Position = 0;
            }
        }
        await next();
    });

    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
    app.Run();
}
catch (Exception ex)
{
    logger.Error(ex, "❌ Se produjo un error durante la inicialización de la aplicación");
    throw;
}
finally
{
    NLog.LogManager.Shutdown();
}
