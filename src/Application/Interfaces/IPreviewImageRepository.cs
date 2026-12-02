using Domain.Entities;

namespace Application.Interfaces;

public interface IPreviewImageRepository
{
    Task AddAsync(PreviewImage image, CancellationToken cancellationToken = default);
}