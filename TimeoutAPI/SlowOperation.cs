namespace TimeoutAPI
{
    public class SlowOperation
    {
        public async Task Execute(CancellationToken cancellationToken)
        {
            Console.WriteLine("Operación iniciada");

            await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);

            Console.WriteLine("Operáción finalizada");
        }
    }
}
