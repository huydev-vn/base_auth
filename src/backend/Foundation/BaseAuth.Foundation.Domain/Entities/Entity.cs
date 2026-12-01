namespace BaseAuth.Foundation.Domain.Entities;

/// <summary>
/// Entity dinh danh bang Id kieu manh do ung dung sinh (ADR-0021); bang nhau khi cung kieu va cung Id.
/// Gioi han: so sanh dung <c>GetType()</c> nen khong dung voi proxy lazy-loading (EF); base khong bat lazy-loading proxy.
/// </summary>
/// <typeparam name="TId">Id kieu manh <c>&lt;KhaiNiem&gt;Id</c>.</typeparam>
public abstract class Entity<TId> : IEquatable<Entity<TId>>
    where TId : struct, IIdKieuManh
{
    protected Entity(TId id)
    {
        if (EqualityComparer<TId>.Default.Equals(id, default!))
        {
            throw new ArgumentException("Id khong duoc la gia tri mac dinh.", nameof(id));
        }

        Id = id;
    }

    public TId Id { get; }

    public bool Equals(Entity<TId>? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return GetType() == other.GetType() && EqualityComparer<TId>.Default.Equals(Id, other.Id);
    }

    public override bool Equals(object? obj) => Equals(obj as Entity<TId>);

    public override int GetHashCode() => HashCode.Combine(GetType(), Id);

    public static bool operator ==(Entity<TId>? trai, Entity<TId>? phai) => trai is null ? phai is null : trai.Equals(phai);

    public static bool operator !=(Entity<TId>? trai, Entity<TId>? phai) => !(trai == phai);
}
