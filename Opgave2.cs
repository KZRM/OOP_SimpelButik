using System;
using Spectre.Console;

class Opgave2
{
    public static void Run()
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(new Rule("[bold yellow]Opgave 2 - Skolebibliotek[/]").Centered());

        Book book1 = new Book(
            "1984",
            "George Orwell",
            "9788711539329",
            1949);

        Book book2 = new Book(
            "Fahrenheit 451",
            "Ray Bradbury",
            "9780345342966",
            1953);

        Book book3 = new Book(
            "Kladdehæfte om løs kobling",
            "Ukendt Forfatter");

        Borrower borrower1 = new Borrower(
            "Amina Hansen",
            "L-1001");

        Borrower borrower2 = new Borrower(
            "Mikkel Poulsen",
            "L-1002");

        book1.CheckOut();
        borrower1.BorrowBook();

        var bookTable = new Table().Title("[bold]Bøger[/]");
        bookTable.AddColumn("Titel");
        bookTable.AddColumn("Forfatter");
        bookTable.AddColumn("ISBN");
        bookTable.AddColumn("Udgivelsesår");
        bookTable.AddColumn("Status");

        bookTable.AddRow(
            book1.Title,
            book1.Author,
            book1.Isbn,
            book1.PublicationYear.ToString(),
            book1.IsOnLoan ? "[yellow]Udlånt[/]" : "[green]På hylden[/]");

        bookTable.AddRow(
            book2.Title,
            book2.Author,
            book2.Isbn,
            book2.PublicationYear.ToString(),
            book2.IsOnLoan ? "[yellow]Udlånt[/]" : "[green]På hylden[/]");

        bookTable.AddRow(
            book3.Title,
            book3.Author,
            book3.Isbn,
            book3.PublicationYear == 0 ? "Ukendt" : book3.PublicationYear.ToString(),
            book3.IsOnLoan ? "[yellow]Udlånt[/]" : "[green]På hylden[/]");

        AnsiConsole.Write(bookTable);

        AnsiConsole.WriteLine();

        var borrowerTable = new Table().Title("[bold]Lånere[/]");
        borrowerTable.AddColumn("Navn");
        borrowerTable.AddColumn("Lånernummer");
        borrowerTable.AddColumn("Antal lånte bøger");

        borrowerTable.AddRow(
            borrower1.Name,
            borrower1.BorrowerNumber,
            borrower1.NumberOfBooksLoaned.ToString());

        borrowerTable.AddRow(
            borrower2.Name,
            borrower2.BorrowerNumber,
            borrower2.NumberOfBooksLoaned.ToString());

        AnsiConsole.Write(borrowerTable);

        AnsiConsole.WriteLine();

        try
        {
            book1.CheckOut();
        }
        catch (InvalidOperationException ex)
        {
            AnsiConsole.MarkupLine($"[red]Fejl fanget:[/] {ex.Message}");
        }

        AnsiConsole.MarkupLine("\n[grey]Tryk Enter for at gå tilbage...[/]");
        Console.ReadLine();
    }
}

class Book
{
    private string _title;
    private string _author;
    private string _isbn;
    private int _publicationYear;
    private bool _isOnLoan;

    public Book(string title, string author, string isbn, int publicationYear)
    {
        Title = title;
        Author = author;
        _isbn = isbn;
        _publicationYear = publicationYear;
        _isOnLoan = false;
    }

    public Book(string title, string author)
        : this(title, author, "ukendt", 0)
    {
    }

    public string Title
    {
        get
        {
            return _title;
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Titel må ikke være tom.");
            }

            _title = value;
        }
    }

    public string Author
    {
        get
        {
            return _author;
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Forfatter må ikke være tom.");
            }

            _author = value;
        }
    }

    public string Isbn
    {
        get
        {
            return _isbn;
        }
    }

    public int PublicationYear
    {
        get
        {
            return _publicationYear;
        }
    }

    public bool IsOnLoan
    {
        get
        {
            return _isOnLoan;
        }
    }

    public bool IsBorrowed
    {
        get
        {
            return _isOnLoan;
        }
    }

    public void CheckOut()
    {
        if (_isOnLoan)
        {
            throw new InvalidOperationException($"Bogen '{_title}' er allerede udlånt.");
        }

        _isOnLoan = true;
    }

    public void Return()
    {
        if (!_isOnLoan)
        {
            throw new InvalidOperationException($"Bogen '{_title}' er ikke udlånt.");
        }

        _isOnLoan = false;
    }
}

class Borrower
{
    private string _name;
    private string _borrowerNumber;
    private int _numberOfBooksLoaned;

    public Borrower(string name, string borrowerNumber)
    {
        this.Name = name;
        this._borrowerNumber = borrowerNumber;
        this._numberOfBooksLoaned = 0;
    }

    public string Name
    {
        get
        {
            return _name;
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Navn må ikke være tomt.");
            }

            _name = value;
        }
    }

    public string BorrowerNumber
    {
        get
        {
            return _borrowerNumber;
        }
    }

    public int NumberOfBooksLoaned
    {
        get
        {
            return _numberOfBooksLoaned;
        }
    }

    public void BorrowBook()
    {
        _numberOfBooksLoaned++;
    }

    public void ReturnBook()
    {
        if (_numberOfBooksLoaned > 0)
        {
            _numberOfBooksLoaned--;
        }
    }
}