class Director : SalariedEmployee
{
    public decimal CompanyCarAllowance { get; set; }

    public Director(
        string name,
        string employeeId,
        DateTime hireDate,
        decimal baseSalary,
        decimal bonus,
        decimal companyCarAllowance)
        : base(name, employeeId, hireDate, baseSalary, bonus)
    {
        CompanyCarAllowance = companyCarAllowance;
    }

    public override decimal CalculateSalary()
    {
        return base.CalculateSalary() + CompanyCarAllowance;
    }

    public override string Description()
    {
        return base.Description() + $" og {CompanyCarAllowance:0.00} kr. i firmabilstillæg";
    }
}
