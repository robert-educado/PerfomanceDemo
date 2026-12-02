var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => "Performance Demo");

app.MapGet("/heavy", () =>
{
    double result = 0;

    for (int i = 0; i < 10_000_000; i++)
    {
        result += Math.Sqrt(i);
    }

    return new
    {
        Result = result,
        // Vi returnerar även instansens namn för att kunna
        // demonstrera hur anrop fördelas mellan olika instanser.
        Instance = Environment.MachineName
    };
});

app.Run();
