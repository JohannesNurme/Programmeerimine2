using System;
using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Registrations
{
    public class SaveRegistrationCommandValidator : AbstractValidator<SaveRegistrationCommand>
    {
        public SaveRegistrationCommandValidator(ApplicationDbContext context)
        {
            RuleFor(x => x.Id).GreaterThanOrEqualTo(0);
            RuleFor(x => x.RegisteredAt).NotEqual(default(DateTime));
            RuleFor(x => x.Status).Must(x => Enum.IsDefined(typeof(RegistrationStatus), x));
            RuleFor(x => x.EventId).GreaterThan(0).MustAsync(async (id, cancellationToken) =>
                await context.Events.AnyAsync(x => x.Id == id, cancellationToken))
                .WithMessage("Event was not found.");
            RuleFor(x => x.CustomerId).GreaterThan(0).MustAsync(async (id, cancellationToken) =>
                await context.Customers.AnyAsync(x => x.Id == id, cancellationToken))
                .WithMessage("Customer was not found.");
            RuleFor(x => x.CustomerId).MustAsync(async (command, customerId, cancellationToken) =>
                !await context.Registrations.AnyAsync(x => x.EventId == command.EventId &&
                    x.CustomerId == customerId && x.Id != command.Id, cancellationToken))
                .WithMessage("This customer is already registered for the event.");
        }
    }
}

