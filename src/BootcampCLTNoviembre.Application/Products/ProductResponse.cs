using BootcampCLTNoviembre.Domain.Products;

namespace BootcampCLTNoviembre.Application.Products;
public sealed record ProductResponse(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    int Stock)
{
    public static ProductResponse FromProduct(Product product) =>
        new(product.Id, product.Name, product.Description, product.Price, product.Stock);
}