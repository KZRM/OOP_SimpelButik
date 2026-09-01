using System;
using System.Collections.Generic;
using Spectre.Console;

class Opgave3
{
    public static void Run()
    {
        List<Book> books = new List<Book>
        {
            new Book("1984", "George Orwell", "9788711539329", 1949),
            new Book("Fahrenheit 451", "Ray Bradbury", "9780345342966", 1953),
            new Book("Dune", "Frank Herbert", "9780441172719", 1965),
            new Book("The Hobbit", "J.R.R. Tolkien", "9780261102217", 1937),
            new Book("Neuromancer", "William Gibson", "9780441569595", 1984),
            new Book("The Martian", "Andy Weir", "9780553418026", 2014)
        };

        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new Rule("[bold yellow]Opgave 3 - Bibliotekssystem[/]").Centered());

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Vælg en handling:")
                    .AddChoices(
                        "Vis alle bøger",
                        "Søg efter bog",
                        "Lån bog",
                        "Aflever bog",
                        "Tilbage"));

            switch (choice)
            {
                case "Vis alle bøger":
                    ShowAllBooks(books);
                    break;

                case "Søg efter bog":
                    SearchForBook(books);
                    break;

                case "Lån bog":
                    BorrowBook(books);
                    break;

                case "Aflever bog":
                    ReturnBook(books);
                    break;

                case "Tilbage":
                    return;
            }
        }
    }

    static void ShowAllBooks(List<Book> books)
    {
        AnsiConsole.Clear();

        var table = new Table().Title("[bold]Alle bøger[/]");
        table.AddColumn("Titel");
        table.AddColumn("Forfatter");
        table.AddColumn("ISBN");
        table.AddColumn("Status");

        foreach (Book book in books)
        {
            table.AddRow(
                book.Title,
                book.Author,
                book.Isbn,
                book.IsBorrowed ? "[red]Udlånt[/]" : "[green]Ledig[/]");
        }

        AnsiConsole.Write(table);

        WaitForInput();
    }

    static void SearchForBook(List<Book> books)
    {
        AnsiConsole.Clear();

        string search = AnsiConsole.Ask<string>("Søg efter titel:");

        List<Book> foundBooks = new List<Book>();

        foreach (Book book in books)
        {
            if (book.Title.Contains(search, StringComparison.OrdinalIgnoreCase))
            {
                foundBooks.Add(book);
            }
        }

        if (foundBooks.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]Ingen bøger fundet.[/]");
            WaitForInput();
            return;
        }

        var table = new Table().Title("[bold]Søgeresultat[/]");
        table.AddColumn("Titel");
        table.AddColumn("Forfatter");
        table.AddColumn("ISBN");
        table.AddColumn("Status");

        foreach (Book book in foundBooks)
        {
            table.AddRow(
                book.Title,
                book.Author,
                book.Isbn,
                book.IsBorrowed ? "[red]Udlånt[/]" : "[green]Ledig[/]");
        }

        AnsiConsole.Write(table);

        WaitForInput();
    }

    static void BorrowBook(List<Book> books)
    {
        AnsiConsole.Clear();

        string isbn = AnsiConsole.Ask<string>("Indtast ISBN:");

        try
        {
            Book book = FindBookByIsbn(books, isbn);

            book.CheckOut();

            AnsiConsole.MarkupLine($"[green]Du har lånt '{book.Title}'.[/]");
        }
        catch (ArgumentException ex)
        {
            AnsiConsole.MarkupLine($"[red]{ex.Message}[/]");
        }
        catch (InvalidOperationException ex)
        {
            AnsiConsole.MarkupLine($"[red]{ex.Message}[/]");
        }

        WaitForInput();
    }

    static void ReturnBook(List<Book> books)
    {
        AnsiConsole.Clear();

        string isbn = AnsiConsole.Ask<string>("Indtast ISBN:");

        try
        {
            Book book = FindBookByIsbn(books, isbn);

            book.Return();

            AnsiConsole.MarkupLine($"[green]'{book.Title}' er afleveret.[/]");
        }
        catch (ArgumentException ex)
        {
            AnsiConsole.MarkupLine($"[red]{ex.Message}[/]");
        }
        catch (InvalidOperationException ex)
        {
            AnsiConsole.MarkupLine($"[red]{ex.Message}[/]");
        }

        WaitForInput();
    }

    static Book FindBookByIsbn(List<Book> books, string isbn)
    {
        foreach (Book book in books)
        {
            if (book.Isbn == isbn)
            {
                return book;
            }
        }

        throw new ArgumentException($"Der findes ingen bog med ISBN '{isbn}'.");
    }

    static void WaitForInput()
    {
        AnsiConsole.MarkupLine("\n[grey]Tryk Enter for at fortsætte...[/]");
        Console.ReadLine();
    }
}