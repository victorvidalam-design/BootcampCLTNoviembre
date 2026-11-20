using BootcampCLTNoviembre.Application.Abstractions.Messaging;

namespace BootcampCLTNoviembre.Application.Products.Commands.PatchProduct;

public sealed record PatchProductCommand(
    int Id,
    string? Name,
    string? Description,
    decimal? Price,
    int? Stock) : ICommand<ProductResponse?>;