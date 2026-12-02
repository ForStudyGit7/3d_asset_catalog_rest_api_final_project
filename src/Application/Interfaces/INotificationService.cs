using Domain.Entities;

namespace Application.Interfaces;

public interface INotificationService
{
    Task NotifyAssetCreatedAsync(Asset asset, CancellationToken cancellationToken = default);
}