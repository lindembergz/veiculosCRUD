namespace VeiculoApi.WebApi.Configuration;

/// <summary>
/// Interface tipada para centralizar configurações da aplicação
/// </summary>
public interface IAppSettings
{
    string ApplicationName { get; }
    string Environment { get; }
    DatabaseSettings Database { get; }
    LoggingSettings Logging { get; }
    SwaggerSettings Swagger { get; }
}

public class DatabaseSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = "VeiculoDb";
    public bool UseInMemory { get; set; } = true;
}

public class LoggingSettings
{
    public string MinimumLevel { get; set; } = "Information";
    public string FilePath { get; set; } = "logs/veiculo-api-.log";
    public bool EnableConsole { get; set; } = true;
    public bool EnableFile { get; set; } = true;
}

public class SwaggerSettings
{
    public bool Enabled { get; set; } = true;
    public string Title { get; set; } = "Veículo API";
    public string Version { get; set; } = "v1";
    public string Description { get; set; } = "API REST para cadastro e consulta de veículos";
}
