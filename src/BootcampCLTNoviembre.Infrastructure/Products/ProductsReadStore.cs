using BootcampCLTNoviembre.Application.Products;
using BootcampCLTNoviembre.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BootcampCLTNoviembre.Infrastructure.Products;

internal sealed class ProductsReadStore(AppDbContext context) : IProductsReadStore
{
    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(string? search, CancellationToken cancellationToken)
    {
        var query = context.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => EF.Functions.ILike(p.Name, $"%{search.Trim()}%"));

        return await query
            .OrderBy(p => p.Id)
            .Select(p => new ProductResponse(p.Id, p.Name, p.Description, p.Price, p.Stock))
            .ToListAsync(cancellationToken);
    }

    public Task<ProductResponse?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        context.Products.AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ProductResponse(p.Id, p.Name, p.Description, p.Price, p.Stock))
            .FirstOrDefaultAsync(cancellationToken);
}
