using Polly;
using Polly.Timeout;

namespace TimeoutAPI
{
    public class Policies
    {
        public IAsyncPolicy TimeoutPolicy(int seconds)
        {
            return Policy.TimeoutAsync(
                TimeSpan.FromSeconds(seconds),
                TimeoutStrategy.Optimistic,
                onTimeoutAsync: (context, timeSpan, task, exception) =>
                {
                    Console.WriteLine($"Se ha excedido el tiempo: {timeSpan.TotalSeconds}s");
                    return Task.CompletedTask;
                }
            );
        }
    }
}
