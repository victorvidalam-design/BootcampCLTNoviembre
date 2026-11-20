using BootcampCLTNoviembre.Domain.Common;

namespace BootcampCLTNoviembre.Domain.Products;

public sealed class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }

    private Product() { }


    public static Product Create(string name, string? description, decimal price, int stock)
    {
        var product = new Product();
        product.Update(name, description, price, stock);
        return product;
    }

    public void Update(string name, string? description, decimal price, int stock)
    {
        SetName(name);
        SetDescription(description);
        SetPrice(price);
        SetStock(stock);
    }

    public void Patch(string? name, string? description, decimal? price, int? stock)
    {
        if (name is not null) SetName(name);
        if (description is not null) SetDescription(description);
        if (price is not null) SetPrice(price.Value);
        if (stock is not null) SetStock(stock.Value);
    }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("El nombre del producto es obligatorio.");

        Name = name.Trim();
    }

    private void SetDescription(string? description)
    {
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    private void SetPrice(decimal price)
    {
        if (price < 0)
            throw new DomainException("El precio no puede ser negativo.");

        Price = price;
    }

    private void SetStock(int stock)
    {
        if (stock < 0)
            throw new DomainException("El stock no puede ser negativo.");

        Stock = stock;
    }
}