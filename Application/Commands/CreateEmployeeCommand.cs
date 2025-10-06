using DemoApp.DTOs;
using MediatR;

namespace DemoApp.Application.Commands;

public record CreateEmployeeCommand(string Name, string Department, decimal Salary) : IRequest<EmployeeDto>;
