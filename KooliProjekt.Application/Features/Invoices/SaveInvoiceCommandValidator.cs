using System;
using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Invoices
{
    public class SaveInvoiceCommandValidator : AbstractValidator<SaveInvoiceCommand>
    {
        public SaveInvoiceCommandValidator(ApplicationDbContext context)
        {
            RuleFor(x => x.Id).GreaterThanOrEqualTo(0);
            RuleFor(x => x.InvoiceNumber).NotEmpty().MaximumLength(50)
                .MustAsync(async (command, number, cancellationToken) =>
                    !await context.Invoices.AnyAsync(x => x.InvoiceNumber == number && x.Id != command.Id, cancellationToken))
                .WithMessage("An invoice with this number already exists.");
            RuleFor(x => x.IssueDate).NotEqual(default(DateTime));
            RuleFor(x => x.DueDate).NotEqual(default(DateTime))
                .Must((command, dueDate) => dueDate >= command.IssueDate)
                .WithMessage("Due date must not be earlier than issue date.");
            RuleFor(x => x.Amount).InclusiveBetween(0, 100000000);
            RuleFor(x => x.Status).Must(x => Enum.IsDefined(typeof(InvoiceStatus), x));
            RuleFor(x => x.SystemUserId).GreaterThan(0).MustAsync(async (id, cancellationToken) =>
                await context.SystemUsers.AnyAsync(x => x.Id == id, cancellationToken))
                .WithMessage("System user was not found.");
            RuleFor(x => x.RegistrationId).GreaterThan(0).MustAsync(async (id, cancellationToken) =>
                await context.Registrations.AnyAsync(x => x.Id == id, cancellationToken))
                .WithMessage("Registration was not found.")
                .MustAsync(async (command, registrationId, cancellationToken) =>
                    !await context.Invoices.AnyAsync(x => x.RegistrationId == registrationId && x.Id != command.Id, cancellationToken))
                .WithMessage("This registration already has an invoice.");
        }
    }
}

