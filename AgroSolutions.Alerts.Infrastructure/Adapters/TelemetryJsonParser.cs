using AgroSolutions.Alerts.Application.Interfaces;
using AgroSolutions.Alerts.Domain.ValueObjects;
using System.Text.Json.Nodes;

namespace AgroSolutions.Alerts.Infrastructure.Adapters;

public class TelemetryJsonParser : ITelemetryParser
{
    public TelemetryReading Parse(string rawPayload)
    {
        var node = JsonNode.Parse(rawPayload);
        if (node == null) throw new ArgumentException("JSON inválido");

        if (node["soil_moisture_percent"] != null)
        {
            return new TelemetryReading(
                DeviceId: node["device_id"]?.ToString() ?? "Unknown",
                Timestamp: node["timestamp"]?.GetValue<DateTime>() ?? DateTime.UtcNow,
                SoilMoisture: node["soil_moisture_percent"]?.GetValue<double>(),
                Temperature: null, // Esse sensor não mede temperatura do ar
                Humidity: null,
                RainVolume: null
            );
        }

        if (node["station_id"] != null)
        {
            return new TelemetryReading(
                DeviceId: node["station_id"]?.ToString() ?? "Unknown",
                Timestamp: node["timestamp"]?.GetValue<DateTime>() ?? DateTime.UtcNow,
                SoilMoisture: null,
                Temperature: node["temp_celsius"]?.GetValue<double>(),
                Humidity: node["humidity_percent"]?.GetValue<double>(),
                RainVolume: node["rain_mm_last_hour"]?.GetValue<double>()
            );
        }

        throw new NotSupportedException($"Formato de sensor desconhecido: {rawPayload}");
    }
}