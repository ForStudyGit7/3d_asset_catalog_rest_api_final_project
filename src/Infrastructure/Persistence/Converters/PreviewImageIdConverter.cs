using Domain.Ids;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastructure.Persistence.Converters;

public sealed class PreviewImageIdConverter() : ValueConverter<PreviewImageId, Guid>(
    id => id.Value,
    value => new PreviewImageId(value));