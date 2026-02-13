using Microsoft.Extensions.Logging;

var loggerFactory = LoggerFactory.Create(builder =>
{
    builder
    .AddSimpleConsole(options =>
    {
        options.TimestampFormat = "dd/MM/yyyy hh:mm:ss ";
        options.SingleLine = true;
    })
    .SetMinimumLevel(LogLevel.Trace);
});

var logger = loggerFactory.CreateLogger<Program>();

logger.LogTrace("Nivel trace");
logger.LogDebug("Nivel debug");
logger.LogInformation("Nivel información");
logger.LogWarning("Nivel advertencia");
logger.LogError("Nivel error");
logger.LogCritical("Nivel crítico");

logger.LogInformation("Iniciando la aplicación...");

int res = 5 + 10;

logger.LogInformation("El resultado de la suma es: {resultado}", res);

logger.LogInformation("Finalizando la aplicación...");

loggerFactory.Dispose();