using DemoApp.DTOs;
using MediatR;

namespace DemoApp.Application.Queries;

public record GetAllEmployeesQuery : IRequest<IEnumerable<EmployeeDto>>;
