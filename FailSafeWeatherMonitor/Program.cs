using System.Globalization;
using FailSafeWeatherMonitor.Services;
using Spectre.Console;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

while (true)
{
    AnsiConsole.Clear();
    AnsiConsole.Write(new FigletText("FailSafe").Color(Color.Blue));
    AnsiConsole.Write(new Rule("[bold blue]WeatherMonitor[/]").LeftJustified());
    AnsiConsole.WriteLine();

    string choice = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("[bold]What do you want to do?[/]")
            .HighlightStyle(new Style(Color.Blue))
            .AddChoices(
                "Import historical data from file",
                "Fetch live data from API",
                "Show weather statistics",
                "Exit"));

    if (choice == "Exit")
        break;

    AnsiConsole.Clear();
    AnsiConsole.Write(new Rule($"[bold blue]{choice}[/]").LeftJustified());
    AnsiConsole.WriteLine();

    switch (choice)
    {
        case "Import historical data from file":
            FileImportService.ImportFromFile();
            break;
        case "Fetch live data from API":
            ApiService.FetchLiveData();
            break;
        case "Show weather statistics":
            StatisticsService.ShowStatistics();
            break;
    }

    AnsiConsole.MarkupLine("\n[grey]Press any key to go back to the menu...[/]");
    Console.ReadKey(true);
}

AnsiConsole.Clear();
AnsiConsole.MarkupLine("[bold blue]Goodbye![/]");