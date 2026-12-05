using Domain.Entities;

namespace Api.Dtos;

public record CategoryAssetDto(Guid Id, string Title);

public record CategoryDto(
    Guid Id,
    string Name,
    DateTime CreatedAt,
    IReadOnlyList<CategoryAssetDto> Assets)
{
    public static CategoryDto FromDomainModel(Category category) => new(
        category.Id.Value,
        category.Name,
        category.CreatedAt,
        category.Assets
            .Where(ac => ac.Asset is not null)
            .Select(ac => new CategoryAssetDto(ac.Asset!.Id.Value, ac.Asset.Title))
            .ToList());
}

public record CreateCategoryDto(string Name);