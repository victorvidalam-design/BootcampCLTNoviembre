namespace BootcampCLTNoviembre.Api.Products;

public sealed record PatchProductRequest(string? Name, string? Description, decimal? Price, int? Stock);