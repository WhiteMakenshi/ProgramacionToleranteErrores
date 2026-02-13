using CircuitBreakerAPI;
using Polly.CircuitBreaker;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddHttpClient("JsonApi", client =>
{
    client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
}).AddPolicyHandler(Policies.GetCircuitBreakerPolicy());

builder.Services.AddHttpClient("AdvancedJsonApi", client =>
{
    client.BaseAddress = new Uri("https://jsonplaceholders.typicode.com/");
}).AddPolicyHandler(Policies.GetAdvancedCircuitBreakerPolicy());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/posts", async (IHttpClientFactory httpClientFactory) =>
{
    var client = httpClientFactory.CreateClient("JsonApi");

	try
	{
		var response = await client.GetAsync("posts");

		if (!response.IsSuccessStatusCode)
		{
			return Results.Problem($"Código HTTP: {(int)response.StatusCode}");
        }

		var content = await response.Content.ReadAsStringAsync();
		return Results.Ok(content);
    }
	catch (BrokenCircuitException)
	{
		return Results.Problem("Circuito abierto: el servicio está temporalmente bloqueado");
    }
	catch (Exception ex)
	{
        return Results.Problem($"Error inesperado: {ex.Message}");
    }
});

app.MapGet("/advancedposts", async (IHttpClientFactory httpClientFactory) =>
{
    var client = httpClientFactory.CreateClient("AdvancedJsonApi");

    try
    {
        var response = await client.GetAsync("posts");

        if (!response.IsSuccessStatusCode)
        {
            return Results.Problem($"Código HTTP: {(int)response.StatusCode}");
        }

        var content = await response.Content.ReadAsStringAsync();
        return Results.Ok(content);
    }
    catch (BrokenCircuitException)
    {
        return Results.Problem("Circuito abierto: el servicio está temporalmente bloqueado");
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error inesperado: {ex.Message}");
    }
});

app.Run();

