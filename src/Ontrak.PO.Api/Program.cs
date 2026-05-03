using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Ontrak.PO.Application.Interfaces;
using Ontrak.PO.Persistence;
using Ontrak.PO.Persistence.Repositories;
using Ontrak.PO.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// ─── EF Core + Persistence ──────────────────────────────────────
builder.Services.AddPersistence(builder.Configuration);

// ─── Repositories (DI) ──────────────────────────────────────────
builder.Services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();
builder.Services.AddScoped<IPurchaseOrderDetailRepository, PurchaseOrderDetailRepository>();
builder.Services.AddScoped<ISerialProductRepository, SerialProductRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<ITaxRecordRepository, TaxRecordRepository>();
builder.Services.AddScoped<IProformaInvoiceRepository, ProformaInvoiceRepository>();
builder.Services.AddScoped<IInvoiceRecordRepository, InvoiceRecordRepository>();
builder.Services.AddScoped<IFlightBatchRepository, FlightBatchRepository>();
builder.Services.AddScoped<ICustomsDeclarationRepository, CustomsDeclarationRepository>();
builder.Services.AddScoped<ITrackingRecordRepository, TrackingRecordRepository>();
builder.Services.AddScoped<IDepositRepository, DepositRepository>();
builder.Services.AddScoped<IPackingListRepository, PackingListRepository>();
builder.Services.AddScoped<IUserProfileRepository, UserProfileRepository>();
builder.Services.AddScoped<IAppRoleRepository, AppRoleRepository>();

// ─── Google Chat Notification Service ───────────────────────────
builder.Services.AddHttpClient("GoogleChat", client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});
builder.Services.AddScoped<IGoogleChatService, GoogleChatService>();

// ─── JWT Authentication ─────────────────────────────────────────
var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("JWT Secret not configured");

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
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
    };
});

builder.Services.AddAuthorization();

// ─── CORS ────────────────────────────────────────────────────────
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:3000"];

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

// ─── Controllers + Swagger ──────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Ontrak PO API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new()
    {
        Description = "JWT Authorization header. Example: \"Bearer {token}\"",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    options.AddSecurityRequirement(new()
    {
        {
            new()
            {
                Reference = new() { Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// ─── Health Checks ──────────────────────────────────────────────
builder.Services.AddHealthChecks()
    .AddDbContextCheck<OntrakPODbContext>();

var app = builder.Build();

// ─── Middleware Pipeline ────────────────────────────────────────
app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Ontrak PO API v1"));

app.UseStaticFiles(new StaticFileOptions
{
    ServeUnknownFileTypes = true,
    DefaultContentType = "image/png"
});
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

// ─── Auto-migrate + Seed on startup ─────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var db = scope.ServiceProvider.GetRequiredService<OntrakPODbContext>();

    try
    {
        logger.LogInformation("Applying database migrations...");
        db.Database.Migrate();
        logger.LogInformation("Migrations applied successfully.");
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Migration failed — attempting EnsureCreated fallback...");
        try
        {
            db.Database.EnsureCreated();
            logger.LogInformation("Database created via EnsureCreated.");
        }
        catch (Exception innerEx)
        {
            logger.LogError(innerEx, "Database initialization failed. Ensure the SQL Server is accessible and has sufficient disk space.");
        }
    }

    // Seed admin user if no users exist
    try
    {
        if (!db.UserProfiles.Any())
        {
            var adminRole = db.AppRoles.FirstOrDefault(r => r.RoleCode == "ADMIN");
            if (adminRole == null)
            {
                adminRole = new Ontrak.PO.Domain.Entities.AppRole
                {
                    RoleCode = "ADMIN",
                    RoleName = "System Administrator"
                };
                db.AppRoles.Add(adminRole);
                db.SaveChanges();
            }

            db.UserProfiles.Add(new Ontrak.PO.Domain.Entities.UserProfile
            {
                Username = "admin",
                Email = "admin@ontrak.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                FullName = "System Administrator",
                AppRoleId = adminRole.Id,
                Status = "active"
            });
            db.SaveChanges();
            logger.LogInformation("Admin user seeded: admin / Admin@123");
        }
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Seed data skipped (database may not be available).");
    }
}

app.Run();
