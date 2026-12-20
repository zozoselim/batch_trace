using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BatchTrace.API.Data;
using BatchTrace.API.Patterns.Observer;
using BatchTrace.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Configure the SQLite database connection.
builder.Services.AddDbContext<BatchTraceDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register API controllers.
builder.Services.AddControllers();
builder.Services.AddMemoryCache();

// Register authentication services.
builder.Services.AddScoped<PasswordService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<AuthenticationService>();
builder.Services.AddScoped<UserService>();

// Register the correction history service.
builder.Services.AddScoped<CorrectionHistoryService>();

// Register the supplier service.
builder.Services.AddScoped<SupplierService>();

// Register the raw material service.
builder.Services.AddScoped<RawMaterialService>();

// Register the production service.
builder.Services.AddScoped<ProductionService>();

// Register the finished product service.
builder.Services.AddScoped<FinishedProductService>();

// Register the observer and quality inspection services.
builder.Services.AddScoped<NotificationObserver>();
builder.Services.AddScoped<QualityInspectionService>();
builder.Services.AddScoped<NotificationService>();

// Register the customer service.
builder.Services.AddScoped<CustomerService>();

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
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                // Check if the token has been revoked.
                var cache = context.HttpContext.RequestServices.GetRequiredService<IMemoryCache>();
                var tokenId = context.Principal?.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;

                if (string.IsNullOrEmpty(tokenId) || cache.TryGetValue("revoked_" + tokenId, out _))
                {
                    context.Fail("Token has been revoked or is invalid.");
                    return;
                }

                // Check if the user's role has changed.
                var db = context.HttpContext.RequestServices.GetRequiredService<BatchTraceDbContext>();
                var userId = context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var role = context.Principal?.FindFirst(ClaimTypes.Role)?.Value;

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

// Configure Swagger for API documentation and testing.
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

// Allow the React frontend to communicate with the API.
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Create the initial admin account.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BatchTraceDbContext>();
    var passwordService = scope.ServiceProvider.GetRequiredService<PasswordService>();
    await DatabaseSeeder.SeedAdminAsync(context, passwordService, app.Configuration);
}

// Enable Swagger in the development environment.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("FrontendPolicy");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
