using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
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
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserProvider _userProvider;
    public CancelMyRegistrationCommandHandler(IUnitOfWork unitOfWork, IUserProvider userProvider)
    {
        _unitOfWork = unitOfWork;
        _userProvider = userProvider;
    }

    public async Task<OperationResult> Handle(CancelMyRegistrationCommand request, CancellationToken cancellationToken)
    {
        if (_userProvider.UserId is not int userId)
            return new OperationResult().AddError("Sisselogitud kasutajat ei leitud.");

        var email = await _unitOfWork.SystemUsers.Query.Where(u => u.Id == userId).Select(u => u.Email).FirstOrDefaultAsync(cancellationToken);
        if (email == null) return new OperationResult().AddError("Sisselogitud kasutajat ei leitud.");

        var registration = await _unitOfWork.Registrations.Query
            .Include(r => r.Customer)
            .Include(r => r.Event)
            .FirstOrDefaultAsync(r => r.Id == request.RegistrationId && r.Customer.Email == email, cancellationToken);
        if (registration == null) return new OperationResult().AddError("Registreeringut ei leitud.");
        if (registration.Status == RegistrationStatus.Cancelled) return new OperationResult().AddError("Registreering on juba tühistatud.");
        if (registration.Event.StartTime <= System.DateTime.Now) return new OperationResult().AddError("Alanud ürituse registreeringut ei saa tühistada.");

        registration.Status = RegistrationStatus.Cancelled;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return new OperationResult();
    }
}

public class CancelMyRegistrationCommandValidator : AbstractValidator<CancelMyRegistrationCommand>
{
    public CancelMyRegistrationCommandValidator() => RuleFor(x => x.RegistrationId).GreaterThan(0);
}
