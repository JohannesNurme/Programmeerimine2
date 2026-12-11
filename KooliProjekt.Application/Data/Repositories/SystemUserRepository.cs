namespace KooliProjekt.Application.Data.Repositories;

public class SystemUserRepository : BaseRepository<SystemUser>, ISystemUserRepository
{
    public SystemUserRepository(ApplicationDbContext dbContext) : base(dbContext) { }
}
