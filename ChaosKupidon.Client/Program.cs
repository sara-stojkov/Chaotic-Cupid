using Microsoft.AspNetCore.SignalR.Client;

const string SERVER_URL = "http://localhost:5261/cupidHub";

var connection = new HubConnectionBuilder()
    .WithUrl(SERVER_URL)
    .WithAutomaticReconnect()
    .Build();

string? currentUsername = null;
bool isWaitingForConfirmation = false;

connection.On<string>("RegistrationSuccess", username =>
{
    currentUsername = username;
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\n✓ Registered as '{username}'. Waiting for love letters...");
    Console.WriteLine("  Tip: type /block <username> at any time to block someone.");
    Console.ResetColor();
});

connection.On<string>("RegistrationFailed", error =>
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\n✗ Registration failed: {error}");
    Console.ResetColor();
    Environment.Exit(1);
});

connection.On<string, string, int, string?, string>(
    "ReceiveLetter",
    (senderUsername, city, age, phoneNumber, message) =>
    {
        isWaitingForConfirmation = true;

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("\n╔══════════════════════════════════════╗");
        Console.WriteLine("║         💌  LOVE LETTER ARRIVED      ║");
        Console.WriteLine("╚══════════════════════════════════════╝");
        Console.ResetColor();

        Console.WriteLine($"  From    : {senderUsername}");
        Console.WriteLine($"  City    : {city}");
        Console.WriteLine($"  Age     : {age}");

        if (phoneNumber != null)
            Console.WriteLine($"  Phone   : {phoneNumber}");

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"  Message : \"{message}\"");
        Console.ResetColor();

        Console.WriteLine("\n  Press ENTER to confirm you've read this letter...");
    });

connection.On<string, bool>("BlockResult", (username, success) =>
{
    if (success)
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine($"\n⊘ '{username}' has been blocked.");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n✗ Could not block '{username}' — user not found.");
    }
    Console.ResetColor();
});

Console.WriteLine("Connecting to Cupid server...");
try
{
    await connection.StartAsync();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Connected!\n");
    Console.ResetColor();
}
catch
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("✗ Could not connect to server. Is it running?");
    Console.ResetColor();
    return;
}

string username = PromptString("Enter your username");
string city = PromptString("Enter your city");
int age = PromptPositiveInt("Enter your age");
string phone = PromptString("Enter your phone number");

await connection.InvokeAsync("InitSinglePerson", username, city, age, phone);

while (true)
{
    var input = Console.ReadLine()?.Trim() ?? string.Empty;

    if (isWaitingForConfirmation && input == string.Empty)
    {
        isWaitingForConfirmation = false;
        await connection.InvokeAsync("ConfirmReceived");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("✓ Letter confirmed. Waiting for the next one...");
        Console.ResetColor();
        continue;
    }

    if (input.StartsWith("/block "))
    {
        var target = input[7..].Trim();
        if (string.IsNullOrEmpty(target))
        {
            Console.WriteLine("Usage: /block <username>");
            continue;
        }
        if (currentUsername == null)
        {
            Console.WriteLine("You must be registered first.");
            continue;
        }
        await connection.InvokeAsync("BlockUser", currentUsername, target);
        continue;
    }

    if (isWaitingForConfirmation)
        Console.WriteLine("  Please press ENTER to confirm the letter first.");
}

static string PromptString(string prompt)
{
    while (true)
    {
        Console.Write($"{prompt}: ");
        var value = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(value))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("  ✗ This field cannot be empty.");
            Console.ResetColor();
            continue;
        }

        return value;
    }
}

static int PromptPositiveInt(string prompt)
{
    while (true)
    {
        Console.Write($"{prompt}: ");
        var raw = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(raw))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("  ✗ This field cannot be empty.");
            Console.ResetColor();
            continue;
        }

        if (!int.TryParse(raw, out int value) || value <= 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("  ✗ Please enter a valid positive number.");
            Console.ResetColor();
            continue;
        }

        return value;
    }
}