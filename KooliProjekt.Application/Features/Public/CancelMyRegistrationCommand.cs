using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public class CancelMyRegistrationCommand : IRequest<OperationResult>, ITransactional
{
    public int RegistrationId { get; set; }
}

public class CancelMyRegistrationCommandHandler : IRequestHandler<CancelMyRegistrationCommand, OperationResult>
{
    private readonly ApplicationDbContext _context;
    private readonly IUserProvider _userProvider;
    public CancelMyRegistrationCommandHandler(ApplicationDbContext context, IUserProvider userProvider)
    {
        _context = context;
        _userProvider = userProvider;
    }

    public async Task<OperationResult> Handle(CancelMyRegistrationCommand request, CancellationToken cancellationToken)
    {
        if (_userProvider.UserId is not int userId)
            return new OperationResult().AddError("Sisselogitud kasutajat ei leitud.");

        var email = await _context.SystemUsers.Where(u => u.Id == userId).Select(u => u.Email).FirstOrDefaultAsync(cancellationToken);
        if (email == null) return new OperationResult().AddError("Sisselogitud kasutajat ei leitud.");

        var registration = await _context.Registrations
            .Include(r => r.Customer)
            .Include(r => r.Event)
            .FirstOrDefaultAsync(r => r.Id == request.RegistrationId && r.Customer.Email == email, cancellationToken);
        if (registration == null) return new OperationResult().AddError("Registreeringut ei leitud.");
        if (registration.Status == RegistrationStatus.Cancelled) return new OperationResult().AddError("Registreering on juba tühistatud.");
        if (registration.Event.StartTime <= System.DateTime.Now) return new OperationResult().AddError("Alanud ürituse registreeringut ei saa tühistada.");

        registration.Status = RegistrationStatus.Cancelled;
        await _context.SaveChangesAsync(cancellationToken);
        return new OperationResult();
    }
}

public class CancelMyRegistrationCommandValidator : AbstractValidator<CancelMyRegistrationCommand>
{
    public CancelMyRegistrationCommandValidator() => RuleFor(x => x.RegistrationId).GreaterThan(0);
}
