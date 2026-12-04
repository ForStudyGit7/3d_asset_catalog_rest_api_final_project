using Application.Interfaces;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
using static LanguageExt.Prelude;

namespace Infrastructure.Persistence.Repositories;

public sealed class CategoryRepository(ApplicationDbContext context) : ICategoryRepository
{
    public async Task<Option<Category>> GetByIdAsync(CategoryId id, CancellationToken cancellationToken = default)
    {
        var entity = await context.Categories
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        return Optional(entity);
    }

    public async Task<Option<Category>> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var entity = await context.Categories
            .FirstOrDefaultAsync(c => c.Name == name, cancellationToken);

        return Optional(entity);
    }

    public async Task<IReadOnlyList<Category>> GetByIdsAsync(
        IEnumerable<CategoryId> ids,
        CancellationToken cancellationToken = default)
    {
        var idList = ids.ToList();
        return await context.Categories
            .Where(c => idList.Contains(c.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        await context.Categories.AddAsync(category, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}