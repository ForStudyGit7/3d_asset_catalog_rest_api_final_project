using Domain.Entities;

namespace Api.Dtos;

public record PreviewImageDto(
    Guid Id,
    string OriginalName,
    Guid AssetId)
{
    public static PreviewImageDto FromDomainModel(PreviewImage image) => new(
        image.Id.Value,
        image.OriginalName,
        image.AssetId.Value);
}