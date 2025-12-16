using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Serilog;
using VeiculoApi.Application.Behaviors;
using VeiculoApi.Application.Handlers;
using VeiculoApi.Application.Mappings;
using VeiculoApi.Application.Validators;
using VeiculoApi.Domain.Interfaces;
using VeiculoApi.Infra.Context;
using VeiculoApi.Infra.Repository;
using VeiculoApi.WebApi.Configuration;
using VeiculoApi.WebApi.Middleware;

// Configure Serilog from appsettings.json
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .AddJsonFile("appsettings.json")
        .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", optional: true)
        .Build())
    .CreateLogger();

try
{
    Log.Information("Iniciando VeiculoApi...");

    var builder = WebApplication.CreateBuilder(args);

    // Use Serilog
    builder.Host.UseSerilog();

    // Bind and register IAppSettings
    var appSettings = new AppSettings();
    builder.Configuration.GetSection("AppSettings").Bind(appSettings);
    builder.Services.AddSingleton<IAppSettings>(appSettings);

    // Add controllers
    builder.Services.AddControllers();

    // Configure Swagger/OpenAPI
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc(appSettings.Swagger.Version, new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = appSettings.Swagger.Title,
            Version = appSettings.Swagger.Version,
            Description = appSettings.Swagger.Description
        });
    });

    // Configure DbContext with InMemory provider
    builder.Services.AddDbContext<VeiculoDbContext>(options =>
        options.UseInMemoryDatabase(appSettings.Database.DatabaseName));


    // Register AutoMapper
    builder.Services.AddAutoMapper(typeof(VeiculoMappingProfile).Assembly);

    // Register MediatR and handlers
    builder.Services.AddMediatR(cfg => 
        cfg.RegisterServicesFromAssembly(typeof(AdicionarVeiculoHandler).Assembly));

    // Register FluentValidation validators
    builder.Services.AddValidatorsFromAssemblyContaining<AdicionarVeiculoCommandValidator>();

    // Register validation pipeline behavior
    builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidacaoBehavior<,>));

    // Register repository
    builder.Services.AddScoped<IVeiculoRepository, VeiculoRepository>();

    var app = builder.Build();

    // Middleware de exceções deve ser o primeiro no pipeline
    app.UseExceptionHandling();

    // Add Serilog request logging
    app.UseSerilogRequestLogging();

    // Configure the HTTP request pipeline
    if (app.Environment.IsDevelopment() || appSettings.Swagger.Enabled)
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint($"/swagger/{appSettings.Swagger.Version}/swagger.json", $"{appSettings.Swagger.Title} {appSettings.Swagger.Version}");
        });
    }

    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    Log.Information("VeiculoApi iniciada com sucesso");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Aplicação falhou ao iniciar");
}
finally
{
    Log.CloseAndFlush();
}
