using Spectre.Console;
using System;
using System.Reflection.Metadata;
using System.Text.Json;

class Opgave4
{
    static List<Employee> Employees = new List<Employee>();

    /// Polymorfi ses i foreach-loopet, hvor CalculateSalary() og Description()
    /// kaldes gennem en Employee-reference, men opfører sig forskelligt afhængigt af objektets type.
    ///
    /// Uden virtual og override ville Employee-versionerne blive kaldt.
    ///
    /// Svar på kontrolspørgsmål:
    /// Nej, fordi bonusmetoderne har forskellige parametre og ikke bruger arv. Derfor bruges overload.
    
    public static void Run()
    {
        try
        {
            Employees = LoadEmployees();
        }
        catch (IOException ex)
        {
            ShowDataError(ex.Message);
            return;
        }
        catch (JsonException ex)
        {
            ShowDataError(ex.Message);
            return;
        }

        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new Rule("[bold yellow]Opgave 4 - Medarbejdere[/]").Centered());

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Vælg en handling:")
                    .AddChoices(
                        "Vis medarbejdere og løn",
                        "Vis bonusberegninger",
                        "Tilbage"));

            switch (choice)
            {
                case "Vis medarbejdere og løn":
                    ShowEmployees();
                    break;
                case "Vis bonusberegninger":
                    ShowBonusCalculations();
                    break;
                case "Tilbage":
                    return;
            }
        }
    }

    static List<Employee> LoadEmployees()
    {
        string filePath = Path.Combine(
            AppContext.BaseDirectory,
            "Data",
            "employees.json");

        string json = File.ReadAllText(filePath);

        JsonSerializerOptions options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        return JsonSerializer.Deserialize<List<Employee>>(json, options)
            ?? new List<Employee>();
    }

    static void ShowDataError(string message)
    {
        AnsiConsole.Clear();
        AnsiConsole.MarkupLine("[bold red]Medarbejderdata kunne ikke indlæses.[/]");
        AnsiConsole.WriteLine(message);
        WaitForInput();
    }

    static void ShowEmployees()
    {
        AnsiConsole.Clear();

        var table = new Table().Title("[bold]Medarbejdere[/]");
        table.AddColumn("Medarbejdernummer");
        table.AddColumn("Ansættelsesdato");
        table.AddColumn("Beskrivelse");
        table.AddColumn("Løn");

        decimal totalSalary = 0m;

        foreach (Employee employee in Employees)
        {
            decimal salary = employee.CalculateSalary();
            string description = employee.Description();

            table.AddRow(
                employee.EmployeeId,
                employee.HireDate.ToString("dd-MM-yyyy"),
                description,
                $"[green]{salary:0.00} kr.[/]");

            totalSalary += salary;
        }

        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine($"\n[bold green]Samlet lønsum: {totalSalary:0.00} kr.[/]");
        WaitForInput();
    }

    static void ShowBonusCalculations()
    {
        AnsiConsole.Clear();

        SalaryCalculator calculator = new SalaryCalculator();
        decimal baseSalary = 30000m;

        var table = new Table().Title("[bold]Overload af CalculateBonus[/]");
        table.AddColumn("Kald");
        table.AddColumn("Resultat");

        table.AddRow("CalculateBonus(30000)", $"{calculator.CalculateBonus(baseSalary):0.00} kr.");
        table.AddRow("CalculateBonus(30000, 10)", $"{calculator.CalculateBonus(baseSalary, 10m):0.00} kr.");
        table.AddRow("CalculateBonus(30000, 10, 5)", $"{calculator.CalculateBonus(baseSalary, 10m, 5):0.00} kr.");

        AnsiConsole.Write(table);
        WaitForInput();
    }

    static void WaitForInput()
    {
        AnsiConsole.MarkupLine("\n[grey]Tryk Enter for at gå tilbage...[/]");
        Console.ReadLine();
    }
}
