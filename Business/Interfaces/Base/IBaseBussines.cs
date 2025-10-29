namespace Business.Interfaces.Base;

using Entity.Model;

public interface IBaseBusiness<T> where T : Base
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> GetByIdAsync(int id);
    Task CreateAsync(T entity);
    Task UpdateAsync(T entity);
    Task PatchAsync(int id, T entity);
    Task DeleteLogicAsync(int id);
    Task DeletePermanentAsync(int id);
}
