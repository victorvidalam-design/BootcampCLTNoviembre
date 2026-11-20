namespace BootcampCLTNoviembre.Application.Products;
public interface IProductsReadStore
{
    Task<IReadOnlyList<ProductResponse>> GetAllAsync(string? search, CancellationToken cancellationToken);

    Task<ProductResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);
}