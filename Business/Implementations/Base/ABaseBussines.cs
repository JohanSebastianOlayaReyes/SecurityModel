namespace Business.Implementations.Base;

using Business.Interfaces.Base;
using Data.Interfaces.Base;
using Entity.Model;

/// <summary>
/// Clase abstracta que define la estructura básica de la capa de negocio.
/// Permite extender comportamiento genérico sin modificar las implementaciones concretas.
/// </summary>
public abstract class ABaseBusiness<T> : IBaseBusiness<T> where T : Base
{
    protected readonly IBaseData<T> _data;

    protected ABaseBusiness(IBaseData<T> data)
    {
        _data = data;
    }

    /// <summary>Obtiene todos los registros de la entidad.</summary>
    public abstract Task<IEnumerable<T>> GetAllAsync();

    /// <summary>Obtiene una entidad por su Id.</summary>
    public abstract Task<T> GetByIdAsync(int id);

    /// <summary>Crea una nueva entidad.</summary>
    public abstract Task CreateAsync(T entity);

    /// <summary>Actualiza una entidad existente.</summary>
    public abstract Task UpdateAsync(T entity);

    /// <summary>Actualiza parcialmente una entidad existente.</summary>
    public abstract Task PatchAsync(int id, T entity);

    /// <summary>Elimina lógicamente una entidad (soft delete).</summary>
    public abstract Task DeleteLogicAsync(int id);

    /// <summary>Elimina permanentemente una entidad.</summary>
    public abstract Task DeletePermanentAsync(int id);
}
