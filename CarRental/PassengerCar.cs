namespace CarRental;

class PassengerCar : Car
{
    private int _seatCount;

    public PassengerCar(
        string registrationNumber,
        string brand,
        string model,
        int mileage,
        decimal dailyPrice,
        int seatCount)
        : base(registrationNumber, brand, model, mileage, dailyPrice)
    {
        _seatCount = seatCount;
    }

    public int SeatCount
    {
        get { return _seatCount; }
    }
}
