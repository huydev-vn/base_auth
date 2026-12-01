namespace BaseAuth.Foundation.Domain.Entities;

/// <summary>
/// Danh dau Id kieu manh <c>&lt;KhaiNiem&gt;Id</c>: <c>readonly record struct</c> boc dung mot <see cref="Guid"/> UUID v7 (ADR-0021 QD 3).
/// Ha tang (converter EF, JSON, route, OpenAPI) nhan biet Id qua giao dien nay (ADR-0021 QD 4).
/// </summary>
public interface IIdKieuManh
{
    /// <summary>Gia tri UUID boc ben trong.</summary>
    Guid GiaTri { get; }
}

/// <summary>Id kieu manh tao duoc tu <see cref="Guid"/>; <typeparamref name="TId"/> la chinh kieu trien khai.</summary>
/// <typeparam name="TId">Kieu Id kieu manh.</typeparam>
public interface IIdKieuManh<TId> : IIdKieuManh
    where TId : struct, IIdKieuManh<TId>
{
    /// <summary>Dung Id tu mot <see cref="Guid"/> da co (doc tu luu tru, phan tich route/JSON).</summary>
    static abstract TId Tao(Guid giaTri);
}
