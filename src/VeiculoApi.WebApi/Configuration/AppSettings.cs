namespace VeiculoApi.WebApi.Configuration;

/// <summary>
/// Implementação tipada das configurações da aplicação
/// </summary>
public class AppSettings : IAppSettings
{
    public string ApplicationName { get; set; } = "VeiculoApi";
    public string Environment { get; set; } = "Development";
    public DatabaseSettings Database { get; set; } = new();
    public LoggingSettings Logging { get; set; } = new();
    public SwaggerSettings Swagger { get; set; } = new();
}
