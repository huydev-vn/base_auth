namespace BaseAuth.Foundation.Infrastructure.Migrations;

/// <summary>
/// Trang thai migration cua cac module sau khi host khoi dong (KTB-DL-05, CSDL-22): <see cref="SanSang"/> khi da ap dung xong (Development) hoac khong con
/// migration cho (moi truong khac). Con migration cho ngoai Development thi <c>/health/ready</c> tra <c>503</c> qua <see cref="ModuleMigrationHealthCheck"/>.
/// </summary>
public sealed class ModuleMigrationState
{
    private volatile string? _lyDoChuaSanSang = "Chưa kiểm tra migration.";

    /// <summary>Khong con migration cho.</summary>
    public bool SanSang => _lyDoChuaSanSang is null;

    /// <summary>Ly do chua san sang (ten <c>DbContext</c>, migration cho) hoac <see langword="null"/>.</summary>
    public string? LyDoChuaSanSang => _lyDoChuaSanSang;

    /// <summary>Danh dau da san sang.</summary>
    public void DanhDauSanSang() => _lyDoChuaSanSang = null;

    /// <summary>Danh dau chua san sang kem ly do.</summary>
    public void DanhDauChuaSanSang(string lyDo)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(lyDo);
        _lyDoChuaSanSang = lyDo;
    }
}
