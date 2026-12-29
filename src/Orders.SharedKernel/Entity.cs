using System.Diagnostics.CodeAnalysis;

namespace Orders.SharedKernel;

/// <summary>duas entidades sao a mesma se tiverem o mesmo tipo e id, o resto pode mudar</summary>
public abstract class Entity<TId>
    where TId : struct, IEquatable<TId>
{
    protected Entity(TId id)
    {
        // id zerado faria duas entidades diferentes parecerem a mesma
        if (id.Equals(default))
        {
            throw new ArgumentException("Entidade precisa de um id preenchido.", nameof(id));
        }

        Id = id;
    }

    public TId Id { get; }

    [SuppressMessage(
        "Blocker Code Smell",
        "S3875",
        Justification = "sem isso, a mesma entidade carregada duas vezes daria falso no ==")]
    public static bool operator ==(Entity<TId>? left, Entity<TId>? right) => Equals(left, right);

    public static bool operator !=(Entity<TId>? left, Entity<TId>? right) => !Equals(left, right);

    public override bool Equals(object? obj) =>
        obj is Entity<TId> other && other.GetType() == GetType() && other.Id.Equals(Id);

    public override int GetHashCode() => HashCode.Combine(GetType(), Id);
}
