namespace Domain.ValueObjects;

public record AssetSpecs(
    string? FileFormat,
    int? PolyCount,
    string? TargetEngine,
    string? TextureResolution)
{
    private AssetSpecs() : this(null, null, null, null) { }

    public static AssetSpecs Empty() => new(null, null, null, null);
}