using Microsoft.EntityFrameworkCore;
using TecnoFix.Data;
using TecnoFix.Interfaces;

namespace TecnoFix.Repositories;

public class Repository<T> : IRepository<T>
    where T : class
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }
    public async Task<int> CountAsync()
{
    return await _dbSet.CountAsync();
}
    // Obtener todos los registros
    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .ToListAsync();
    }
    // Buscar por identificador
    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }
    // Agregar un registro
    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }
    // Actualizar un registro
    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }
    // Eliminar un registro
    public void Remove(T entity)
    {
        _dbSet.Remove(entity);
    }
    // Guardar cambios en PostgreSQL
    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}