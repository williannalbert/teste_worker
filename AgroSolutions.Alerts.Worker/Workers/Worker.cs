using AgroSolutions.Alerts.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AgroSolutions.Alerts.Worker.Workers;

public class Worker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<Worker> _logger;

    public Worker(IServiceProvider serviceProvider, ILogger<Worker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("AgroSmart Worker iniciado às: {time}", DateTimeOffset.Now);

        var mensagensDeTeste = ObterMensagensDeTeste();

        foreach (var jsonMessage in mensagensDeTeste)
        {
            if (stoppingToken.IsCancellationRequested) break;

            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var processor = scope.ServiceProvider.GetRequiredService<TelemetryProcessingService>();

                    _logger.LogInformation(">>> Recebendo nova mensagem...");

                    await processor.ProcessMessageAsync(jsonMessage);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar mensagem.");
            }

            await Task.Delay(2000, stoppingToken);
        }

        _logger.LogInformation("Simulação finalizada.");
    }

    private List<string> ObterMensagensDeTeste()
    {
        var deviceSolo = "sensor_setor_A1";

        return new List<string>
        {
            // 1. Leitura Normal (Umidade 45%)
            $$"""
            { "device_id": "{{deviceSolo}}", "timestamp": "2026-01-24T10:00:00Z", "soil_moisture_percent": 45.0 }
            """,

            // 2. Começa a Secar (25%)
            $$"""
            { "device_id": "{{deviceSolo}}", "timestamp": "2026-01-24T11:00:00Z", "soil_moisture_percent": 25.0 }
            """,

            // 3. Continua Seco (20%)
            $$"""
            { "device_id": "{{deviceSolo}}", "timestamp": "2026-01-24T12:00:00Z", "soil_moisture_percent": 20.0 }
            """,

            // 4. Crítico (15%) -> A média das últimas 3 (25, 20, 15) é 20%. 
            // 20% < 30%, ENTÃO TEM QUE GERAR ALERTA DE SECA AQUI!
            $$"""
            { "device_id": "{{deviceSolo}}", "timestamp": "2026-01-24T13:00:00Z", "soil_moisture_percent": 15.0 }
            """,

            // 5. Estação Meteorológica - Chuva Forte
            """
            {
              "station_id": "meteo_fazenda_sul",
              "timestamp": "2026-01-24T14:00:00Z",
              "temp_celsius": 28.5,
              "humidity_percent": 62,
              "rain_mm_last_hour": 60.0 
            }
            """
        };
    }
}