using DriveMate.Application.Interfaces.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DriveMate.Persistence.Repository;

public class GenericRepository<T> : IRepository<T> where T : class
{
    private readonly DriveMateDbContext _context;
    private readonly DbSet<T> _dbSet;

    public GenericRepository(DriveMateDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        => await _dbSet.FindAsync(new[] { id }, cancellationToken);

    public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        => await _dbSet.FirstOrDefaultAsync(predicate, cancellationToken);

    public IQueryable<T> Query(Expression<Func<T, bool>>? predicate = null)
        => predicate == null ? _dbSet.AsQueryable() : _dbSet.Where(predicate);

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        => await _dbSet.AddAsync(entity, cancellationToken);

    public async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
        => await _dbSet.AddRangeAsync(entities, cancellationToken);

    public void Update(T entity) => _dbSet.Update(entity);

    public void Remove(T entity) => _dbSet.Remove(entity);
}




