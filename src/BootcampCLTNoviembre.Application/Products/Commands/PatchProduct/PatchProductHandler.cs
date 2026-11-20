using BootcampCLTNoviembre.Application.Abstractions.Messaging;
using BootcampCLTNoviembre.Domain.Common;
using BootcampCLTNoviembre.Domain.Products;

namespace BootcampCLTNoviembre.Application.Products.Commands.PatchProduct;

internal sealed class PatchProductHandler(IProductRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<PatchProductCommand, ProductResponse?>
{
    public async Task<ProductResponse?> Handle(PatchProductCommand command, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(command.Id, cancellationToken);
        if (product is null)
            return null;
        if (command.Name is not null &&
            await repository.NameExistsAsync(command.Name, command.Id, cancellationToken))
            throw new DomainException($"Ya existe un producto con el nombre '{command.Name}'.");

        product.Patch(command.Name, command.Description, command.Price, command.Stock);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ProductResponse.FromProduct(product);
    }
}