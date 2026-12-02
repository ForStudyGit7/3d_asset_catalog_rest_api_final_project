using Domain.Entities;
using Domain.Ids;
using LanguageExt;

namespace Application.Interfaces;

public interface ICategoryQueries
{
    Task<Option<Category>> GetByIdAsync(CategoryId id, CancellationToken cancellationToken = default);
}