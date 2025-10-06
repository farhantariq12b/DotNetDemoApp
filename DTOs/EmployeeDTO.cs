namespace DemoApp.DTOs;

public record EmployeeDto(int Id, string Name, string Department, decimal Salary);
public record CreateEmployeeDto(string Name, string Department, decimal Salary);
