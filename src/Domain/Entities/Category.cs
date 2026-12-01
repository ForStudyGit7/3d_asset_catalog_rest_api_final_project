using Domain.Ids;

namespace Domain.Entities;

public class Category
{
    public CategoryId Id { get; private set; } = null!;
    public string Name { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    public ICollection<AssetCategory> Assets { get; private set; } = new List<AssetCategory>();

    private Category() { }

    private Category(CategoryId id, string name, DateTime createdAt)
    {
        Id = id;
        Name = name;
        CreatedAt = createdAt;
    }

    public static Category New(string name)
        => new(CategoryId.New(), name, DateTime.UtcNow);
}