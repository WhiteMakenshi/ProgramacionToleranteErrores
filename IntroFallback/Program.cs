using Polly;

var fallbackPolicy = Policy<decimal>.Handle<HttpRequestException>()
    .FallbackAsync(
        fallbackValue: 18.3m,
        onFallbackAsync: (exception, context) =>
        {
            Console.WriteLine("Fallback: Servicio no responde");
            Console.WriteLine($"Motivo: {exception.Exception.Message}");

            return Task.CompletedTask;
        }
    );

decimal dollarRate = await fallbackPolicy.ExecuteAsync(async () =>
{
    return await GetDollarRate();
});

Console.WriteLine($"La tasa del dólar es: ${dollarRate}");

async Task<decimal> GetDollarRate()
{
    Console.WriteLine("Solicitud a servicio");
    throw new HttpRequestException();
}

