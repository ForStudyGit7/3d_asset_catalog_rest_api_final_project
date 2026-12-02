using Domain.Entities;
using Domain.Ids;

namespace Application.Interfaces;

public interface IAssetCategoryRepository
{
    Task<IReadOnlyList<AssetCategory>> GetByAssetIdAsync(AssetId assetId, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<AssetCategory> links, CancellationToken cancellationToken = default);
    Task RemoveRangeAsync(IEnumerable<AssetCategory> links, CancellationToken cancellationToken = default);
}