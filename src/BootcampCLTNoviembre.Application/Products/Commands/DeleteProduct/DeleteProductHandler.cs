using BootcampCLTNoviembre.Application.Abstractions.Messaging;
using BootcampCLTNoviembre.Domain.Common;
using BootcampCLTNoviembre.Domain.Products;

namespace BootcampCLTNoviembre.Application.Products.Commands.DeleteProduct;

internal sealed class DeleteProductHandler(IProductRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteProductCommand, bool>
{
    public async Task<bool> Handle(DeleteProductCommand command, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(command.Id, cancellationToken);
        if (product is null)
            return false;

        repository.Remove(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}