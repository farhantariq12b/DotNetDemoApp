using DemoApp.Repositories;
using MediatR;

namespace DemoApp.Application.Commands;

public class UpdateEmployeeHandler : IRequestHandler<UpdateEmployeeCommand, bool>
{
    private readonly IEmployeeRepository _repository;

    public UpdateEmployeeHandler(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByIdAsync(request.Id);
        if (existing == null) return false;

        existing.Name = request.Name;
        existing.Department = request.Department;
        existing.Salary = request.Salary;

        await _repository.UpdateAsync(existing);
        return true;
    }
}
