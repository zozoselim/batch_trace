using Microsoft.Extensions.Caching.Memory;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BatchTrace.API.Services;
using Microsoft.EntityFrameworkCore;
using BatchTrace.API.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi.Models;
using BatchTrace.API.Patterns.Observer;
using BatchTrace.API.Patterns.Strategy;
var builder = WebApplication.CreateBuilder(args);

// Configures the SQLite database connection.
builder.Services.AddDbContext<BatchTraceDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));


// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddMemoryCache();

// Allows the React frontend to communicate with the API.
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Register authentication services.
builder.Services.AddScoped<PasswordService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<AuthenticationService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<SupplierService>();
builder.Services.AddScoped<RawMaterialService>();
builder.Services.AddScoped<ProductionService>();
builder.Services.AddScoped<FinishedProductService>();
// Register the observer and quality inspection service.
builder.Services.AddScoped<NotificationObserver>();
builder.Services.AddScoped<QualityInspectionService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<ShipmentService>();
// Register both traceability strategies using the same interface.
builder.Services.AddScoped<ITraceabilityStrategy, ForwardTraceStrategy>();
builder.Services.AddScoped<ITraceabilityStrategy, BackwardTraceStrategy>();

// Register the service that selects and executes a strategy.
builder.Services.AddScoped<TraceabilityService>();
// Register the service responsible for generating QR codes.
builder.Services.AddScoped<QRCodeService>();
builder.Services.AddScoped<ComplaintService>();
builder.Services.AddScoped<CorrectionHistoryService>();
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT key is missing.");

// Configure JWT authentication.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey))
        };

    // Checks if the user's role has changed.
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {

// Checks if the token has been revoked.
var cache = context.HttpContext.RequestServices
    .GetRequiredService<IMemoryCache>();

var tokenId = context.Principal?
    .FindFirst(JwtRegisteredClaimNames.Jti)?.Value;

if (string.IsNullOrEmpty(tokenId) ||
    cache.TryGetValue("revoked_" + tokenId, out _))
{
    context.Fail("Token has been revoked or is invalid.");
    return;
}

            var db = context.HttpContext.RequestServices
                .GetRequiredService<BatchTraceDbContext>();

            var userId = context.Principal?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var role = context.Principal?
                .FindFirst(ClaimTypes.Role)?.Value;

            if (!int.TryParse(userId, out int id))
            {
                context.Fail("Invalid user.");
                return;
            }

            var user = await db.Users.FindAsync(id);

            if (user == null || user.Role != role)
            {
                context.Fail("User role has changed.");
                return;
            }

            // Reject older tokens even if the user's previous role was restored.
            var version = context.HttpContext.RequestServices
                .GetRequiredService<TokenService>().GetRoleVersion(id);
            if (version != null &&
                version != context.Principal?.FindFirst(TokenService.RoleVersionClaim)?.Value)
            {
                context.Fail("A new login is required after a role change.");
            }
        }
    };

    });

builder.Services.AddAuthorization();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    // Add JWT support to Swagger.
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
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
            Array.Empty<string>()
        }
    });
});


var app = builder.Build();
// Create the initial admin account.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<BatchTraceDbContext>();

    var passwordService = scope.ServiceProvider
        .GetRequiredService<PasswordService>();

    await DatabaseSeeder.SeedAdminAsync(
        context, passwordService, app.Configuration);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

// Apply the CORS policy before authentication and authorization.
app.UseCors("FrontendPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
