using BootcampCLTNoviembre.Application.Abstractions.Messaging;

namespace BootcampCLTNoviembre.Application.Products.Queries.GetProductById;

public sealed record GetProductByIdQuery(int Id) : IQuery<ProductResponse?>;