using Domain.Entities;
using Domain.Ids;
using LanguageExt;

namespace Application.Interfaces;

public interface IAssetQueries
{
    Task<IReadOnlyList<Asset>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Option<Asset>> GetByIdAsync(AssetId id, CancellationToken cancellationToken = default);
}