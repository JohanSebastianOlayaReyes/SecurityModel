namespace Data.Implementations.Base;

using Data.Interfaces.Base;
using Entity.Model;
using Entity.Context;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Clase abstracta para poder sobrescribir métodos e incluir nuevos métodos sin cambiar la interfaz
/// </summary>
public abstract class ABaseData<T> : IBaseData<T> where T : Base
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;

    protected ABaseData(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    // Métodos abstractos que deben ser implementados por las clases derivadas
    public abstract Task<T> GetByIdAsync(int id);
    public abstract Task<IEnumerable<T>> GetAllAsync();
    public abstract Task CreateAsync(T entity);
    public abstract Task UpdateAsync(T entity);
    public abstract Task PatchAsync(int id, T entity);
    public abstract Task DeleteLogicAsync(int id);
    public abstract Task DeletePermanentAsync(int id);
}
