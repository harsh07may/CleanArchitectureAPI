namespace CleanArchitectureAPI.Domain.Common
{
    /// <summary>
    /// Base class for all entities in the domain layer.
    /// </summary>
    public abstract class BaseEntity<T>
    {
        public required T Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
