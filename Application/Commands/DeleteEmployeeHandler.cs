using DemoApp.Application.Commands;
using DemoApp.Repositories;
using MediatR;

namespace DemoApp.Application.Commands;

public class DeleteEmployeeHandler : IRequestHandler<DeleteEmployeeCommand, bool>
{
    private readonly IEmployeeRepository _repository;

    public DeleteEmployeeHandler(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        var emp = await _repository.GetByIdAsync(request.Id);
        if (emp == null) return false;

        await _repository.DeleteAsync(request.Id);
        return true;
    }
}
