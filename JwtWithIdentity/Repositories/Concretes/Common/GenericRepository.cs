using JwtWithIdentity.Datas;
using JwtWithIdentity.Models.Entities.Common;
using JwtWithIdentity.Repositories.Abstract.Common;
using Microsoft.EntityFrameworkCore;

namespace JwtWithIdentity.Repositories.Concretes.Common;

public class GenericRepository<T> : IGenericRepository<T> where T :  BaseEntity, new()
{

    protected readonly AppDbContext _context;
    protected DbSet<T> _table;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
        _table = _context.Set<T>();
    }
    public async Task AddAsync(T entity)
    {
       await _table. AddAsync(entity);
    }

    public void Delete(T entity)
    {
        _context.Remove(entity);
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await _table.ToListAsync();
    }

    public async Task<T> GetByIdAsync(int id)
    {
        return await _table.FirstOrDefaultAsync(x => x.Id == id)!;
    }

    public async Task SaveChangeAsync()
    {
        await _context.SaveChangesAsync();
    }

    public void Update(T entity)
    {
        _table.Update(entity);
    }
}
