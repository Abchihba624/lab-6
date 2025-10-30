using lab6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Добавление сервисов
builder.Services.AddControllers();

// Регистрация конфигурационных классов
builder.Services.Configure<ApplicationSettings>(
    builder.Configuration.GetSection("ApplicationSettings"));

builder.Services.Configure<ExternalServiceSettings>(
    builder.Configuration.GetSection("ExternalServices"));

// Регистрация сервиса для доступа к конфигурации
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

var app = builder.Build();

// Настройка конвейера HTTP запросов
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

