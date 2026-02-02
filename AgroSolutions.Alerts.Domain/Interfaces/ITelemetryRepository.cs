using AgroSolutions.Alerts.Domain.Entities;
using AgroSolutions.Alerts.Domain.ValueObjects;

namespace AgroSolutions.Alerts.Domain.Interfaces;

public interface ITelemetryRepository
{    Task SaveReadingAsync(TelemetryReading reading);
    Task<bool> HasHealthyMoistureInPeriodAsync(string deviceId, int hours);
    Task SaveAlertAsync(Alert alert);
}