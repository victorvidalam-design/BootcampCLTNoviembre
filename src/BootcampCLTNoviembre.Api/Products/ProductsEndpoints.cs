using BootcampCLTNoviembre.Application.Abstractions.Messaging;
using BootcampCLTNoviembre.Application.Products.Commands.CreateProduct;
using BootcampCLTNoviembre.Application.Products.Commands.DeleteProduct;
using BootcampCLTNoviembre.Application.Products.Commands.PatchProduct;
using BootcampCLTNoviembre.Application.Products.Commands.UpdateProduct;
using BootcampCLTNoviembre.Application.Products.Queries.GetProductById;
using BootcampCLTNoviembre.Application.Products.Queries.GetProducts;

namespace BootcampCLTNoviembre.Api.Products;

public static class ProductsEndpoints
{
    public static IEndpointRouteBuilder MapProductsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/v1/api/products").WithTags("Products");
        group.MapGet("/", async (string? search, ISender sender, CancellationToken ct) =>
        {
            var products = await sender.Send(new GetProductsQuery(search), ct);
            return Results.Ok(products);
        });

        group.MapGet("/{id:int}", async (int id, ISender sender, CancellationToken ct) =>
        {
            var product = await sender.Send(new GetProductByIdQuery(id), ct);
            return product is null ? Results.NotFound() : Results.Ok(product);
        });

        group.MapPost("/", async (CreateProductRequest request, ISender sender, CancellationToken ct) =>
        {
            var command = new CreateProductCommand(request.Name, request.Description, request.Price, request.Stock);
            var product = await sender.Send(command, ct);
            return Results.Created($"/v1/api/products/{product.Id}", product);
        });

        group.MapPut("/{id:int}", async (int id, UpdateProductRequest request, ISender sender, CancellationToken ct) =>
        {
            var command = new UpdateProductCommand(id, request.Name, request.Description, request.Price, request.Stock);
            var product = await sender.Send(command, ct);
            return product is null ? Results.NotFound() : Results.Ok(product);
        });

    
        group.MapPatch("/{id:int}", async (int id, PatchProductRequest request, ISender sender, CancellationToken ct) =>
        {
            var command = new PatchProductCommand(id, request.Name, request.Description, request.Price, request.Stock);
            var product = await sender.Send(command, ct);
            return product is null ? Results.NotFound() : Results.Ok(product);
        });

        group.MapDelete("/{id:int}", async (int id, ISender sender, CancellationToken ct) =>
        {
            var deleted = await sender.Send(new DeleteProductCommand(id), ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}