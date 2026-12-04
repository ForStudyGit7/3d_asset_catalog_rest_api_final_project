using Domain.Ids;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastructure.Persistence.Converters;

public sealed class AssetIdConverter() : ValueConverter<AssetId, Guid>(
    id => id.Value,
    value => new AssetId(value));