using Application.Interfaces;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public sealed class LoggingNotificationService(
    ILogger<LoggingNotificationService> logger) : INotificationService
{
    public Task NotifyAssetCreatedAsync(Asset asset, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Notification sent: 3D asset '{Title}' ({Id}) was created.", asset.Title, asset.Id.Value);
        return Task.CompletedTask;
    }
}