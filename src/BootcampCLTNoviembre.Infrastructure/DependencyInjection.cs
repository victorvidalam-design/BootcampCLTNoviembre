using BootcampCLTNoviembre.Application.Products;
using BootcampCLTNoviembre.Domain.Common;
using BootcampCLTNoviembre.Domain.Products;
using BootcampCLTNoviembre.Infrastructure.Persistence;
using BootcampCLTNoviembre.Infrastructure.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BootcampCLTNoviembre.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("BootcampDb")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'BootcampDb'.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql => npgsql.EnableRetryOnFailure(3)));

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductsReadStore, ProductsReadStore>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
