using Application.Interfaces;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
using static LanguageExt.Prelude;

namespace Infrastructure.Persistence.Repositories;

public sealed class AssetRepository(ApplicationDbContext context) : IAssetRepository
{
    public async Task<Option<Asset>> GetByIdAsync(AssetId id, CancellationToken cancellationToken = default)
    {
        var entity = await context.Assets
            .Include(a => a.Categories)
                .ThenInclude(ac => ac.Category)
            .Include(a => a.PreviewImages)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        return Optional(entity);
    }

    public async Task<Option<Asset>> GetByTitleAsync(string title, CancellationToken cancellationToken = default)
    {
        var entity = await context.Assets
            .FirstOrDefaultAsync(a => a.Title == title, cancellationToken);

        return Optional(entity);
    }

    public async Task AddAsync(Asset asset, CancellationToken cancellationToken = default)
    {
        await context.Assets.AddAsync(asset, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Asset asset, CancellationToken cancellationToken = default)
    {
        context.Assets.Update(asset);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Asset asset, CancellationToken cancellationToken = default)
    {
        context.Assets.Remove(asset);
        await context.SaveChangesAsync(cancellationToken);
    }
}