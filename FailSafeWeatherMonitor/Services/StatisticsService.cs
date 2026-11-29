using FailSafeWeatherMonitor.Models;
using Spectre.Console;

namespace FailSafeWeatherMonitor.Services;

public static class StatisticsService
{
    public static void ShowStatistics()
    {
        try
        {
            List<string> stations = DatabaseService.GetStationNames();

            if (stations.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]There is no data yet. Import from the file or the API first.[/]");
                return;
            }

            ShowStations(stations);

            string selected = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold]Choose a station to see its measurements:[/]")
                    .HighlightStyle(new Style(Color.Blue))
                    .UseConverter(DisplayName)
                    .AddChoices(stations));

            List<WeatherDataPoint> measurements = DatabaseService.GetMeasurements(selected);

            AnsiConsole.Clear();
            AnsiConsole.Write(new Rule($"[bold blue]{DisplayName(selected)}[/]").LeftJustified());
            AnsiConsole.WriteLine();

            ShowMeasurements(measurements);
            ShowTemperatureStats(measurements);
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine("[red]Could not show statistics:[/]");
            AnsiConsole.WriteLine(ex.Message);
        }
    }

    private static string DisplayName(string station)
    {
        return station.Replace("_", " ");
    }

    private static void ShowStations(List<string> stations)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .Title("[bold]Weather stations[/]");

        table.AddColumn("[blue]Station[/]");

        foreach (string station in stations)
        {
            table.AddRow(DisplayName(station));
        }

        AnsiConsole.Write(table);
    }

    private static void ShowMeasurements(List<WeatherDataPoint> measurements)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .Title("[bold]Measurements[/]");

        table.AddColumn("[blue]Timestamp[/]");
        table.AddColumn(new TableColumn("[blue]Temperature (°C)[/]").RightAligned());
        table.AddColumn(new TableColumn("[blue]Humidity (%)[/]").RightAligned());
        table.AddColumn("[blue]Source[/]");

        foreach (WeatherDataPoint m in measurements)
        {
            string temperature = m.Temperature.ToString("0.0");

            if (m.Temperature < 0)
                temperature = $"[aqua]{temperature}[/]";

            table.AddRow(
                m.Timestamp.ToString("yyyy-MM-dd HH:mm"),
                temperature,
                m.Humidity.ToString("0.0"),
                m.DataSource);
        }

        AnsiConsole.Write(table);
    }

    private static void ShowTemperatureStats(List<WeatherDataPoint> measurements)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .Title("[bold]Temperature statistics[/]");

        table.AddColumn(new TableColumn("[blue]Measurements[/]").RightAligned());
        table.AddColumn(new TableColumn("[red]Highest (°C)[/]").RightAligned());
        table.AddColumn(new TableColumn("[aqua]Lowest (°C)[/]").RightAligned());
        table.AddColumn(new TableColumn("[green]Average (°C)[/]").RightAligned());

        table.AddRow(
            measurements.Count.ToString(),
            measurements.Max(m => m.Temperature).ToString("0.0"),
            measurements.Min(m => m.Temperature).ToString("0.0"),
            measurements.Average(m => m.Temperature).ToString("0.0"));

        AnsiConsole.Write(table);
    }
}