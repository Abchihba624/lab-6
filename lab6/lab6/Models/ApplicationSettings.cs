namespace lab6.Models;

public class ApplicationSettings
{
    public string ApplicationName { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public int MaxItemsPerPage { get; set; }
    public bool EnableSwagger { get; set; }
    public bool EnableDetailedErrors { get; set; }
    public int DatabaseTimeout { get; set; }
}