var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Symulacja asynchronicznego pobierania nazwy użytkownika (1 sekunda)
async Task<string> GetUserNameAsync()
{
    await Task.Delay(1000);
    return "Jan Kowalski";
}

// Symulacja asynchronicznego pobierania liczby zamówień (1 sekunda)
async Task<int> GetOrdersCountAsync()
{
    await Task.Delay(1000);
    return 15;
}

// Endpoint 1: Pobieranie sekwencyjne (kolejno) -> czas ok. 2000 ms
app.MapGet("/sequential", async () =>
{
    var userName = await GetUserNameAsync();
    var ordersCount = await GetOrdersCountAsync();

    return Results.Ok(new
    {
        UserName = userName,
        OrdersCount = ordersCount
    });
});

// Endpoint 2: Pobieranie współbieżne (jednoczesne) -> czas ok. 1000 ms
app.MapGet("/concurrent", async () =>
{
    // Uruchamiamy oba zadania jednocześnie (nie używamy tu jeszcze await)
    var userNameTask = GetUserNameAsync();
    var ordersCountTask = GetOrdersCountAsync();

    // Czekamy nieblokująco na zakończenie obu operacji
    await Task.WhenAll(userNameTask, ordersCountTask);

    return Results.Ok(new
    {
        UserName = userNameTask.Result, // Lub await userNameTask (zadanie jest już zakończone)
        OrdersCount = ordersCountTask.Result
    });
});

app.Run();