using Application.Errors;
using Application.Interfaces;
using Domain.Entities;
using Domain.Ids;
using Domain.ValueObjects;
using LanguageExt;
using MediatR;

namespace Application.Assets.Commands;

public record UpdateAssetCommand(
    Guid Id,
    string Title,
    string Description,
    IReadOnlyCollection<Guid> CategoryIds,
    AssetSpecs? Specs)
    : IRequest<Either<AssetErrors, Asset>>;

public sealed class UpdateAssetCommandHandler(
    IAssetRepository assetRepository,
    ICategoryRepository categoryRepository,
    IAssetCategoryRepository assetCategoryRepository,
    ITransactionManager transactionManager)
    : IRequestHandler<UpdateAssetCommand, Either<AssetErrors, Asset>>
{
    public async Task<Either<AssetErrors, Asset>> Handle(
        UpdateAssetCommand request,
        CancellationToken cancellationToken)
    {
        await using var transaction = await transactionManager.BeginTransactionAsync(cancellationToken);

        try
        {
            var result = await ExecuteUpdateFlowAsync(request, cancellationToken);

            return await result.MatchAsync(
                async updatedAsset =>
                {
                    await transaction.CommitAsync(cancellationToken);
                    return (Either<AssetErrors, Asset>)updatedAsset;
                },
                async error =>
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return (Either<AssetErrors, Asset>)error;
                });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new AssetErrors.Unhandled(ex);
        }
    }

    private async Task<Either<AssetErrors, Asset>> ExecuteUpdateFlowAsync(
        UpdateAssetCommand request,
        CancellationToken cancellationToken)
    {
        var assetId = new AssetId(request.Id);
        var existingAsset = await assetRepository.GetByIdAsync(assetId, cancellationToken);

        return await existingAsset.MatchAsync(
            asset => CheckTitleUniquenessAsync(asset, request, cancellationToken),
            () => Task.FromResult<Either<AssetErrors, Asset>>(
                new AssetErrors.NotFound(assetId)));
    }

    private async Task<Either<AssetErrors, Asset>> CheckTitleUniquenessAsync(
        Asset asset,
        UpdateAssetCommand request,
        CancellationToken cancellationToken)
    {
        var assetWithSameTitle = await assetRepository.GetByTitleAsync(request.Title, cancellationToken);

        return await assetWithSameTitle.MatchAsync(
            other => other.Id != asset.Id
                ? Task.FromResult<Either<AssetErrors, Asset>>(
                    new AssetErrors.AlreadyExists(request.Title))
                : ValidateCategoriesAndApplyAsync(asset, request, cancellationToken),
            () => ValidateCategoriesAndApplyAsync(asset, request, cancellationToken));
    }

    private async Task<Either<AssetErrors, Asset>> ValidateCategoriesAndApplyAsync(
        Asset asset,
        UpdateAssetCommand request,
        CancellationToken cancellationToken)
    {
        var distinctIds = request.CategoryIds
            .Distinct()
            .Select(id => new CategoryId(id))
            .ToList();

        var foundCategories = await categoryRepository.GetByIdsAsync(distinctIds, cancellationToken);
        var foundIdSet = foundCategories.Select(c => c.Id).ToHashSet();

        var missingIds = distinctIds
            .Where(id => !foundIdSet.Contains(id))
            .ToList();

        Either<AssetErrors, IReadOnlyList<CategoryId>> validationResult = missingIds.Count > 0
            ? new AssetErrors.GroupsNotFound(missingIds)
            : distinctIds;

        return await validationResult.BindAsync(
            validIds => ApplyUpdateAsync(asset, request, validIds, cancellationToken));
    }

    private async Task<Either<AssetErrors, Asset>> ApplyUpdateAsync(
        Asset asset,
        UpdateAssetCommand request,
        IReadOnlyList<CategoryId> requestedCategoryIds,
        CancellationToken cancellationToken)
    {
        asset.UpdateDetails(request.Title, request.Description, request.Specs);
        await assetRepository.UpdateAsync(asset, cancellationToken);

        var existingLinks = await assetCategoryRepository.GetByAssetIdAsync(asset.Id, cancellationToken);
        var requestedSet = requestedCategoryIds.ToHashSet();
        var existingSet = existingLinks.Select(l => l.CategoryId).ToHashSet();

        var linksToRemove = existingLinks
            .Where(l => !requestedSet.Contains(l.CategoryId))
            .ToList();

        var linksToAdd = requestedSet
            .Where(id => !existingSet.Contains(id))
            .Select(id => AssetCategory.New(asset.Id, id))
            .ToList();

        if (linksToRemove.Count > 0)
        {
            await assetCategoryRepository.RemoveRangeAsync(linksToRemove, cancellationToken);
        }

        if (linksToAdd.Count > 0)
        {
            await assetCategoryRepository.AddRangeAsync(linksToAdd, cancellationToken);
        }

        return asset;
    }
}