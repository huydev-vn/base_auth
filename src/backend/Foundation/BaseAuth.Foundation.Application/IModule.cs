namespace BaseAuth.BuildingBlocks.Application;

/// <summary>
/// Mo ta mot module (KTB-HOST-01): dang ky singleton trong <c>Add&lt;TenModule&gt;Module</c>. Co dung ba thanh vien; PhanQuyen dong bo quyen han bang
/// cach duyet moi <see cref="IModule"/> trong DI, filter idempotency chon <c>DbContext</c> theo <see cref="Ten"/>.
/// </summary>
public interface IModule
{
    /// <summary>Ten module (dinh danh code, vi du <c>PhanQuyen</c>).</summary>
    string Ten { get; }

    /// <summary>Ten schema PostgreSQL cua module (snake_case, vi du <c>phan_quyen</c>).</summary>
    string TenSchema { get; }

    /// <summary>Kieu lop hang quyen han <c>&lt;TenModule&gt;QuyenHan</c> thuoc <c>*.Modules.&lt;Ten&gt;.Contracts</c>.</summary>
    Type KieuQuyenHan { get; }
}
