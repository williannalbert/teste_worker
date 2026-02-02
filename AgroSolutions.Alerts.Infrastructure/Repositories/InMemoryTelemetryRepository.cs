using AgroSolutions.Alerts.Domain.Entities;
using AgroSolutions.Alerts.Domain.Interfaces;
using AgroSolutions.Alerts.Domain.ValueObjects;
using AgroSolutions.Alerts.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgroSolutions.Alerts.Infrastructure.Repositories;

public class InMemoryTelemetryRepository : ITelemetryRepository
{
    private readonly AgroContext _context;

    public InMemoryTelemetryRepository(AgroContext context)
    {
        _context = context;
    }

    public async Task SaveReadingAsync(TelemetryReading reading)
    {
        var data = new TelemetryData
        {
            DeviceId = reading.DeviceId,
            Timestamp = reading.Timestamp.ToUniversalTime(), 
            SoilMoisture = reading.SoilMoisture,
            Temperature = reading.Temperature,
            Humidity = reading.Humidity,
            RainVolume = reading.RainVolume
        };

        _context.Telemetries.Add(data);
        await _context.SaveChangesAsync();
    }

    public async Task SaveAlertAsync(Alert alert)
    {
        _context.Alerts.Add(alert);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> HasHealthyMoistureInPeriodAsync(string deviceId, int hours)
    {
        var cutoff = DateTime.UtcNow.AddHours(-hours);

        return await _context.Telemetries
            .Where(t => t.DeviceId == deviceId && t.Timestamp >= cutoff)
            .AnyAsync(t => t.SoilMoisture >= 30.0);
    }

    public async Task<IEnumerable<TelemetryReading>> GetHistoryAsync(string deviceId, int count)
    {
        var data = await _context.Telemetries
           .Where(t => t.DeviceId == deviceId)
           .OrderByDescending(t => t.Timestamp)
           .Take(count)
           .ToListAsync();

        return data.Select(d => new TelemetryReading(
            d.DeviceId, d.Timestamp, d.SoilMoisture, d.Temperature, d.Humidity, d.RainVolume
        ));
    }
}