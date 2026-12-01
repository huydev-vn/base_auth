namespace BaseAuth.Foundation.Domain.Entities;

/// <summary>Value object: bang nhau khi cung kieu va cung cac thanh phan so sanh; thanh phan bat bien do lop con bao dam.</summary>
public abstract class ValueObject : IEquatable<ValueObject>
{
    public bool Equals(ValueObject? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return GetType() == other.GetType() && LayThanhPhanSoSanh().SequenceEqual(other.LayThanhPhanSoSanh());
    }

    public override bool Equals(object? obj) => Equals(obj as ValueObject);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(GetType());
        foreach (var thanhPhan in LayThanhPhanSoSanh())
        {
            hash.Add(thanhPhan);
        }

        return hash.ToHashCode();
    }

    public static bool operator ==(ValueObject? trai, ValueObject? phai) => trai is null ? phai is null : trai.Equals(phai);

    public static bool operator !=(ValueObject? trai, ValueObject? phai) => !(trai == phai);

    /// <summary>Cac thanh phan tham gia so sanh bang, theo thu tu co dinh.</summary>
    protected abstract IEnumerable<object?> LayThanhPhanSoSanh();
}
