using Application.Interfaces;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
using static LanguageExt.Prelude;

namespace Infrastructure.Persistence.Repositories;

public sealed class AssetQueries(ApplicationDbContext context) : IAssetQueries
{
    public async Task<IReadOnlyList<Asset>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.Assets
            .AsNoTracking()
            .Include(a => a.Categories)
                .ThenInclude(ac => ac.Category)
            .Include(a => a.PreviewImages)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Asset>> GetByIdAsync(AssetId id, CancellationToken cancellationToken = default)
    {
        var entity = await context.Assets
            .AsNoTracking()
            .Include(a => a.Categories)
                .ThenInclude(ac => ac.Category)
            .Include(a => a.PreviewImages)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        return Optional(entity);
    }
}