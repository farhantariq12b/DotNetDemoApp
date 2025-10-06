using MediatR;

namespace DemoApp.Application.Commands;

public record DeleteEmployeeCommand(int Id) : IRequest<bool>;
