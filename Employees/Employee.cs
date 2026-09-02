using System.Text.Json.Serialization;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "employeeType")]
[JsonDerivedType(typeof(SalariedEmployee), "salaried")]
[JsonDerivedType(typeof(HourlyEmployee), "hourly")]
[JsonDerivedType(typeof(Director), "director")]
class Employee
{
    public string Name { get; set; }
    public string EmployeeId { get; set; }
    public DateTime HireDate { get; set; }

    public Employee(string name, string employeeId, DateTime hireDate)
    {
        Name = name;
        EmployeeId = employeeId;
        HireDate = hireDate;
    }

    public virtual decimal CalculateSalary()
    {
        // Basisklassen returnerer 0, fordi lønnen først kan beregnes for en bestemt medarbejdertype.
        return 0m;
    }

    public virtual string Description()
    {
        return $"{Name} tjener {CalculateSalary():0.00} kr. om måneden";
    }
}
