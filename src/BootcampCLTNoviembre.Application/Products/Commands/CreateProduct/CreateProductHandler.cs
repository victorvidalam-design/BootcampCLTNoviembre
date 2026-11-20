using BootcampCLTNoviembre.Application.Abstractions.Messaging;
using BootcampCLTNoviembre.Domain.Common;
using BootcampCLTNoviembre.Domain.Products;

namespace BootcampCLTNoviembre.Application.Products.Commands.CreateProduct;

internal sealed class CreateProductHandler(IProductRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<CreateProductCommand, ProductResponse>
{
    public async Task<ProductResponse> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        if (await repository.NameExistsAsync(command.Name, cancellationToken: cancellationToken))
            throw new DomainException($"Ya existe un producto con el nombre '{command.Name}'.");
        var product = Product.Create(command.Name, command.Description, command.Price, command.Stock);

        repository.Add(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ProductResponse.FromProduct(product);
    }
}