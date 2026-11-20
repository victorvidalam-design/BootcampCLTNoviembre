using BootcampCLTNoviembre.Application.Abstractions.Messaging;

namespace BootcampCLTNoviembre.Application.Products.Queries.GetProducts;

internal sealed class GetProductsHandler(IProductsReadStore readStore)
    : IQueryHandler<GetProductsQuery, IReadOnlyList<ProductResponse>>
{
    public Task<IReadOnlyList<ProductResponse>> Handle(GetProductsQuery query, CancellationToken cancellationToken)
    {
        return readStore.GetAllAsync(query.Search, cancellationToken);
    }
}