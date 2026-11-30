using BootcampCLTNoviembre.Domain.Products;
using BootcampCLTNoviembre.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BootcampCLTNoviembre.Infrastructure.Products;

internal sealed class ProductRepository(AppDbContext context) : IProductRepository
{
    public Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<bool> NameExistsAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = name.Trim().ToLower();

        return context.Products.AnyAsync(
            p => p.Name.ToLower() == normalized && (excludeId == null || p.Id != excludeId),
            cancellationToken);
    }

    public void Add(Product product) => context.Products.Add(product);

    public void Remove(Product product) => context.Products.Remove(product);
}