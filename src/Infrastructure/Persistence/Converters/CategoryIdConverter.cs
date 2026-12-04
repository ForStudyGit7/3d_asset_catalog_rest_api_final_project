using Domain.Ids;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastructure.Persistence.Converters;

public sealed class CategoryIdConverter() : ValueConverter<CategoryId, Guid>(
    id => id.Value,
    value => new CategoryId(value));