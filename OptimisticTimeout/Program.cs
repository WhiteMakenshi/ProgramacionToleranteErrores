using Polly;
using Polly.Timeout;

var timeoutPolicy = Policy.TimeoutAsync(
        timeout: TimeSpan.FromSeconds(4),
        timeoutStrategy: TimeoutStrategy.Optimistic, //Codigos modernos con token de cancelacion
        onTimeoutAsync: (context, timeSpan, task, exception) =>
        {
            Console.WriteLine($"Mucho tiempo en la operación {timeSpan.TotalSeconds}s");
            return Task.CompletedTask;
        }
    );

try
{
    await timeoutPolicy.ExecuteAsync(async (token) =>
    {
        //await Operation(TimeSpan.FromSeconds(10), token);
        await Execute(token);
    }, CancellationToken.None);
}
catch (TimeoutRejectedException)
{
    Console.WriteLine("Excepción arrojada por Polly por exceder el tiempo.");
}
catch(Exception ex)
{
       Console.WriteLine($"Otra excepción: {ex.GetType().Name} - {ex.Message}");
}

Console.WriteLine("Observando durante 5s para ver si Execute continúa");
await Task.Delay(TimeSpan.FromSeconds(5));

async Task Operation(TimeSpan delay, CancellationToken cancellationToken)
{
    Console.WriteLine("Haciendo algo...");
    await Task.Delay(delay, cancellationToken);
}

async Task Execute(CancellationToken token)
{
    while (true)
    {
        Console.WriteLine("Haciendo algo...");
        await Task.Delay(TimeSpan.FromSeconds(1), token);
    }
}
