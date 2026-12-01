using Domain.Ids;

namespace Domain.Entities;

public class PreviewImage
{
    public PreviewImageId Id { get; private set; } = null!;
    public string OriginalName { get; private set; } = string.Empty;
    public AssetId AssetId { get; private set; } = null!;

    public Asset? Asset { get; private set; }

    private PreviewImage() { }

    private PreviewImage(PreviewImageId id, string originalName, AssetId assetId)
    {
        Id = id;
        OriginalName = originalName;
        AssetId = assetId;
    }

    public static PreviewImage New(string originalName, AssetId assetId)
        => new(PreviewImageId.New(), originalName, assetId);
}