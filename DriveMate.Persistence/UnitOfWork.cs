using DriveMate.Application.Interfaces.Persistence;
using DriveMate.Persistence.Repository;

namespace DriveMate.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly DriveMateDbContext _context;
    private readonly Dictionary<Type, object> _repositories = new();

    public UnitOfWork(DriveMateDbContext context)
    {
        _context = context;
    }

    public IRepository<T> Repository<T>() where T : class
    {
        if (_repositories.TryGetValue(typeof(T), out var repo))
        {
            return (IRepository<T>)repo;
        }

        var newRepo = new GenericRepository<T>(_context);
        _repositories[typeof(T)] = newRepo;
        return newRepo;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);

    public async ValueTask DisposeAsync()
    {
        await _context.DisposeAsync();
    }
}




