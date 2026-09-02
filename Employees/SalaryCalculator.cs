class SalaryCalculator
{
    public decimal CalculateBonus(decimal baseSalary)
    {
        return baseSalary * 0.05m;
    }

    public decimal CalculateBonus(decimal baseSalary, decimal percentage)
    {
        return baseSalary * (percentage / 100m);
    }

    public decimal CalculateBonus(decimal baseSalary, decimal percentage, int yearsOfSeniority)
    {
        decimal percentageBonus = baseSalary * (percentage / 100m);
        decimal seniorityBonus = baseSalary * (yearsOfSeniority * 0.01m);

        return percentageBonus + seniorityBonus;
    }
}
