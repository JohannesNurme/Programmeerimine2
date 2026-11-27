using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public class RegisterForEventCommand : IRequest<OperationResult<int>>, ITransactional
{
    public int EventId { get; set; }
}

public class RegisterForEventCommandHandler : IRequestHandler<RegisterForEventCommand, OperationResult<int>>
{
    private readonly ApplicationDbContext _context;
    private readonly IUserProvider _userProvider;
    public RegisterForEventCommandHandler(ApplicationDbContext context, IUserProvider userProvider)
    {
        _context = context;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<int>> Handle(RegisterForEventCommand request, CancellationToken cancellationToken)
    {
        if (_userProvider.UserId is not int userId)
            return new OperationResult<int>().AddError("Sisselogitud kasutajat ei leitud.");

        var account = await _context.SystemUsers.FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);
        if (account == null) return new OperationResult<int>().AddError("Sisselogitud kasutajat ei leitud.");

        var customer = await _context.Customers.FirstOrDefaultAsync(x => x.Email == account.Email, cancellationToken);
        if (customer == null) return new OperationResult<int>().AddError("Loo enne üritusele registreerumist oma profiil.");

        var eventItem = await _context.Events.FirstOrDefaultAsync(x => x.Id == request.EventId, cancellationToken);
        if (eventItem == null) return new OperationResult<int>().AddError("Üritust ei leitud.");
        if (eventItem.StartTime <= DateTime.Now) return new OperationResult<int>().AddError("Üritusele ei saa registreeruda, sest see on juba alanud.");

        var alreadyRegistered = await _context.Registrations.AnyAsync(r =>
            r.EventId == request.EventId && r.CustomerId == customer.Id && r.Status != RegistrationStatus.Cancelled,
            cancellationToken);
        if (alreadyRegistered) return new OperationResult<int>().AddError("Oled sellele üritusele juba registreerunud.");

        var registeredCount = await _context.Registrations.CountAsync(r =>
            r.EventId == request.EventId && r.Status != RegistrationStatus.Cancelled,
            cancellationToken);
        if (registeredCount >= eventItem.Capacity) return new OperationResult<int>().AddError("Üritusel pole enam vabu kohti.");

        var registration = new Registration
        {
            CustomerId = customer.Id,
            EventId = eventItem.Id,
            RegisteredAt = DateTime.Now,
            Status = RegistrationStatus.Confirmed
        };
        _context.Registrations.Add(registration);
        await _context.SaveChangesAsync(cancellationToken);
        return new OperationResult<int>(registration.Id);
    }
}

public class RegisterForEventCommandValidator : AbstractValidator<RegisterForEventCommand>
{
    public RegisterForEventCommandValidator() => RuleFor(x => x.EventId).GreaterThan(0);
}
