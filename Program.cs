using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProjectManagementAPI.Data;
using ProjectManagementAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure JWT authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var key = Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]);
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

builder.Services.AddAuthorization();

// Configure EF Core with SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build(); // ✅ BUILD THE APP BEFORE USING SCOPE

// Seed default users
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate(); // Optional: apply migrations

    if (!db.Users.Any())
    {
        db.Users.AddRange(new[]
        {
            new User { Id = Guid.NewGuid(), Username = "Admin", Email = "admin@test.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"), Role = UserRole.Admin, CreatedAt = DateTime.UtcNow },
            new User { Id = Guid.NewGuid(), Username = "PM", Email = "pm@test.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("PM123!"), Role = UserRole.ProjectManager, CreatedAt = DateTime.UtcNow },
            new User { Id = Guid.NewGuid(), Username = "Dev", Email = "dev@test.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Dev123!"), Role = UserRole.Developer, CreatedAt = DateTime.UtcNow }
        });
        db.SaveChanges();
    }
}

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication(); // ✅ Add this before Authorization
app.UseAuthorization();

app.MapControllers();

app.Run();
