using Microsoft.AspNetCore.SignalR;
using System.Text.Json;
using DotnetTelemetrySchema;
using serial_interceptor;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();
builder.Services.AddHostedService<MessagePublisher>();

var app = builder.Build();

app.MapHub<PublisherHub>("/events");

app.Run("http://localhost:5001");

public sealed class PublisherHub : Hub
{
}

public sealed record Message(string Text);

public sealed class MessagePublisher(
    IHubContext<PublisherHub> hub,
    ILogger<MessagePublisher> logger)
    : BackgroundService
{
    private const bool SIM = true;
    
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {

        if (SIM)
        {
            List<TelemetryDataPoint> telemetryDataPoints =
                PointSimulator.getTelemetryDataPoints(1000);

            List<SystemTelemetryDataPoint> systemTelemetryDataPoints =
                PointSimulator.getSystemDataTelemetryPoints(telemetryDataPoints);

            logger.LogInformation("Finished creating data");

            while (!stoppingToken.IsCancellationRequested)
            {
                foreach (SystemTelemetryDataPoint point in systemTelemetryDataPoints)
                {
                    transmitData(point, stoppingToken);

                    await Task.Delay(100, stoppingToken);
                }
            }
        }
    }
    
    private async Task transmitData(SystemTelemetryDataPoint point, CancellationToken stoppingToken)
    {
        var message = new Message(
            JsonSerializer.Serialize(point));

        await hub.Clients.All.SendAsync(
            "MessagePublished",
            message,
            stoppingToken);

        logger.LogInformation(
            "Published: {Text}",
            message.Text);
    }
}