namespace Data.Interfaces.Base;

using Entity.Model;

public interface IBaseData<T> where T : Base
{
    Task<T> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task CreateAsync(T entity);
    Task UpdateAsync(T entity);
    Task PatchAsync(int id, T entity);
    Task DeleteLogicAsync(int id);
    Task DeletePermanentAsync(int id);
}