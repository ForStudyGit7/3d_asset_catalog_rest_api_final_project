using Application.Errors;
using Application.Interfaces;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using MediatR;

namespace Application.PreviewImages.Commands;

public record UploadPreviewImageCommand(
    Guid AssetId,
    string OriginalName,
    Stream Content)
    : IRequest<Either<PreviewImageErrors, PreviewImage>>;

public sealed class UploadPreviewImageCommandHandler(
    IAssetRepository assetRepository,
    IPreviewImageRepository previewImageRepository,
    IFileStorage fileStorage)
    : IRequestHandler<UploadPreviewImageCommand, Either<PreviewImageErrors, PreviewImage>>
{
    public async Task<Either<PreviewImageErrors, PreviewImage>> Handle(
        UploadPreviewImageCommand request,
        CancellationToken cancellationToken)
    {
        var assetId = new AssetId(request.AssetId);
        var existingAsset = await assetRepository.GetByIdAsync(assetId, cancellationToken);

        return await existingAsset.MatchAsync(
            asset => SaveImageAsync(asset, request, cancellationToken),
            () => Task.FromResult<Either<PreviewImageErrors, PreviewImage>>(
                new PreviewImageErrors.AssetNotFound(assetId)));
    }

    private async Task<Either<PreviewImageErrors, PreviewImage>> SaveImageAsync(
        Asset asset,
        UploadPreviewImageCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var image = PreviewImage.New(request.OriginalName, asset.Id);
            await previewImageRepository.AddAsync(image, cancellationToken);

            var extension = Path.GetExtension(request.OriginalName);
            var storagePath = $"{asset.Id.Value}/{image.Id.Value}{extension}";
            await fileStorage.SaveAsync(request.Content, storagePath, cancellationToken);

            return image;
        }
        catch (Exception ex)
        {
            return new PreviewImageErrors.Unhandled(ex);
        }
    }
}