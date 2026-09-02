class SalariedEmployee : Employee
{
    public decimal BaseSalary { get; set; }
    public decimal Bonus { get; set; }

    public SalariedEmployee(
        string name,
        string employeeId,
        DateTime hireDate,
        decimal baseSalary,
        decimal bonus)
        : base(name, employeeId, hireDate)
    {
        BaseSalary = baseSalary;
        Bonus = bonus;
    }

    public override decimal CalculateSalary()
    {
        return BaseSalary + Bonus;
    }

    public override string Description()
    {
        return base.Description() + $" inklusive {Bonus:0.00} kr. i bonus";
    }
}
