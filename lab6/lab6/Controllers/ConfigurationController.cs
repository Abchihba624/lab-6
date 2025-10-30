using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using lab6.Models;

namespace lab6.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConfigurationController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly ApplicationSettings _appSettings;
    private readonly ExternalServiceSettings _externalServices;

    public ConfigurationController(
        IConfiguration configuration,
        IOptions<ApplicationSettings> appSettings,
        IOptions<ExternalServiceSettings> externalServices)
    {
        _configuration = configuration;
        _appSettings = appSettings.Value;
        _externalServices = externalServices.Value;
    }

    // GET: api/configuration/direct
    [HttpGet("direct")]
    public IActionResult GetDirectConfiguration()
    {
        // Прямое чтение из IConfiguration
        var appName = _configuration["ApplicationSettings:ApplicationName"];
        var maxItems = _configuration.GetValue<int>("ApplicationSettings:MaxItemsPerPage");
        var connectionString = _configuration.GetConnectionString("DefaultConnection");

        return Ok(new
        {
            ApplicationName = appName,
            MaxItemsPerPage = maxItems,
            ConnectionString = connectionString?.Substring(0, Math.Min(20, connectionString.Length)) + "...",
            Environment = _configuration.GetValue<string>("ASPNETCORE_ENVIRONMENT") ?? "Production"
        });
    }

    // GET: api/configuration/strongly-typed
    [HttpGet("strongly-typed")]
    public IActionResult GetStronglyTypedConfiguration()
    {
        // Использование строго типизированных настроек
        return Ok(new
        {
            Application = new
            {
                _appSettings.ApplicationName,
                _appSettings.Version,
                _appSettings.MaxItemsPerPage,
                _appSettings.EnableSwagger,
                _appSettings.EnableDetailedErrors,
                _appSettings.DatabaseTimeout
            },
            Services = new
            {
                WeatherApi = new
                {
                    _externalServices.WeatherApi.BaseUrl,
                    ApiKey = _externalServices.WeatherApi.ApiKey.Substring(0, 5) + "***",
                    _externalServices.WeatherApi.Timeout
                },
                PaymentGateway = new
                {
                    _externalServices.PaymentGateway.BaseUrl,
                    ApiKey = _externalServices.PaymentGateway.ApiKey.Substring(0, 5) + "***"
                }
            }
        });
    }

    // GET: api/configuration/all
    [HttpGet("all")]
    public IActionResult GetAllConfiguration()
    {
        // Получение всех настроек из определенной секции
        var appSettingsSection = _configuration.GetSection("ApplicationSettings");
        var externalServicesSection = _configuration.GetSection("ExternalServices");

        return Ok(new
        {
            ApplicationSettings = appSettingsSection.Get<ApplicationSettings>(),
            ExternalServices = externalServicesSection.Get<ExternalServiceSettings>(),
            ConnectionStrings = new
            {
                Default = _configuration.GetConnectionString("DefaultConnection"),
                Backup = _configuration.GetConnectionString("BackupConnection")
            }
        });
    }

    // GET: api/configuration/environment
    [HttpGet("environment")]
    public IActionResult GetEnvironmentInfo()
    {
        var environment = _configuration.GetValue<string>("ASPNETCORE_ENVIRONMENT") ?? "Production";

        return Ok(new
        {
            Environment = environment,
            IsDevelopment = environment == "Development",
            IsStaging = environment == "Staging",
            IsProduction = environment == "Production",
            MachineName = Environment.MachineName,
            OSVersion = Environment.OSVersion.VersionString
        });
    }

    [HttpGet("environment-variables")]
    public IActionResult GetEnvironmentVariables()
    {
        var customTimeout = _configuration.GetValue<int>("CUSTOM_DATABASE_TIMEOUT", 30);
        var customApiKey = _configuration.GetValue<string>("EXTERNAL_API_KEY", "default_key");

        return Ok(new
        {
            CustomDatabaseTimeout = customTimeout,
            CustomApiKey = customApiKey,
            AllEnvironmentVariables = Environment.GetEnvironmentVariables()
        });
    }
}