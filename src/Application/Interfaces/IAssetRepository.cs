using Domain.Entities;
using Domain.Ids;
using LanguageExt;

namespace Application.Interfaces;

public interface IAssetRepository
{
    Task<Option<Asset>> GetByIdAsync(AssetId id, CancellationToken cancellationToken = default);
    Task<Option<Asset>> GetByTitleAsync(string title, CancellationToken cancellationToken = default);
    Task AddAsync(Asset asset, CancellationToken cancellationToken = default);
    Task UpdateAsync(Asset asset, CancellationToken cancellationToken = default);
    Task DeleteAsync(Asset asset, CancellationToken cancellationToken = default);
}