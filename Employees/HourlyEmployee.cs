class HourlyEmployee : Employee
{
    public decimal HourlyRate { get; set; }
    public double HoursWorked { get; set; }

    public HourlyEmployee(
        string name,
        string employeeId,
        DateTime hireDate,
        decimal hourlyRate,
        double hoursWorked)
        : base(name, employeeId, hireDate)
    {
        HourlyRate = hourlyRate;
        HoursWorked = hoursWorked;
    }

    public override decimal CalculateSalary()
    {
        return HourlyRate * (decimal)HoursWorked;
    }

    public override string Description()
    {
        return base.Description() + $" for {HoursWorked:0.##} arbejdstimer";
    }
}
