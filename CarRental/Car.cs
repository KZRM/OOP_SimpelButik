namespace CarRental;

abstract class Car
{
    private string _registrationNumber;
    private string _brand;
    private string _model;
    private int _mileage;
    private decimal _dailyPrice;
    private bool _isRented;

    protected Car(
        string registrationNumber,
        string brand,
        string model,
        int mileage,
        decimal dailyPrice)
    {
        _registrationNumber = registrationNumber;
        _brand = brand;
        _model = model;
        _mileage = mileage;
        _dailyPrice = dailyPrice;
        _isRented = false;
    }

    public string RegistrationNumber
    {
        get { return _registrationNumber; }
    }

    public string Brand
    {
        get { return _brand; }
    }

    public string Model
    {
        get { return _model; }
    }

    public int Mileage
    {
        get { return _mileage; }
    }

    public decimal DailyPrice
    {
        get { return _dailyPrice; }
    }

    public bool IsRented
    {
        get { return _isRented; }
    }

    public string ShowBasicInfo()
    {
        return $"{RegistrationNumber}: {Brand} {Model}, {Mileage:N0} km";
    }

    public void Rent()
    {
        if (IsRented)
        {
            throw new InvalidOperationException(
                $"Bilen {RegistrationNumber} er allerede udlejet.");
        }

        _isRented = true;
    }

    public void Return(int newMileage)
    {
        if (newMileage < Mileage)
        {
            throw new ArgumentException(
                "Den nye kilometerstand må ikke være lavere end den nuværende.");
        }

        _mileage = newMileage;
        _isRented = false;
    }
}
