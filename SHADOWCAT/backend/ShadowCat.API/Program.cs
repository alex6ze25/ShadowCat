using Microsoft.EntityFrameworkCore;
using ShadowCat.Data.Context;
using AutoMapper;
using ShadowCat.Core.Interfaces.Services;
using ShadowCat.Data.UnitOfWork;
using ShadowCat.Data.Repositories;
using ShadowCat.Business.Services;
using ShadowCat.Business.Helpers;
using ShadowCat.Core.Mappings;
using Microsoft.Extensions.DependencyInjection;
using ShadowCat.Core.Interfaces.Repositories;
using ShadowCat.Core.Configuration;


var builder = WebApplication.CreateBuilder(args);



// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "ShadowCat API",
        Version = "v1",
        Description = "API sécurisée pour la messagerie instantanée avec chiffrement de bout en bout"
    });
});

// ========== CONFIGURATION DE LA BASE DE DONNÉES ==========
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("ShadowCat.API")));

// Injection explicite de chaque repository
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPreKeyBundleRepository, PreKeyBundleRepository>();
builder.Services.AddScoped<IOneTimePreKeyRepository, OneTimePreKeyRepository>();

// ========== INJECTION DES DÉPENDANCES - UNIT OF WORK ==========
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ========== INJECTION DES DÉPENDANCES - SERVICES ==========
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPreKeyBundleService, PreKeyBundleService>();
builder.Services.AddScoped<IOneTimePreKeyService, OneTimePreKeyService>();
builder.Services.AddScoped<ICryptoService, CryptoService>();

// ========== CONFIGURATION AUTOMAPPER ==========
builder.Services.AddAutoMapper(
    typeof(Program).Assembly,
    typeof(UserMapping).Assembly);

// ========== CORS (pour le frontend React) ==========
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevelopmentPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:3000", "http://localhost:5173")
            .AllowAnyMethod()       
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

// ========== HEALTH CHECKS ==========
builder.Services.AddHealthChecks();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("DevelopmentPolicy");
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// ========== HEALTH CHECK ENDPOINT ==========
app.MapHealthChecks("/health");

app.Run();