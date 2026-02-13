
var retryOperation = new Retry<string>(async () =>
{
    var httpClient = new HttpClient();

    var response = await httpClient.GetAsync("https://google.com");

    if (!response.IsSuccessStatusCode)
    {
        throw new Exception($"Operación allida con código de estado {response.StatusCode}.");
    }

    return await response.Content.ReadAsStringAsync();

}, 5, 2000);

try
{
    string result = await retryOperation.Execute();
    Console.WriteLine($"Operación exitosa. Resultado: {result.Substring(0, 50)}...");
}
catch (Exception ex)
{
    Console.WriteLine($"Operación fallida después de varios intentos: {ex.Message}");
}

class Retry<T>
{
    private readonly Func<Task<T>> _operation;
    private readonly int _maxRetries;
    private readonly int _delayMilliseconds;

    public Retry(Func<Task<T>> operation, int maxRetries = 3, int delayMilliseconds = 1000)
    {
        _operation = operation;
        _maxRetries = maxRetries;
        _delayMilliseconds = delayMilliseconds;
    }

    public async Task<T> Execute()
    {
        for (int attempt = 1; attempt <= _maxRetries; attempt++)
        {
            try
            {
                return await _operation();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Intento {attempt} ha fallado: {ex.Message}");
                await Task.Delay(_delayMilliseconds);
            }
        }
        throw new Exception("Todos los intentos han fallado.");

    }
}
