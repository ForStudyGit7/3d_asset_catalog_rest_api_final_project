using Domain.Ids;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Asset
{
    public AssetId Id { get; private set; } = null!;
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public AssetSpecs Specs { get; private set; } = AssetSpecs.Empty();

    public ICollection<AssetCategory> Categories { get; private set; } = new List<AssetCategory>();
    public ICollection<PreviewImage> PreviewImages { get; private set; } = new List<PreviewImage>();

    private Asset() { }

    private Asset(
        AssetId id,
        string title,
        string description,
        AssetSpecs specs,
        DateTime createdAt)
    {
        Id = id;
        Title = title;
        Description = description;
        Specs = specs;
        CreatedAt = createdAt;
    }

    public static Asset New(string title, string description, AssetSpecs? specs = null)
        => new(
            AssetId.New(),
            title,
            description,
            specs ?? AssetSpecs.Empty(),
            DateTime.UtcNow);

    public void UpdateDetails(string title, string description, AssetSpecs? specs)
    {
        Title = title;
        Description = description;
        Specs = specs ?? AssetSpecs.Empty();
        UpdatedAt = DateTime.UtcNow;
    }
}