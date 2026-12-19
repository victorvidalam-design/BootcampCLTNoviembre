using BootcampCLTNoviembre.Api.Middleware;
using BootcampCLTNoviembre.Api.Products;
using BootcampCLTNoviembre.Application;
using BootcampCLTNoviembre.Application.Products;
using BootcampCLTNoviembre.Infrastructure;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog(logger =>
{
    logger
        .ReadFrom.Configuration(builder.Configuration)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Application", "bootcamp-api")
        .WriteTo.Console();

    // Sin URL configurada, los logs salen solo por consola.
    var seqUrl = builder.Configuration["Seq:ServerUrl"];
    if (!string.IsNullOrWhiteSpace(seqUrl))
        logger.WriteTo.Seq(seqUrl);
});

builder.Services.AddOpenApi();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.Configure<ProductSettings>(
    builder.Configuration.GetSection(ProductSettings.SectionName));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

// Va antes del manejo de errores para registrar el código de estado final.
app.UseSerilogRequestLogging(options =>
    options.GetLevel = (httpContext, _, exception) => exception is not null
        ? LogEventLevel.Error
        : httpContext.Response.StatusCode switch
        {
            >= 500 => LogEventLevel.Error,
            >= 400 => LogEventLevel.Warning,
            _ => LogEventLevel.Information
        });

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapProductsEndpoints();

app.Run();
