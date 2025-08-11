using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// JWT için gizli anahtar (gerçek projede appsettings veya environment'dan alınmalı)
var key = "BuCokUzunVeGuvenliBirAnahtarMetni123456!";

// ✅ JWT Authentication servisini ekle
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
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
    };
});

// Add services to the container.
builder.Services.AddHttpClient();
builder.Services.AddControllers();

// ✅ CORS yapılandırması
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ✅ HTTPS yönlendirmesi
app.UseHttpsRedirection();

// ✅ CORS middleware
app.UseCors("AllowAll");

// ✅ Authentication middleware (Authorization'dan önce gelmeli!)
app.UseAuthentication();

app.UseSwagger();
app.UseSwaggerUI();


// ✅ Authorization middleware
app.UseAuthorization();

app.MapControllers();

app.Run();
