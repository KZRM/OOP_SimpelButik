
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Spectre.Console;
class productCalculator
{

    /// Dette er en meget simpel butiks simulerings app. 
    /// Jeg har valgt at prøve et GUI framework der hedder Spectre.Console, istedet for at lave det selv.

    const int priceForDiscount = 500;
    const decimal discountRate = 0.15m;
    const int largeOrderLimit = 50;
    static readonly List<Ware> AvailableWares = new List<Ware>
    {
        new Ware { Name = "Kaffekop", BasePrice = 49.95m },
        new Ware { Name = "Pølse", BasePrice = 29.50m },
        new Ware { Name = "Bog", BasePrice = 89.00m },
        new Ware { Name = "Mus", BasePrice = 149.00m },
        new Ware { Name = "Tastatur", BasePrice = 349.00m }
    };
    
    static void Main(string[] args)
    {

        while (true) /// Hoved-loop indtil afsluttet
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new Rule("[bold yellow]Ordre-system[/]").Centered());

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Vælg en handling:")
                    .AddChoices("Opret ny ordre", "Vis vareliste", "Afslut"));

            switch (choice)
            {
                case "Opret ny ordre":
                    CreateOrder();
                    break;
                case "Vis vareliste":
                    ShowWareList();
                    break;
                case "Afslut":
                    return;
            }
        }
    }

    static void ShowWareList()
    {
        var table = new Table().Title("[bold]Tilgængelige varer[/]");
        table.AddColumn("Vare");
        table.AddColumn("Pris");

        foreach (Ware ware in AvailableWares)
        {
            table.AddRow(ware.Name, $"[green]{ware.BasePrice:0.00} kr[/]");
        }

        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine("\n[grey]Tryk Enter for at gå tilbage...[/]");
        Console.ReadLine();
    }

    static void CreateOrder()
    {
        Customer customer = new();
        Order order = new();

        while (true)
        {
            List<string> wareChoices = AvailableWares.Select(w => w.Name).ToList();
            wareChoices.Add("Afslut ordre");

            string selectedName = SelectWareOrBack(wareChoices);

            if (selectedName is null || selectedName == "Afslut ordre")
            {
                break;
            }

            Ware selectedWare = FindWare(selectedName);

            int quantity = AnsiConsole.Prompt(
                new TextPrompt<int>("Indtast antal:")
                    .ValidationErrorMessage("[red]Indtast et gyldigt heltal[/]")
                    .Validate(q => q > 0
                        ? ValidationResult.Success()
                        : ValidationResult.Error("[red]Antal skal være større end 0[/]")));

            order.Lines.Add(new OrderLine { Ware = selectedWare, Quantity = quantity });
            AnsiConsole.MarkupLine($"[green]Tilføjet:[/] {quantity} x {selectedWare.Name}");
        }

        if (order.Lines.Count == 0)
        {
            AnsiConsole.MarkupLine("[grey]Ingen varer tilføjet — ordren annulleret.[/]");
            AnsiConsole.MarkupLine("\n[grey]Tryk Enter for at fortsætte...[/]");
            Console.ReadLine();
            return;
        }

        customer.Orders.Add(order);
        ShowOrderSummary(order);
    }

    static void ShowOrderSummary(Order order)
    {
        decimal basePrice = order.Lines.Sum(line => line.Ware.BasePrice * line.Quantity);
        bool hasDiscount = basePrice > priceForDiscount;
        decimal discount = hasDiscount ? basePrice * discountRate : 0;
        decimal discountPercentage = discountRate * 100;
        decimal totalPrice = basePrice - discount;
        bool isLargeOrder = order.Lines.Sum(line => line.Quantity) > largeOrderLimit;

        var table = new Table().Title("[bold]Ordreoversigt[/]");
        table.AddColumn("Vare");
        table.AddColumn("Antal");
        table.AddColumn("Pris i alt");

        foreach (OrderLine line in order.Lines)
        {
            table.AddRow(line.Ware.Name, line.Quantity.ToString(), $"{line.Ware.BasePrice * line.Quantity:0.00} kr");
        }

        AnsiConsole.Write(table);

        if (hasDiscount)
        {
            AnsiConsole.MarkupLine($"[yellow]Rabat: -{discount:0.00} kr[/]  ({discountPercentage}%)");
        }

        AnsiConsole.MarkupLine($"[bold green]Total: {totalPrice:0.00} kr[/]");
        AnsiConsole.MarkupLine(isLargeOrder ? "[bold]Betegnes som en stor ordre[/]" : "Betegnes som en almindelig ordre");

        AnsiConsole.MarkupLine("\n[grey]Tryk Enter for at fortsætte...[/]");
        Console.ReadLine();
    }

    static string SelectWareOrBack(List<string> choices)
    {
        int selectedIndex = 0;
        ConsoleKey pressedKey;

        do
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[bold]Vælg en vare[/] [grey](Backspace for at gå tilbage)[/]:");

            HighlightSelectedIndex();


            /// Tager bruger navigations input:
            ConsoleKeyInfo keyInfo = AnsiConsole.Console.Input.ReadKey(intercept: true).Value;
            pressedKey = keyInfo.Key;

            if (pressedKey == ConsoleKey.UpArrow)
            {
                selectedIndex = (selectedIndex - 1 + choices.Count) % choices.Count;
            }
            else if (pressedKey == ConsoleKey.DownArrow)
            {
                selectedIndex = (selectedIndex + 1) % choices.Count;
            }
            else if (pressedKey == ConsoleKey.Backspace)
            {
                return null;
            }

        } while (pressedKey != ConsoleKey.Enter);

        return choices[selectedIndex];

        void HighlightSelectedIndex()
        {
            for (int i = 0; i < choices.Count; i++) /// Markere selekteret choice.
            {
                if (i == selectedIndex)
                {
                    AnsiConsole.MarkupLine($"[invert]> {choices[i]}[/]");
                }
                else
                {
                    AnsiConsole.MarkupLine($"  {choices[i]}");
                }
            }
        }
    }

    static Ware FindWare(string name)
    {
        /// Checker om vare med navn eksistere (Ville have lavet med vareID, men opgaven specificerede navn)
        return AvailableWares.FirstOrDefault(ware => string.Equals(ware.Name, name, StringComparison.OrdinalIgnoreCase));
    }
}
class Customer
{
    public string name { get; set; }
    public string phoneNumber { get; set; }
    public string email { get; set; }
    public string address { get; set; }
    public List<Order> Orders { get; set; } = new List<Order>();
}
class Order
{
    public List<OrderLine> Lines { get; set; } = new List<OrderLine>();
}
class OrderLine
{
    public Ware Ware { get; set; }
    public int Quantity { get; set; }
}
class Ware
{
    public string Name { get; set; }
    public decimal BasePrice { get; set; }
}