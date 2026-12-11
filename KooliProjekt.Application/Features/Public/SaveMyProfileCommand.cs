using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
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
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserProvider _userProvider;
    public SaveMyProfileCommandHandler(IUnitOfWork unitOfWork, IUserProvider userProvider)
    {
        _unitOfWork = unitOfWork;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<MyProfileDto>> Handle(SaveMyProfileCommand request, CancellationToken cancellationToken)
    {
        if (_userProvider.UserId is not int userId)
            return new OperationResult<MyProfileDto>().AddError("Sisselogitud kasutajat ei leitud.");

        var account = await _unitOfWork.SystemUsers.Query.FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);
        if (account == null)
            return new OperationResult<MyProfileDto>().AddError("Sisselogitud kasutajat ei leitud.");

        var customer = await _unitOfWork.Customers.Query.FirstOrDefaultAsync(x => x.Email == account.Email, cancellationToken);
        if (customer == null)
        {
            customer = new Customer { Email = account.Email };
            _unitOfWork.Customers.Add(customer);
        }

        customer.FirstName = request.FirstName;
        customer.LastName = request.LastName;
        customer.Phone = request.Phone;
        await _unitOfWork.SaveChangesAsync(cancellationToken);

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
