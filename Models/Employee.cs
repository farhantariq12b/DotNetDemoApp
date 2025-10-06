namespace DemoApp.Models;

public class Employee
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string Department { get; set; } = "General";
    public decimal Salary { get; set; }
}
