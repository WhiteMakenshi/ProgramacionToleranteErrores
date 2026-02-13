using Polly.Timeout;
using TimeoutAPI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddTransient<Policies>();
builder.Services.AddTransient<SlowOperation>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/timeout", async (Policies policy, SlowOperation slowOperation) =>
{
	try
	{
		await policy.TimeoutPolicy(20).ExecuteAsync(async (cancelationToken) =>
		{
			await slowOperation.Execute(cancelationToken);
			
        }, CancellationToken.None);

        return Results.Ok("Operación completada exitosamente.");
    }
	catch (TimeoutRejectedException)
	{
		return Results.Problem("La operación ha excedido el tiempo permitido.");
	}
});

app.Run();
