using BootcampCLTNoviembre.Application.Abstractions.Messaging;

namespace BootcampCLTNoviembre.Application.Products.Queries.GetProducts;

public sealed record GetProductsQuery(string? Search) : IQuery<IReadOnlyList<ProductResponse>>;