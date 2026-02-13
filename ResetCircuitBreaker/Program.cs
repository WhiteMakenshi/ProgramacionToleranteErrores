using Polly;
using Polly.CircuitBreaker;

var urlError = "https://tools-httpstatus.pickup-services.com/500";
var urlSuccess = "https://tools-httpstatus.pickup-services.com/200";

var circuitBreakerPolicy = Policy
    .Handle<HttpRequestException>()
    .CircuitBreakerAsync(
        exceptionsAllowedBeforeBreaking: 3,
        durationOfBreak: TimeSpan.FromSeconds(5),
        onBreak: (exception, breakDelay) =>
        {
            Console.WriteLine($"Circuito OPEN: {exception.Message}." +
                $"No se intentará nuevamente por {breakDelay.TotalSeconds} segundos.");
        },
        onReset: () =>
        {
            Console.WriteLine("Circuito CLOSED: El servicio volvió a funcionar.");
        },
        onHalfOpen: () =>
        {
            Console.WriteLine("Circuito HALF-OPEN: probando nuevamente...");
        }
    );

using var httpClient = new HttpClient();
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"Intento {i}");

    try
    {
        await circuitBreakerPolicy.ExecuteAsync(async () =>
        {
            var url = i > 5 ? urlSuccess : urlError; // Cambia a URL exitosa después de 5 intentos
            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            Console.WriteLine("Solicitud exitosa.");
        });
    }
    catch (BrokenCircuitException)
    {
        Console.WriteLine("Circuito está abierto: no se intentará la llamada.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }

    await Task.Delay(1000);
}

