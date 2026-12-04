using Application.Interfaces;
using Domain.Entities;
using Domain.Ids;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class AssetCategoryRepository(ApplicationDbContext context) : IAssetCategoryRepository
{
    public async Task<IReadOnlyList<AssetCategory>> GetByAssetIdAsync(
        AssetId assetId,
        CancellationToken cancellationToken = default)
    {
        return await context.AssetCategories
            .Where(ac => ac.AssetId == assetId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddRangeAsync(
        IEnumerable<AssetCategory> links,
        CancellationToken cancellationToken = default)
    {
        await context.AssetCategories.AddRangeAsync(links, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveRangeAsync(
        IEnumerable<AssetCategory> links,
        CancellationToken cancellationToken = default)
    {
        context.AssetCategories.RemoveRange(links);
        await context.SaveChangesAsync(cancellationToken);
    }
}