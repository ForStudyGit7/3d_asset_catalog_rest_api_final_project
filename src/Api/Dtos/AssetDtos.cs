using Domain.Entities;
using Domain.ValueObjects;

namespace Api.Dtos;

public record AssetSpecsDto(
    string? FileFormat,
    int? PolyCount,
    string? TargetEngine,
    string? TextureResolution)
{
    public static AssetSpecsDto? FromDomainModel(AssetSpecs? specs) => specs is null
        ? null
        : new AssetSpecsDto(
            specs.FileFormat,
            specs.PolyCount,
            specs.TargetEngine,
            specs.TextureResolution);

    public AssetSpecs ToDomainModel() => new(
        FileFormat,
        PolyCount,
        TargetEngine,
        TextureResolution);
}

public record AssetCategoryDto(Guid Id, string? Name);

public record AssetDto(
    Guid Id,
    string Title,
    string Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    AssetSpecsDto? Specs,
    IReadOnlyList<AssetCategoryDto> Categories,
    IReadOnlyList<PreviewImageDto> PreviewImages)
{
    public static AssetDto FromDomainModel(Asset asset) => new(
        asset.Id.Value,
        asset.Title,
        asset.Description,
        asset.CreatedAt,
        asset.UpdatedAt,
        AssetSpecsDto.FromDomainModel(asset.Specs),
        asset.Categories
            .Select(ac => new AssetCategoryDto(ac.CategoryId.Value, ac.Category?.Name))
            .ToList(),
        asset.PreviewImages
            .Select(PreviewImageDto.FromDomainModel)
            .ToList());
}

public record CreateAssetDto(
    string Title,
    string Description,
    IReadOnlyCollection<Guid> CategoryIds,
    AssetSpecsDto? Specs);

public record UpdateAssetDto(
    string Title,
    string Description,
    IReadOnlyCollection<Guid> CategoryIds,
    AssetSpecsDto? Specs);