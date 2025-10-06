using DemoApp.DTOs;
using DemoApp.Repositories;
using MediatR;

namespace DemoApp.Application.Queries;

public class GetAllEmployeesHandler : IRequestHandler<GetAllEmployeesQuery, IEnumerable<EmployeeDto>>
{
    private readonly IEmployeeRepository _repository;

    public GetAllEmployeesHandler(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<EmployeeDto>> Handle(GetAllEmployeesQuery request, CancellationToken cancellationToken)
    {
        var employees = await _repository.GetAllAsync();
        return employees.Select(e => new EmployeeDto(e.Id, e.Name, e.Department, e.Salary));
    }
}
