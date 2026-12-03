using FluentValidation;
using Microsoft.Extensions.Options;

namespace BootcampCLTNoviembre.Application.Products.Commands.PatchProduct;

internal sealed class PatchProductCommandValidator : AbstractValidator<PatchProductCommand>
{
    public PatchProductCommandValidator(IOptions<ProductSettings> options)
    {
        var minimumStock = options.Value.MinimumStock;

        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El id debe ser mayor a 0.");

        RuleFor(x => x)
            .Must(x => x.Name is not null || x.Description is not null || x.Price is not null || x.Stock is not null)
            .WithMessage("Debe enviar al menos un campo para actualizar.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre no puede estar vacío.")
            .MaximumLength(100).WithMessage("El nombre no puede superar 100 caracteres.")
            .When(x => x.Name is not null);

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("La descripción no puede superar 500 caracteres.")
            .When(x => x.Description is not null);

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("El precio no puede ser negativo.")
            .When(x => x.Price is not null);

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(minimumStock)
            .WithMessage($"El stock no puede ser menor al mínimo de {minimumStock}.")
            .When(x => x.Stock is not null);
    }
}
