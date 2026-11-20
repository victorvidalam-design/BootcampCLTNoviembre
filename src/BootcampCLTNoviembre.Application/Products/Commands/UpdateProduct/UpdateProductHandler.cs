using BootcampCLTNoviembre.Application.Abstractions.Messaging;
using BootcampCLTNoviembre.Domain.Common;
using BootcampCLTNoviembre.Domain.Products;

namespace BootcampCLTNoviembre.Application.Products.Commands.UpdateProduct;

internal sealed class UpdateProductHandler(IProductRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateProductCommand, ProductResponse?>
{
    public async Task<ProductResponse?> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(command.Id, cancellationToken);
        if (product is null)
            return null;

        if (await repository.NameExistsAsync(command.Name, command.Id, cancellationToken))
            throw new DomainException($"Ya existe un producto con el nombre '{command.Name}'.");

        product.Update(command.Name, command.Description, command.Price, command.Stock);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ProductResponse.FromProduct(product);
    }
}