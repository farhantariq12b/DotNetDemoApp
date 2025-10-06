using MediatR;

namespace DemoApp.Application.Commands;

public record UpdateEmployeeCommand(int Id, string Name, string Department, decimal Salary) : IRequest<bool>;
