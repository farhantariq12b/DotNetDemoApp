using DemoApp.DTOs;
using DemoApp.Repositories;
using MediatR;

namespace DemoApp.Application.Queries;

public class GetEmployeeByIdHandler : IRequestHandler<GetEmployeeByIdQuery, EmployeeDto?>
{
    private readonly IEmployeeRepository _repository;

    public GetEmployeeByIdHandler(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<EmployeeDto?> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        var emp = await _repository.GetByIdAsync(request.Id);
        return emp is null ? null : new EmployeeDto(emp.Id, emp.Name, emp.Department, emp.Salary);
    }
}
