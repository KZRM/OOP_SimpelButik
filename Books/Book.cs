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
