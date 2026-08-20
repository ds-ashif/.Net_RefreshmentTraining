using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using WorkflowService.Authentication;
using WorkflowService.Data;
using WorkflowService.Middleware;
using WorkflowService.Repositories.Interfaces;
using WorkflowService.Repositories.Implementations;
using WorkflowService.Services.Interfaces;
using WorkflowService.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

// ── 1. Database ───────────────────────────────────────────────────────────────
// WorkflowDB — owned exclusively by WorkflowService.
// MonolithAPI connects to its own separate ECommerceDB.
builder.Services.AddDbContext<WorkflowDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ── 2. JWT Configuration ──────────────────────────────────────────────────────
// Values must match MonolithAPI's JwtSettings exactly —
// WorkflowService validates tokens issued by MonolithAPI.
var jwtSettings = builder.Configuration
    .GetSection("JwtSettings")
    .Get<JwtSettings>()!;

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("JwtSettings"));

// ── 3. JWT Authentication ─────────────────────────────────────────────────────
// RequireHttpsMetadata = false lets Swagger work on both HTTP and HTTPS.
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
})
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

// ── 5. FluentValidation ───────────────────────────────────────────────────────
// Scans this assembly and registers all AbstractValidator<T> classes automatically.
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// ── 6. AutoMapper ─────────────────────────────────────────────────────────────
builder.Services.AddAutoMapper(typeof(Program));

// ── 7. Controllers ────────────────────────────────────────────────────────────
builder.Services.AddControllers();

// ── 8. Swagger ────────────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "WorkflowService API",
        Version     = "v1",
        Description = "Product Workflow Service — pricing, inventory, approval, publish, and status management."
    });

    // Explicit server list — Swagger UI dropdown to pick HTTP or HTTPS.
    options.AddServer(new OpenApiServer { Url = "https://localhost:7145", Description = "HTTPS" });
    options.AddServer(new OpenApiServer { Url = "http://localhost:5168",  Description = "HTTP"  });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name         = "Authorization",
        Type         = SecuritySchemeType.Http,
        Scheme       = "Bearer",
        BearerFormat = "JWT",
        In           = ParameterLocation.Header,
        Description  = "Enter your JWT token (without 'Bearer ' prefix)."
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

// ── 9. Repositories ───────────────────────────────────────────────────────────
builder.Services.AddScoped<IProductWorkflowRepository,         ProductWorkflowRepository>();
builder.Services.AddScoped<IProductPricingInventoryRepository, ProductPricingInventoryRepository>();
builder.Services.AddScoped<IWorkflowAuditRepository,           WorkflowAuditRepository>();

// ── 10. Services ──────────────────────────────────────────────────────────────
builder.Services.AddScoped<IProductWorkflowService, ProductWorkflowService>();

// ─────────────────────────────────────────────────────────────────────────────

var app = builder.Build();

// ── Middleware pipeline ───────────────────────────────────────────────────────
// Global exception handler must be first so it catches errors from all later middleware.
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Dev certificate is trusted — HTTPS redirection works cleanly on localhost.
app.UseHttpsRedirection();

// Authentication must be registered before Authorization.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
