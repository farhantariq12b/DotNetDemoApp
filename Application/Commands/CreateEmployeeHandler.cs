using DemoApp.DTOs;
using DemoApp.Models;
using DemoApp.Repositories;
using MediatR;

namespace DemoApp.Application.Commands;

public class CreateEmployeeHandler : IRequestHandler<CreateEmployeeCommand, EmployeeDto>
{
    private readonly IEmployeeRepository _repository;

    public CreateEmployeeHandler(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<EmployeeDto> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = new Employee
        {
            Name = request.Name,
            Department = request.Department,
            Salary = request.Salary
        };

        var created = await _repository.AddAsync(employee);
        return new EmployeeDto(created.Id, created.Name, created.Department, created.Salary);
    }
}
