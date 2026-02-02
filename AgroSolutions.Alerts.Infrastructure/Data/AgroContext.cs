using AgroSolutions.Alerts.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgroSolutions.Alerts.Infrastructure.Data;

public class AgroContext : DbContext
{
    public AgroContext(DbContextOptions<AgroContext> options) : base(options) { }

    public DbSet<TelemetryData> Telemetries { get; set; }
    public DbSet<Alert> Alerts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TelemetryData>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => new { e.DeviceId, e.Timestamp });
        });

        modelBuilder.Entity<Alert>(entity =>
        {
            entity.HasKey(e => e.Id);
        });
    }
}

public class TelemetryData
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string DeviceId { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public double? SoilMoisture { get; set; }
    public double? Temperature { get; set; }
    public double? Humidity { get; set; }
    public double? RainVolume { get; set; }
}