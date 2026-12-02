using Domain.Entities;
using Domain.Ids;
using LanguageExt;

namespace Application.Interfaces;

public interface ICategoryRepository
{
    Task<Option<Category>> GetByIdAsync(CategoryId id, CancellationToken cancellationToken = default);
    Task<Option<Category>> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Category>> GetByIdsAsync(IEnumerable<CategoryId> ids, CancellationToken cancellationToken = default);
    Task AddAsync(Category category, CancellationToken cancellationToken = default);
}