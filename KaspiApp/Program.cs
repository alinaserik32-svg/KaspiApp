
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.NumberHandling =
        JsonNumberHandling.AllowReadingFromString;
});

var app = builder.Build();

// HTML және CSS файлдарын браузерге көрсету
app.UseDefaultFiles();
app.UseStaticFiles();

// Басты бет - Login интерфейсі
app.MapGet("/", () =>
{
    var filePath = Path.Combine(
        app.Environment.WebRootPath ?? "wwwroot",
        "login.html"
    );

    if (!File.Exists(filePath))
        return Results.NotFound("login.html файлы табылмады");

    return Results.Content(
        File.ReadAllText(filePath),
        "text/html"
    );
});

// API серверінің жағдайын тексеру
app.MapGet("/api/status", () => Results.Ok(new
{
    message = "KaspiApp API сервері жұмыс істеп тұр",
    status = "OK"
}));

// Шоттардың тізімі
app.MapGet("/api/accounts", () =>
{
    lock (Db.Sync)
        return Results.Ok(
            Db.Accounts.Values.OrderBy(a => a.Id).ToList()
        );
});

// Бір шотты табу
app.MapGet("/api/accounts/{id:int}", (int id) =>
{
    lock (Db.Sync)
    {
        return Db.Accounts.TryGetValue(id, out var acc)
            ? Results.Ok(acc)
            : Results.NotFound(new { message = "Шот табылмады" });
    }
});

// Жаңа шот ашу
app.MapPost("/api/accounts", (AccountCreate dto) =>
{
    if (string.IsNullOrWhiteSpace(dto.Owner) ||
        string.IsNullOrWhiteSpace(dto.Phone))
        return Results.BadRequest(new
        {
            message = "Owner және Phone міндетті"
        });

    lock (Db.Sync)
    {
        var acc = new Account
        {
            Id = ++Db.NextAccountId,
            Owner = dto.Owner,
            Phone = dto.Phone,
            Balance = dto.Balance
        };

        Db.Accounts[acc.Id] = acc;

        return Results.Created($"/api/accounts/{acc.Id}", acc);
    }
});

// Шотты жаңарту
app.MapPut("/api/accounts/{id:int}", (int id, AccountUpdate dto) =>
{
    if (string.IsNullOrWhiteSpace(dto.Owner) ||
        string.IsNullOrWhiteSpace(dto.Phone))
        return Results.BadRequest(new
        {
            message = "Owner және Phone міндетті"
        });

    lock (Db.Sync)
    {
        if (!Db.Accounts.TryGetValue(id, out var acc))
            return Results.NotFound(new
            {
                message = "Шот табылмады"
            });

        acc.Owner = dto.Owner;
        acc.Phone = dto.Phone;

        return Results.Ok(acc);
    }
});

// Шотты жою
app.MapDelete("/api/accounts/{id:int}", (int id) =>
{
    lock (Db.Sync)
    {
        return Db.Accounts.Remove(id)
            ? Results.NoContent()
            : Results.NotFound(new
            {
                message = "Шот табылмады"
            });
    }
});

// Аударым жасау
app.MapPost("/api/transfers", (TransferCreate dto) =>
{
    if (dto.Amount <= 0)
        return Results.BadRequest(new
        {
            message = "Сома 0-ден үлкен болуы керек"
        });

    if (dto.FromAccountId == dto.ToAccountId)
        return Results.BadRequest(new
        {
            message = "Бір шотқа аударуға болмайды"
        });

    lock (Db.Sync)
    {
        if (!Db.Accounts.TryGetValue(dto.FromAccountId, out var from))
            return Results.NotFound(new
            {
                message = "Жіберуші шот табылмады"
            });

        if (!Db.Accounts.TryGetValue(dto.ToAccountId, out var to))
            return Results.NotFound(new
            {
                message = "Алушы шот табылмады"
            });

        if (from.Balance < dto.Amount)
            return Results.BadRequest(new
            {
                message = "Баланс жеткіліксіз"
            });

        from.Balance -= dto.Amount;
        to.Balance += dto.Amount;

        var transfer = new Transfer
        {
            Id = ++Db.NextTransferId,
            FromAccountId = from.Id,
            ToAccountId = to.Id,
            Amount = dto.Amount,
            CreatedAt = DateTime.UtcNow
        };

        Db.Transfers[transfer.Id] = transfer;

        return Results.Created(
            $"/api/transfers/{transfer.Id}",
            transfer
        );
    }
});

// Аударымдар тізімі
app.MapGet("/api/transfers", () =>
{
    lock (Db.Sync)
        return Results.Ok(Db.Transfers.Values.ToList());
});

// Бір аударымды табу
app.MapGet("/api/transfers/{id:int}", (int id) =>
{
    lock (Db.Sync)
    {
        return Db.Transfers.TryGetValue(id, out var transfer)
            ? Results.Ok(transfer)
            : Results.NotFound(new
            {
                message = "Аударым табылмады"
            });
    }
});

// Серверді іске қосу
app.Run("http://localhost:5000");

// Модельдер
class Account
{
    public int Id { get; set; }
    public string Owner { get; set; } = "";
    public string Phone { get; set; } = "";
    public decimal Balance { get; set; }
}

class Transfer
{
    public int Id { get; set; }
    public int FromAccountId { get; set; }
    public int ToAccountId { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
}

class AccountCreate
{
    public string Owner { get; set; } = "";
    public string Phone { get; set; } = "";
    public decimal Balance { get; set; }
}

class AccountUpdate
{
    public string Owner { get; set; } = "";
    public string Phone { get; set; } = "";
}

class TransferCreate
{
    public int FromAccountId { get; set; }
    public int ToAccountId { get; set; }
    public decimal Amount { get; set; }
}

// Уақытша деректер базасы
static class Db
{
    public static readonly object Sync = new();

    public static int NextAccountId = 1002;
    public static int NextTransferId = 0;

    public static readonly Dictionary<int, Account> Accounts = new()
    {
        [1001] = new Account
        {
            Id = 1001,
            Owner = "Aruzhan",
            Phone = "700000001",
            Balance = 100000
        },

        [1002] = new Account
        {
            Id = 1002,
            Owner = "Bekzat",
            Phone = "700000002",
            Balance = 50000
        }
    };

    public static readonly Dictionary<int, Transfer> Transfers = new();
}
