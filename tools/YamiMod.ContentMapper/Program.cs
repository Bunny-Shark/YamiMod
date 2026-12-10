using System.Text.Json;
using YamiMod.ContentMapper;

var cardsPath = FindContentFile();
if (cardsPath is null)
{
    Console.Error.WriteLine("content/cards.json not found. Run from the repository root or a subfolder.");
    return 1;
}

Console.WriteLine($"Loading {cardsPath}");

JsonDocument document;
try
{
    document = JsonDocument.Parse(File.ReadAllText(cardsPath));
}
catch (JsonException ex)
{
    Console.Error.WriteLine($"Invalid JSON: {ex.Message}");
    return 1;
}

var cards = new CardMapper().MapAll(document.RootElement.GetProperty("cards"));
document.Dispose();

Console.WriteLine($"Mapped {cards.Count} cards");

var report = ContentValidator.Validate(cards);

if (report.Errors.Count > 0)
{
    Console.WriteLine($"FAILED: {report.Errors.Count} error(s)");
    foreach (var error in report.Errors)
    {
        Console.WriteLine("  - " + error);
    }

    return 1;
}

Console.WriteLine("OK: content maps cleanly, 8.6 vectors and target set verified");
return 0;

static string? FindContentFile()
{
    var directory = new DirectoryInfo(AppContext.BaseDirectory);

    while (directory is not null)
    {
        var candidate = Path.Combine(directory.FullName, "content", "cards.json");
        if (File.Exists(candidate))
        {
            return candidate;
        }

        directory = directory.Parent;
    }

    return null;
}
