using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories;

public interface IUnitOfWork
{
    ICustomerRepository Customers { get; }
    IEventRepository Events { get; }
    IEventFileRepository EventFiles { get; }
    IInvoiceRepository Invoices { get; }
    IPaymentRepository Payments { get; }
    IRegistrationRepository Registrations { get; }
    ISystemUserRepository SystemUsers { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
