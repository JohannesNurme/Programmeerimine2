using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _dbContext;

    public UnitOfWork(
        ApplicationDbContext dbContext,
        ICustomerRepository customers,
        IEventRepository events,
        IEventFileRepository eventFiles,
        IInvoiceRepository invoices,
        IPaymentRepository payments,
        IRegistrationRepository registrations,
        ISystemUserRepository systemUsers)
    {
        _dbContext = dbContext;
        Customers = customers;
        Events = events;
        EventFiles = eventFiles;
        Invoices = invoices;
        Payments = payments;
        Registrations = registrations;
        SystemUsers = systemUsers;
    }

    public ICustomerRepository Customers { get; }
    public IEventRepository Events { get; }
    public IEventFileRepository EventFiles { get; }
    public IInvoiceRepository Invoices { get; }
    public IPaymentRepository Payments { get; }
    public IRegistrationRepository Registrations { get; }
    public ISystemUserRepository SystemUsers { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _dbContext.SaveChangesAsync(cancellationToken);
}
