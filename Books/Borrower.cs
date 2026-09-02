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