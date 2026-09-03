namespace CarRental;

class Rental
{
    private DateTime _startDate;
    private DateTime? _endDate;
    private decimal? _totalPrice;
    private readonly Customer _customer; /// Ref til klasse, Tæt kobling.
    private readonly Car _car;  /// Abstrakt - løs
    private readonly IReceiptSender _receiptSender; /// Interface - løs kobling. - Så vi både kan bruge Mail og Telf til receipt.

    public Rental(
        DateTime startDate,
        Customer customer,
        Car car,
        IReceiptSender receiptSender)
    {
        _startDate = startDate;
        _customer = customer;
        _car = car;
        _receiptSender = receiptSender;

        _car.Rent();
    }

    public DateTime StartDate
    {
        get { return _startDate; }
    }

    public DateTime? EndDate
    {
        get { return _endDate; }
    }

    public decimal? TotalPrice
    {
        get { return _totalPrice; }
    }

    public Customer Customer
    {
        get { return _customer; }
    }

    public Car Car
    {
        get { return _car; }
    }

    public void SendReceipt()
    {
        string text =
            $"Kvittering til {Customer.Name}: Bil {Car.RegistrationNumber}, " +
            $"startdato {StartDate:dd-MM-yyyy}, dagspris {Car.DailyPrice:0.00} kr.";

        _receiptSender.Send(text);
    }

    public decimal ReturnCar(DateTime endDate, int newMileage)
    {
        if (EndDate is not null)
        {
            throw new InvalidOperationException("Udlejningen er allerede afsluttet.");
        }

        if (endDate.Date < StartDate.Date)
        {
            throw new ArgumentException(
                "Slutdatoen må ikke være før startdatoen.");
        }

        Car.Return(newMileage);
        _endDate = endDate;
        int numberOfDays = Math.Max(
            1,
            (endDate.Date - StartDate.Date).Days);

        decimal totalPrice = numberOfDays * Car.DailyPrice;
        _totalPrice = totalPrice;

        return totalPrice;
    }
}
