namespace KooliProjekt.Application.Data.Repositories;

public class EventFileRepository : BaseRepository<EventFile>, IEventFileRepository
{
    public EventFileRepository(ApplicationDbContext dbContext) : base(dbContext) { }
}
