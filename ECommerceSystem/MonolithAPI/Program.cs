using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MonolithAPI.Authentication;
using MonolithAPI.Data;
using MonolithAPI.Middleware;
using MonolithAPI.Models.DTOs.Authentication;
using MonolithAPI.Repositories.Implementations;
using MonolithAPI.Repositories.Interfaces;
using MonolithAPI.Services.Implementations;
using MonolithAPI.Services.Interfaces;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ── 1. Database ───────────────────────────────────────────────────────────────
// ECommerceDB — owned exclusively by MonolithAPI.
// WorkflowService connects to its own separate WorkflowDB.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── 2. JWT Configuration ──────────────────────────────────────────────────────
builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("JwtSettings"));

var jwtSettings = builder.Configuration
    .GetSection("JwtSettings")
    .Get<JwtSettings>()!;

// ── 3. JWT Authentication ─────────────────────────────────────────────────────
// RequireHttpsMetadata = false lets Swagger testing work on both HTTP and HTTPS.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = jwtSettings.Issuer,
            ValidAudience            = jwtSettings.Audience,
            IssuerSigningKey         = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.SecretKey))
        };
    });

// ── 4. Authorization ──────────────────────────────────────────────────────────
builder.Services.AddAuthorization();

// ── 5. Repositories ───────────────────────────────────────────────────────────
builder.Services.AddScoped<IUserRepository,      UserRepository>();
builder.Services.AddScoped<ICategoryRepository,  CategoryRepository>();
builder.Services.AddScoped<IProductRepository,   ProductRepository>();
builder.Services.AddScoped<IReportingRepository, ReportingRepository>();

// ── 6. Services ───────────────────────────────────────────────────────────────
builder.Services.AddScoped<IAuthService,      AuthService>();
builder.Services.AddScoped<ICategoryService,  CategoryService>();
builder.Services.AddScoped<IProductService,   ProductService>();
builder.Services.AddScoped<IReportingService, ReportingService>();
builder.Services.AddScoped<PasswordHasher>();
builder.Services.AddScoped<IJwtService, JwtService>();

// ── 7. WorkflowService HTTP Client ────────────────────────────────────────────
// Typed HttpClient for calling WorkflowService.
// DI manages the HttpClient lifecycle — avoids socket exhaustion from manual instantiation.
var workflowBaseUrl = builder.Configuration["WorkflowService:BaseUrl"]!;
builder.Services.AddHttpClient<IWorkflowServiceClient, WorkflowServiceClient>(client =>
{
    client.BaseAddress = new Uri(workflowBaseUrl.TrimEnd('/') + "/");
    client.Timeout     = TimeSpan.FromSeconds(10);
});

// ── 8. Controllers & Validation ───────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

// ── 9. Swagger ────────────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "MonolithAPI",
        Version     = "v1",
        Description = "ECommerce Monolith — Authentication, Catalog, and Reporting."
    });

    // Explicit server list — Swagger UI shows a dropdown to pick HTTP or HTTPS.
    options.AddServer(new OpenApiServer { Url = "https://localhost:7118", Description = "HTTPS" });
    options.AddServer(new OpenApiServer { Url = "http://localhost:5202",  Description = "HTTP"  });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name        = "Authorization",
        Type        = SecuritySchemeType.Http,
        Scheme      = "Bearer",
        BearerFormat = "JWT",
        In          = ParameterLocation.Header,
        Description = "Enter your JWT token (without 'Bearer ' prefix)."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id   = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ─────────────────────────────────────────────────────────────────────────────

var app = builder.Build();

// ── Seed roles on startup ─────────────────────────────────────────────────────
// Creates Admin, ProductManager, ContentExecutive roles if they don't exist yet.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    SeedData.SeedRoles(context);
}

// ── Middleware pipeline ───────────────────────────────────────────────────────
// Order matters — Swagger first, then HTTPS redirect, then auth, then controllers.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Global exception handler — converts unhandled exceptions to JSON error responses.
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Authentication must be registered before Authorization.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
