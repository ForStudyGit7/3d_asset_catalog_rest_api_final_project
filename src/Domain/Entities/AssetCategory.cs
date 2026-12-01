using Domain.Ids;

namespace Domain.Entities;

public class AssetCategory
{
    public AssetId AssetId { get; private set; } = null!;
    public CategoryId CategoryId { get; private set; } = null!;

    public Asset? Asset { get; private set; }
    public Category? Category { get; private set; }

    private AssetCategory() { }

    private AssetCategory(AssetId assetId, CategoryId categoryId)
    {
        AssetId = assetId;
        CategoryId = categoryId;
    }

    public static AssetCategory New(AssetId assetId, CategoryId categoryId)
        => new(assetId, categoryId);
}