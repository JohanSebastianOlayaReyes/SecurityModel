namespace Business.Implementations.Base;

using Data.Interfaces.Base;
using Entity.Model;
using Microsoft.Extensions.Logging;

/// <summary>
/// Implementación base de la capa de negocio con manejo de errores y logging básico.
/// </summary>
public class BaseBusiness<T> : ABaseBusiness<T> where T : Base
{
    private readonly ILogger<BaseBusiness<T>> _logger;

    public BaseBusiness(IBaseData<T> data, ILogger<BaseBusiness<T>> logger)
        : base(data)
    {
        _logger = logger;
    }

    public override async Task<IEnumerable<T>> GetAllAsync()
    {
        try
        {
            return await _data.GetAllAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all entities of type {Entity}", typeof(T).Name);
            throw;
        }
    }

    public override async Task<T> GetByIdAsync(int id)
    {
        try
        {
            var entity = await _data.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"No se encontró la entidad {typeof(T).Name} con Id {id}");

            return entity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving entity {Entity} with Id {Id}", typeof(T).Name, id);
            throw;
        }
    }

    public override async Task CreateAsync(T entity)
    {
        try
        {
            await _data.CreateAsync(entity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating entity {Entity}", typeof(T).Name);
            throw;
        }
    }

    public override async Task UpdateAsync(T entity)
    {
        try
        {
            await _data.UpdateAsync(entity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating entity {Entity}", typeof(T).Name);
            throw;
        }
    }

    public override async Task PatchAsync(int id, T entity)
    {
        try
        {
            await _data.PatchAsync(id, entity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error patching entity {Entity} with Id {Id}", typeof(T).Name, id);
            throw;
        }
    }

    public override async Task DeleteLogicAsync(int id)
    {
        try
        {
            await _data.DeleteLogicAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error performing logical delete for entity {Entity} with Id {Id}", typeof(T).Name, id);
            throw;
        }
    }

    public override async Task DeletePermanentAsync(int id)
    {
        try
        {
            await _data.DeletePermanentAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error performing permanent delete for entity {Entity} with Id {Id}", typeof(T).Name, id);
            throw;
        }
    }
}
