using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StudyApp.Application.Interfaces;
using StudyApp.Application.Services;
using StudyApp.Domain.Interfaces;
using StudyApp.Infrastructure.Data;
using StudyApp.Infrastructure.Repositories;
using StudyApp.Infrastructure.Security;

var builder = WebApplication.CreateBuilder(args);

// Bind to all interfaces so the API is reachable from Android devices and emulators on the network.
// Railway injects a PORT env var; fall back to ASPNETCORE_URLS, then default to port 5000.
var port = Environment.GetEnvironmentVariable("PORT");
var configuredUrls = builder.Configuration["ASPNETCORE_URLS"];
var requestedUrls = !string.IsNullOrWhiteSpace(port)
    ? $"http://0.0.0.0:{port}"
    : string.IsNullOrWhiteSpace(configuredUrls)
        ? "http://0.0.0.0:5000"
        : configuredUrls;
builder.WebHost.UseUrls(requestedUrls);

// Add services to the container.
builder.Services.AddControllers();

// Configure Swagger/OpenAPI with JWT Bearer Security Support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Study Companion Web API", Version = "v1" });
    
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter 'Bearer' followed by a space and then your JWT token.\n\nExample: \"Bearer eyJhbGciOi...\""
    });
    
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Configure CORS to allow access from any device (e.g., android emulators, local clients)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Setup Database Configuration (PostgreSQL default with a fallback to In-Memory for testing)
// Railway PostgreSQL plugin injects DATABASE_URL or ConnectionStrings__DefaultConnection in URI format.
var railwayDatabaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
var connectionString = !string.IsNullOrWhiteSpace(railwayDatabaseUrl)
    ? railwayDatabaseUrl
    : builder.Configuration.GetConnectionString("DefaultConnection")
      ?? "Host=localhost;Port=5432;Database=StudyCompanionDb;Username=postgres;Password=YourStrong!Passw0rd";

// Convert postgres:// or postgresql:// URI to Npgsql ADO.NET format
if (connectionString.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) ||
    connectionString.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
{
    try
    {
        var uri = new Uri(connectionString);
        var userInfo = uri.UserInfo.Split(':');
        var user = Uri.UnescapeDataString(userInfo[0]);
        var password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : "";
        var host = uri.Host;
        var dbPort = uri.Port > 0 ? uri.Port : 5432;
        var database = uri.AbsolutePath.TrimStart('/');
        connectionString = $"Host={host};Port={dbPort};Database={database};Username={user};Password={password};SSL Mode=Require;Trust Server Certificate=true";
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Failed to parse DATABASE_URL: {ex.Message}. Falling back to InMemory.");
    }
}

var forceInMemory = builder.Configuration.GetValue<bool>("UseInMemoryDatabase");
var isValidPostgres = connectionString.Contains("Host=", StringComparison.OrdinalIgnoreCase) ||
                      connectionString.Contains("Server=", StringComparison.OrdinalIgnoreCase);
var useInMemory = forceInMemory ||
                  builder.Environment.IsDevelopment() ||
                  !isValidPostgres ||
                  connectionString.Contains("localhost", StringComparison.OrdinalIgnoreCase) ||
                  connectionString.Contains("127.0.0.1", StringComparison.OrdinalIgnoreCase);

builder.Services.AddDbContext<StudyDbContext>(options =>
{
    if (useInMemory || connectionString.Contains("InMemory", StringComparison.OrdinalIgnoreCase))
    {
        options.UseInMemoryDatabase("StudyCompanionDb");
    }
    else
    {
        options.UseNpgsql(connectionString);
    }
});

// Register Core Repositories & Services (Clean Architecture Dependency Injection)
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IStudyService, StudyService>();

// Register Authentication, Password Hashing, and JWT Token Services
builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Configure JWT Bearer Authentication Middleware
var jwtSecret = builder.Configuration["JwtSettings:Secret"] ?? "SuperSecretKeyEnsureItsAtLeast32BytesLongForSecurityReasons!!";
var jwtIssuer = builder.Configuration["JwtSettings:Issuer"] ?? "StudyAppAPI";
var jwtAudience = builder.Configuration["JwtSettings:Audience"] ?? "StudyAppUsers";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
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
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
        ClockSkew = TimeSpan.Zero
    };
});

var app = builder.Build();

// Enable Swagger UI in development and testing
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Study Companion API v1");
    c.RoutePrefix = string.Empty; // Serve Swagger at the app root url
});

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Apply ORM migrations and seed initial study records on startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<StudyDbContext>();
        
        Console.WriteLine("Applying ORM migrations and seeding baseline content...");
        
        await StudyDbContextSeed.SeedAsync(context);
        
        Console.WriteLine("Database Ready with high-fidelity seed data!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred while seeding the database: {ex.Message}");
    }
}

app.Run();

public partial class Program
{
}
