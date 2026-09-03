namespace CarRental;

class Van : Car
{
    private int _loadCapacityKg;

    public Van(
        string registrationNumber,
        string brand,
        string model,
        int mileage,
        decimal dailyPrice,
        int loadCapacityKg)
        : base(registrationNumber, brand, model, mileage, dailyPrice)
    {
        _loadCapacityKg = loadCapacityKg;
    }

    public int LoadCapacityKg
    {
        get { return _loadCapacityKg; }
    }
}
