using Application.Interfaces;
using Domain.Entities;

namespace Infrastructure.Persistence.Repositories;

public sealed class PreviewImageRepository(ApplicationDbContext context) : IPreviewImageRepository
{
    public async Task AddAsync(PreviewImage image, CancellationToken cancellationToken = default)
    {
        await context.PreviewImages.AddAsync(image, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}