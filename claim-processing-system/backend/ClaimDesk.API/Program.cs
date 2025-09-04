using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Serilog;
using ClaimDesk.API.Data;
using ClaimDesk.API.Services;
using ClaimDesk.API.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/claimdesk-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddDbContext<ClaimDeskDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? 
        "Data Source=claimdesk.db"));

// Configure Authentication (force Local JWT for now)
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? "your-256-bit-secret-key-here-make-it-long-enough-for-security";
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secretKey))
    };
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = ctx =>
        {
            var hasAuth = ctx.Request.Headers.ContainsKey("Authorization");
            if (!hasAuth)
            {
                Log.Warning("JWT: Authorization header missing for {Path}", ctx.Request.Path);
            }
            return Task.CompletedTask;
        },
        OnTokenValidated = ctx =>
        {
            var sub = ctx.Principal?.FindFirst("UserId")?.Value ?? ctx.Principal?.Identity?.Name;
            Log.Information("JWT: Token validated for user {User}", sub ?? "<unknown>");
            return Task.CompletedTask;
        },
        OnAuthenticationFailed = ctx =>
        {
            Log.Error(ctx.Exception, "JWT: Authentication failed for {Path}", ctx.Request.Path);
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization(options =>
{
    var permissions = new[]
    {
        // Auth
        "auth.login", "auth.logout", "auth.profile.view", "auth.profile.edit",
        // RBAC
        "rbac.users.view", "rbac.users.create", "rbac.users.edit", "rbac.users.delete",
        "rbac.roles.view", "rbac.roles.create", "rbac.roles.edit", "rbac.roles.delete",
        // Logging
        "logging.audit.view", "logging.audit.export",
        // Notifications
        "notifications.send", "notifications.view", "notifications.manage",
        // Claims
        "claims.view", "claims.create", "claims.edit", "claims.delete", "claims.approve", "claims.assign"
    };

    foreach (var p in permissions)
    {
        options.AddPolicy(p, policy => policy.Requirements.Add(new PermissionRequirement(p)));
    }
});

builder.Services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler, PermissionAuthorizationHandler>();

// Register application services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

builder.Services.AddControllers();

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "ClaimDesk API", 
        Version = "v1",
        Description = "Claim Processing Management System API - SaaS Module Demonstration",
        Contact = new OpenApiContact
        {
            Name = "TechCorp Support",
            Email = "support@techcorp.com"
        }
    });

    // Add JWT Authentication to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "http://localhost:4201", "http://localhost:4202", "http://localhost:64669", "http://localhost:54734")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ClaimDesk API v1");
        c.RoutePrefix = string.Empty; // Serve Swagger UI at app's root
    });
}

// Disable HTTPS redirection in local dev to avoid token/header loss across redirects
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseCors("AllowAngularDev");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ClaimDeskDbContext>();
    try
    {
        context.Database.EnsureCreated();
        Log.Information("Database ensured/created successfully");

        // DEV FIX: ensure all seeded permissions are active (older seeds may omit IsActive)
        var inactivePerms = context.Permissions.Where(p => !p.IsActive).ToList();
        if (inactivePerms.Any())
        {
            inactivePerms.ForEach(p => p.IsActive = true);
            context.SaveChanges();
            Log.Information("Activated {Count} inactive permissions", inactivePerms.Count);
        }
    }
    catch (Exception ex)
    {
        Log.Error(ex, "An error occurred while ensuring database creation");
    }
}

Log.Information("ClaimDesk API starting up...");

app.Run();
