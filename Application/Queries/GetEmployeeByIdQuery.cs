using DemoApp.DTOs;
using MediatR;

namespace DemoApp.Application.Queries;

public record GetEmployeeByIdQuery(int Id) : IRequest<EmployeeDto?>;
