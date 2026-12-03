using BootcampCLTNoviembre.Api.Middleware;
using BootcampCLTNoviembre.Api.Products;
using BootcampCLTNoviembre.Application;
using BootcampCLTNoviembre.Application.Products;
using BootcampCLTNoviembre.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.Configure<ProductSettings>(
    builder.Configuration.GetSection(ProductSettings.SectionName));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapProductsEndpoints();

app.Run();
