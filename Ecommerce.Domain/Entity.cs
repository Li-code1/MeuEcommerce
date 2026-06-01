namespace Ecommerce.Domain.Common;

/// <summary>
/// Classe base abstrata para todas as entidades do sistema.
/// </summary>
public abstract class Entity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
}