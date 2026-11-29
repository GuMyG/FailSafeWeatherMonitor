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
                    .Title("Choose a station:")
                    .AddChoices(stations));

            List<WeatherDataPoint> measurements = DatabaseService.GetMeasurements(selected);

            ShowMeasurements(selected, measurements);
            ShowTemperatureStats(selected, measurements);
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine("[red]Could not show statistics:[/]");
            AnsiConsole.WriteLine(ex.Message);
        }
    }

    private static void ShowStations(List<string> stations)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .Title("[bold]Weather stations[/]");

        table.AddColumn("[blue]Station[/]");

        foreach (string station in stations)
        {
            table.AddRow(station);
        }

        AnsiConsole.Write(table);
    }

    private static void ShowMeasurements(string station, List<WeatherDataPoint> measurements)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .Title($"[bold]Measurements for {station}[/]");

        table.AddColumn("[blue]Timestamp[/]");
        table.AddColumn("[blue]Temperature (°C)[/]");
        table.AddColumn("[blue]Humidity (%)[/]");
        table.AddColumn("[blue]Source[/]");

        foreach (WeatherDataPoint m in measurements)
        {
            table.AddRow(
                m.Timestamp.ToString("yyyy-MM-dd HH:mm"),
                m.Temperature.ToString("0.0"),
                m.Humidity.ToString("0.0"),
                m.DataSource);
        }

        AnsiConsole.Write(table);
    }

    private static void ShowTemperatureStats(string station, List<WeatherDataPoint> measurements)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .Title($"[bold]Temperature for {station}[/]");

        table.AddColumn("[red]Highest (°C)[/]");
        table.AddColumn("[aqua]Lowest (°C)[/]");
        table.AddColumn("[green]Average (°C)[/]");

        table.AddRow(
            measurements.Max(m => m.Temperature).ToString("0.0"),
            measurements.Min(m => m.Temperature).ToString("0.0"),
            measurements.Average(m => m.Temperature).ToString("0.0"));

        AnsiConsole.Write(table);
    }
}