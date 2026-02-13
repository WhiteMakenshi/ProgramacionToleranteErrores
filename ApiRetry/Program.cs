using Polly;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddHttpClient("MetalCodeApi", client =>
{
    client.BaseAddress = new Uri("https://metalcode.io");

}).AddPolicyHandler(GetRetryPolicy());

builder.Services.AddHttpClient("MetalCodeSimpleMode", client =>
{
    client.BaseAddress = new Uri("https://metalcode2.io");

}).AddTransientHttpErrorPolicy(policyBuilder =>
{
    return policyBuilder.WaitAndRetryAsync(5, attempt => TimeSpan.FromSeconds(2),
        onRetry: (response, time, attempt, context) =>
        {
            Console.WriteLine($"Reintento número {attempt}");
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/checkstatus", async (IHttpClientFactory httpClientFactory) =>
{
    var client = httpClientFactory.CreateClient("MetalCodeApi");

    try
    {
        Console.WriteLine("Haciendo solicitud a API externa");

        var response = await client.GetAsync("cursos");

        if (!response.IsSuccessStatusCode)
        {
            return Results.Problem($"API externa falló con código: {response.StatusCode}");
        }

        var content = await response.Content.ReadAsStringAsync();
        return Results.Ok($"Respuesta externa: {content}");
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error al llamar a la API externa: {ex.Message}");
    }
});

app.MapGet("/checkstatussimplemode", async (IHttpClientFactory httpClientFactory) =>
{
    var client = httpClientFactory.CreateClient("MetalCodeSimpleMode");

    try
    {
        Console.WriteLine("Haciendo solicitud a API externa");

        var response = await client.GetAsync("cursos");

        if (!response.IsSuccessStatusCode)
        {
            return Results.Problem($"API externa falló con código: {response.StatusCode}");
        }

        var content = await response.Content.ReadAsStringAsync();
        return Results.Ok($"Respuesta externa: {content}");
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error al llamar a la API externa: {ex.Message}");
    }
});

app.Run();

IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
    return Policy.Handle<HttpRequestException>()
        .OrResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
        .WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: attempt => TimeSpan.FromSeconds(3),
            onRetry: (result, time, attempt, context) =>
            {
                if (result.Exception != null)
                {
                    Console.WriteLine($"Excepción: {result.Exception.Message}");
                }
                else
                {
                    Console.WriteLine($"Código HTTP fallido: {result.Result.StatusCode}");
                }

                Console.WriteLine($"Reintento {attempt} después de {time.TotalSeconds}s...\n");
            }
        );
}