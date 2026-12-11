using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public abstract class BaseRepository<T> : IBaseRepository<T> where T : class
{
    protected ApplicationDbContext DbContext { get; }

    protected BaseRepository(ApplicationDbContext dbContext) => DbContext = dbContext;

    public virtual IQueryable<T> Query => DbContext.Set<T>();

    public virtual Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => DbContext.Set<T>().FindAsync(new object[] { id }, cancellationToken).AsTask();

    public virtual void Add(T entity) => DbContext.Set<T>().Add(entity);

    public virtual void Remove(T entity) => DbContext.Set<T>().Remove(entity);

    public virtual Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => DbContext.SaveChangesAsync(cancellationToken);
}
