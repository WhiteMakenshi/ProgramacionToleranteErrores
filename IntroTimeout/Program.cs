using Polly;
using Polly.Timeout;

var timeoutPolicy = Policy.TimeoutAsync(
    timeout: TimeSpan.FromSeconds(2),
    timeoutStrategy: TimeoutStrategy.Pessimistic, //Codigos legacy sin token de cancelacion
    onTimeoutAsync: (context, timeSpan, task, exception) =>
    {
        Console.WriteLine($"[{context["Id"]}] Mucho tiempo en la operación {timeSpan.TotalSeconds}");
        return Task.CompletedTask;
    }
    );

var context = new Context();
context["Id"] = "12243233";

try
{
    await timeoutPolicy.ExecuteAsync(async (context) =>
    {
        //await Operation(TimeSpan.FromSeconds(10));
        await Execute();
    }, context);
}
catch (TimeoutRejectedException)
{
    Console.WriteLine("Excepción arrojada por Polly por exceder el tiempo.");
}
catch (Exception ex)
{
    Console.WriteLine($"Otra excepción: {ex.GetType().Name} - {ex.Message}");
}

Console.WriteLine("Observando durante 5s para ver si se sigue ejecutando");
await Task.Delay(TimeSpan.FromSeconds(5));

async Task Operation(TimeSpan delay)
{
    Console.WriteLine("Haciendo algo...");
    await Task.Delay(delay);
}

async Task Execute()
{
    while(true)
    {
        Console.WriteLine("Haciendo algo...");
        await Task.Delay(TimeSpan.FromSeconds(1));
    }
}
