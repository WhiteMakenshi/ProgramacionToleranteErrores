using Polly;

namespace CircuitBreakerAPI
{
    public static class Policies
    {
        public static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
        {
            return Policy<HttpResponseMessage>
                .HandleResult(r => !r.IsSuccessStatusCode)
                .Or<HttpRequestException>()
                .CircuitBreakerAsync(
                    handledEventsAllowedBeforeBreaking: 3,
                    durationOfBreak: TimeSpan.FromSeconds(10),
                    onBreak: (outcome, timeSpan) =>
                    {
                        Console.WriteLine($"Circuito ABIERTO por {timeSpan.TotalSeconds}s. Motivo: {outcome.Exception?.Message ?? outcome.Result.StatusCode.ToString()}");
                    },
                    onReset: () => Console.WriteLine("Circuito CERRADO. conexió estable"),
                    onHalfOpen: () => Console.WriteLine("HALF-OPEN: probando nuevamente")
                );
        }

        public static IAsyncPolicy<HttpResponseMessage> GetAdvancedCircuitBreakerPolicy()
        {
            return Policy<HttpResponseMessage>
                .HandleResult(r => !r.IsSuccessStatusCode)
                .Or<HttpRequestException>()
                .AdvancedCircuitBreakerAsync(
                    failureThreshold: 0.5, // 50% de fallos
                    samplingDuration: TimeSpan.FromSeconds(200), // ventana de tiempo para evaluar el porcentaje de fallos
                    minimumThroughput: 6, // mínimo de solicitudes en la ventana para activar el circuito
                    durationOfBreak: TimeSpan.FromSeconds(10), // duración del bloqueo
                    onBreak: (outcome, timeSpan) =>
                    {
                        Console.WriteLine($"Circuito ABIERTO por {timeSpan.TotalSeconds}s. Motivo: {outcome.Exception?.Message ?? outcome.Result.StatusCode.ToString()}");
                    },
                    onReset: () => Console.WriteLine("Circuito CERRADO. conexió estable"),
                    onHalfOpen: () => Console.WriteLine("HALF-OPEN: probando nuevamente")
                );
        }
    }
}
