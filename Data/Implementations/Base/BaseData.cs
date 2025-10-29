namespace Data.Implementations.Base;

using Entity.Context;
using Entity.Model;
using Microsoft.EntityFrameworkCore;

public class BaseData<T> : ABaseData<T> where T : Base
{
    public BaseData(ApplicationDbContext context) : base(context)
    {
    }

    // Implementaci�n completa de los m�todos abstractos
    public override async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public override async Task<T> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public override async Task CreateAsync(T entity)
    {
        entity.CreateAt = DateTime.Now;
        entity.UpdateAt = DateTime.Now;
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public override async Task UpdateAsync(T entity)
    {
        var existingEntity = await _dbSet.FindAsync(entity.Id);
        if (existingEntity == null)
        {
            throw new Exception($"Entity with Id {entity.Id} not found");
        }

        entity.UpdateAt = DateTime.Now;
        _context.Entry(existingEntity).CurrentValues.SetValues(entity);
        await _context.SaveChangesAsync();
    }

    public override async Task PatchAsync(int id, T entity)
    {
        var existingEntity = await _dbSet.FindAsync(id);
        if (existingEntity == null)
        {
            throw new Exception($"Entity with Id {id} not found");
        }

        entity.UpdateAt = DateTime.Now;
        _context.Entry(existingEntity).CurrentValues.SetValues(entity);
        await _context.SaveChangesAsync();
    }

    public override async Task DeleteLogicAsync(int id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity == null)
        {
            throw new Exception($"Entity with Id {id} not found");
        }

        entity.DeleteAt = DateTime.Now;
        await _context.SaveChangesAsync();
    }

    public override async Task DeletePermanentAsync(int id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity == null)
        {
            throw new Exception($"Entity with Id {id} not found");
        }

        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
