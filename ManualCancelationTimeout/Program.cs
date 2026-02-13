using Polly;
using Polly.Timeout;

var timeoutPolicy = Policy.TimeoutAsync(
        timeout: TimeSpan.FromSeconds(20),
        timeoutStrategy: TimeoutStrategy.Optimistic, //Codigos modernos con token de cancelacion
        onTimeoutAsync: (context, timeSpan, task, exception) =>
        {
            Console.WriteLine($"Mucho tiempo en la operación {timeSpan.TotalSeconds}s");
            return Task.CompletedTask;
        }
    );

using var cancellationTokenSource = new CancellationTokenSource();

var task = Task.Run(async () =>
{
    try
    {
        await timeoutPolicy.ExecuteAsync(async (token) =>
        {
            //await Operation(TimeSpan.FromSeconds(10), token);
            await Execute(token);
        }, cancellationTokenSource.Token);
    }
    catch (TimeoutRejectedException)
    {
        Console.WriteLine("Excepción arrojada por Polly por exceder el tiempo.");
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("La operación fue cancelada manualmente.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Otra excepción: {ex.GetType().Name} - {ex.Message}");
    }
});

//Console.WriteLine("Observando durante 5s para ver si Execute continúa");
//await Task.Delay(TimeSpan.FromSeconds(5));

await Task.Delay(TimeSpan.FromSeconds(5));
Console.WriteLine("Se cancela manualmente");
cancellationTokenSource.Cancel();

await task;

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
