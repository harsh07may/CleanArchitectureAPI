namespace CleanArchitectureAPI.Application.Common
{
    /// <summary>
    /// Defines a generic abstraction for performing basic CRUD operations on domain entities.
    /// </summary>
    /// 
    /// <remarks>
    /// <para>
    /// <b>Important Note:</b> When using Entity Framework Core, a separate repository layer can be redundant, 
    /// since <see cref="DbContext"/> already implements a unit-of-work pattern with 
    /// built-in change tracking.
    /// </para>
    /// 
    /// <para>
    /// Repositories can still be useful to encapsulate query logic, to provide a seam for higher-level abstractions
    /// or to simplify unit tests.
    /// For realistic testing, prefer integration tests against a real or representative 
    /// database. See:
    /// <see href="https://learn.microsoft.com/en-us/ef/core/testing/">EF Core Testing Guide</see>
    /// </para>
    /// </remarks>
    public interface IRepository<T> where T : BaseEntity<Guid>
    {
        Task<T?> GetByIdAsync(Guid id);
        Task<T> CreateAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<T>> GetAllAsync();
    }
}
