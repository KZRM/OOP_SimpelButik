namespace CarRental;

class Customer
{
    private string _name;
    private string _driversLicenseNumber;
    private string _phoneNumber;

    public Customer(
        string name,
        string driversLicenseNumber,
        string phoneNumber)
    {
        _name = name;
        _driversLicenseNumber = driversLicenseNumber;
        _phoneNumber = phoneNumber;
    }

    public string Name
    {
        get { return _name; }
    }

    public string DriversLicenseNumber
    {
        get { return _driversLicenseNumber; }
    }

    public string PhoneNumber
    {
        get { return _phoneNumber; }
    }
}
