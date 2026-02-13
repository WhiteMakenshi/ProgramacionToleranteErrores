using ApiWithLogs;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

/*
builder.Logging.AddSimpleConsole(oprions =>
{
    oprions.TimestampFormat = "[yyyy-MM-dd HH:mm:ss] ";
    oprions.SingleLine = true;
});
*/

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Verbose()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .WriteTo.Console(
        outputTemplate: "{Timestamp:dd/MM/yyyy HH:mm:ss} [{Level:w3}] {Message:lj} {RequestId}{NewLine}"
    )
    .WriteTo.File(
        path: "Logs/log.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 10,
        outputTemplate: "{Timestamp:HH:mm:ss} [{Level:u3}] {Message:lj} {Properties}{NewLine}"
    ).CreateLogger();

builder.Host.UseSerilog();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/hi", (ILogger<Program> log) =>
{
    log.LogTrace("Se rastrea que entre al endpoint /hi");
    log.LogInformation("Entraron al endpoint /hi");
    log.LogWarning("¡Cuidado! Han entrado al endpoint /hi");

    return "Hello World!";
});

app.MapPost("checktotal", (Order order, ILogger<Program> log) =>
{
    try
    {
        log.LogInformation("Calculando el total de la orden con {itemCount} productos", order.detail.Count);

        decimal total = 0;

        if (ProductRepository.products.Count <= 0)
        {
            log.LogWarning("No hay productos en la base de datos");
        }

        foreach (var item in order.detail)
        {
            log.LogDebug("Buscando el producto con id {idProduct} con la cantidad {quantity}", item.idProduct, item.Quantity);

            var product = ProductRepository.products.FirstOrDefault(p => p.Id == item.idProduct);

            if (product == null)
            {
                log.LogWarning("Producto {idProduct} no encontrado", item.idProduct);
                return Results.NotFound($"Producto {item.idProduct} no encontrado");
            }

            log.LogDebug("Producto encontrado: {productName} - Precio {price}", product.Name, product.Price);

            total += product.Price * item.Quantity;
        }

        log.LogDebug("Total de la orden calculado: {total}", total);
        return Results.Ok(total);
    }
    catch (Exception ex)
    {
        log.LogError(ex, "Error al calcular el total de la orden");
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
});

app.Run();

public record Order(List<OrderDetail> detail);
public record OrderDetail(int idProduct, int Quantity);
public record Product(int Id, string Name, decimal Price);

