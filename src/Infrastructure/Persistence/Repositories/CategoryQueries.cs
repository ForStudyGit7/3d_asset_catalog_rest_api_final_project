using Application.Interfaces;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
using static LanguageExt.Prelude;

namespace Infrastructure.Persistence.Repositories;

public sealed class CategoryQueries(ApplicationDbContext context) : ICategoryQueries
{
    public async Task<Option<Category>> GetByIdAsync(CategoryId id, CancellationToken cancellationToken = default)
    {
        var entity = await context.Categories
            .AsNoTracking()
            .Include(c => c.Assets)
                .ThenInclude(ac => ac.Asset)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        return Optional(entity);
    }
}