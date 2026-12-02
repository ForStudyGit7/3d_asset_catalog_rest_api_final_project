using Application.Errors;
using Application.Interfaces;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using MediatR;

namespace Application.Assets.Commands;

public record DeleteAssetCommand(Guid Id)
    : IRequest<Either<AssetErrors, Asset>>;

public sealed class DeleteAssetCommandHandler(
    IAssetRepository assetRepository)
    : IRequestHandler<DeleteAssetCommand, Either<AssetErrors, Asset>>
{
    public async Task<Either<AssetErrors, Asset>> Handle(
        DeleteAssetCommand request,
        CancellationToken cancellationToken)
    {
        var assetId = new AssetId(request.Id);
        var existing = await assetRepository.GetByIdAsync(assetId, cancellationToken);

        return await existing.MatchAsync(
            asset => DeleteEntityAsync(asset, cancellationToken),
            () => Task.FromResult<Either<AssetErrors, Asset>>(
                new AssetErrors.NotFound(assetId)));
    }

    private async Task<Either<AssetErrors, Asset>> DeleteEntityAsync(
        Asset asset,
        CancellationToken cancellationToken)
    {
        try
        {
            await assetRepository.DeleteAsync(asset, cancellationToken);
            return asset;
        }
        catch (Exception ex)
        {
            return new AssetErrors.Unhandled(ex);
        }
    }
}