using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using lab6.Models;

namespace lab6.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnvironmentController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly ApplicationSettings _appSettings;
    private readonly IWebHostEnvironment _environment;

    public EnvironmentController(
        IConfiguration configuration,
        IOptions<ApplicationSettings> appSettings,
        IWebHostEnvironment environment)
    {
        _configuration = configuration;
        _appSettings = appSettings.Value;
        _environment = environment;
    }

    // GET: api/environment/settings
    [HttpGet("settings")]
    public IActionResult GetEnvironmentSpecificSettings()
    {
        var currentEnvironment = _environment.EnvironmentName;

        return Ok(new
        {
            CurrentEnvironment = currentEnvironment,
            Settings = new
            {
                ApplicationName = _appSettings.ApplicationName,
                MaxItemsPerPage = _appSettings.MaxItemsPerPage,
                EnableSwagger = _appSettings.EnableSwagger,
                EnableDetailedErrors = _appSettings.EnableDetailedErrors,
                DatabaseTimeout = _appSettings.DatabaseTimeout
            },
            Features = new
            {
                IsDevelopment = _environment.IsDevelopment(),
                IsStaging = _environment.IsStaging(),
                IsProduction = _environment.IsProduction(),
                ContentRootPath = _environment.ContentRootPath,
                WebRootPath = _environment.WebRootPath
            }
        });
    }

    // GET: api/environment/test-errors
    [HttpGet("test-errors")]
    public IActionResult TestErrorHandling()
    {
        if (_appSettings.EnableDetailedErrors)
        {
            try
            {
                // Имитация ошибки для демонстрации детализированных ошибок
                throw new InvalidOperationException("Это тестовая ошибка для демонстрации настроек");
            }
            catch (Exception ex)
            {
                return Problem(
                    detail: _appSettings.EnableDetailedErrors ? ex.ToString() : "Произошла ошибка",
                    title: "Тест ошибки",
                    statusCode: 500);
            }
        }

        return Ok(new { message = "Детализированные ошибки отключены" });
    }
}