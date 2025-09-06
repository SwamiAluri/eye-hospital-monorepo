
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using Auth.Service.Data;
using Auth.Service.Models;
using Auth.Service.Services;

var builder = WebApplication.CreateBuilder(args);

// Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();
builder.Host.UseSerilog();

// Test log to confirm logging works after Serilog is configured
Log.Information("[SEED-TEST] Program.cs after Serilog configuration");

// Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();
builder.Host.UseSerilog();

// Test log to confirm logging works after Serilog is configured
Log.Information("[SEED-TEST] Program.cs after Serilog configuration");

// Configuration: prefer env vars or Key Vault in prod
var configuration = builder.Configuration;

// DB: Postgres
var conn = configuration.GetConnectionString("DefaultConnection") ?? "Host=postgres;Port=5432;Database=eh_auth;Username=eh_user;Password=eh_pass";
builder.Services.AddDbContext<AuthDbContext>(opts =>
    opts.UseNpgsql(conn));

// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(opts =>
{
    opts.Password.RequireNonAlphanumeric = false;
    opts.Password.RequireUppercase = false;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AuthDbContext>()
    .AddDefaultTokenProviders();

// JWT
var jwtSecret = configuration["JWT__Secret"] ?? "dev_secret_replace_in_prod_please"; // replace with KeyVault secret in prod
var key = Encoding.UTF8.GetBytes(jwtSecret);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "Bearer";
    options.DefaultChallengeScheme = "Bearer";
})
.AddJwtBearer("Bearer", options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = configuration["JWT__Issuer"] ?? "https://auth.local",
        ValidAudience = configuration["JWT__Audience"] ?? "eye-hospital-api",
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// DI: token service
builder.Services.AddScoped<ITokenService, JwtTokenService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// DB migrations, role, and admin user seeding on startup


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MigrateAndSeed();
app.Run();
