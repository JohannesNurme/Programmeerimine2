using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Customers;

public class SaveCustomerCommand : IRequest<OperationResult<int>>, ITransactional
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
}

public class SaveCustomerCommandHandler : IRequestHandler<SaveCustomerCommand, OperationResult<int>>
{
    private readonly ApplicationDbContext _context;
    public SaveCustomerCommandHandler(ApplicationDbContext context) => _context = context;

    public async Task<OperationResult<int>> Handle(SaveCustomerCommand request, CancellationToken cancellationToken)
    {
        var entity = request.Id == 0 ? new Customer() : await _context.Customers.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null) return new OperationResult<int>().AddError("Kirjet ei leitud.");
        if (request.Id == 0) _context.Customers.Add(entity);
        entity.FirstName = request.FirstName;
        entity.LastName = request.LastName;
        entity.Email = request.Email;
        entity.Phone = request.Phone;
        await _context.SaveChangesAsync(cancellationToken);
        return new OperationResult<int>(entity.Id);
    }
}

public class SaveCustomerCommandValidator : AbstractValidator<SaveCustomerCommand>
{
    public SaveCustomerCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(254);
        RuleFor(x => x.Phone).MaximumLength(30);
    }
}

