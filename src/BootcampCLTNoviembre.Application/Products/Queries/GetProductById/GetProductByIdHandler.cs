using BootcampCLTNoviembre.Application.Abstractions.Messaging;

namespace BootcampCLTNoviembre.Application.Products.Queries.GetProductById;

internal sealed class GetProductByIdHandler(IProductsReadStore readStore)
    : IQueryHandler<GetProductByIdQuery, ProductResponse?>
{
    public Task<ProductResponse?> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
    {
        return readStore.GetByIdAsync(query.Id, cancellationToken);
    }
}