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

public class SaveMyProfileCommand : IRequest<OperationResult<MyProfileDto>>, ITransactional
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Phone { get; set; }
}

public class SaveMyProfileCommandHandler : IRequestHandler<SaveMyProfileCommand, OperationResult<MyProfileDto>>
{
    private readonly ApplicationDbContext _context;
    private readonly IUserProvider _userProvider;
    public SaveMyProfileCommandHandler(ApplicationDbContext context, IUserProvider userProvider)
    {
        _context = context;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<MyProfileDto>> Handle(SaveMyProfileCommand request, CancellationToken cancellationToken)
    {
        if (_userProvider.UserId is not int userId)
            return new OperationResult<MyProfileDto>().AddError("Sisselogitud kasutajat ei leitud.");

        var account = await _context.SystemUsers.FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);
        if (account == null)
            return new OperationResult<MyProfileDto>().AddError("Sisselogitud kasutajat ei leitud.");

        var customer = await _context.Customers.FirstOrDefaultAsync(x => x.Email == account.Email, cancellationToken);
        if (customer == null)
        {
            customer = new Customer { Email = account.Email };
            _context.Customers.Add(customer);
        }

        customer.FirstName = request.FirstName;
        customer.LastName = request.LastName;
        customer.Phone = request.Phone;
        await _context.SaveChangesAsync(cancellationToken);

        return new OperationResult<MyProfileDto>(new MyProfileDto
        {
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Email = customer.Email,
            Phone = customer.Phone
        });
    }
}

public class SaveMyProfileCommandValidator : AbstractValidator<SaveMyProfileCommand>
{
    public SaveMyProfileCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Phone).MaximumLength(30);
    }
}
