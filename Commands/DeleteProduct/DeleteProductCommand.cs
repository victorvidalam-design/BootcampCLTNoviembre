using BootcampCLTNoviembre.Application.Abstractions.Messaging;

namespace BootcampCLTNoviembre.Application.Products.Commands.DeleteProduct;
public sealed record DeleteProductCommand(int Id) : ICommand<bool>;