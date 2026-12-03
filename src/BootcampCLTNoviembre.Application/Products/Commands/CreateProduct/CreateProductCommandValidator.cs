using FluentValidation;
using Microsoft.Extensions.Options;

namespace BootcampCLTNoviembre.Application.Products.Commands.CreateProduct;

internal sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator(IOptions<ProductSettings> options)
    {
        var minimumStock = options.Value.MinimumStock;

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre no puede superar 100 caracteres.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("La descripción no puede superar 500 caracteres.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("El precio no puede ser negativo.");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(minimumStock)
            .WithMessage($"El stock no puede ser menor al mínimo de {minimumStock}.");
    }
}