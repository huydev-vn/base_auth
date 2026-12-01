namespace BaseAuth.Foundation.Application.Authorization;

/// <summary>
/// Tap don vi ma chu the duoc thao tac cho mot ma quyen han (ket qua cua <see cref="IPhamViDuLieuProvider"/>, BM-TQ-02): toan he thong, mot tap Id don vi
/// (co the rong: khong don vi nao), hoac chi ca nhan (<c>PhamViDuLieu.CaNhan</c>: chi ban ghi cua chinh chu the, handler loc theo chu the). Bat bien.
/// </summary>
public sealed record PhamViDonVi
{
    private PhamViDonVi(bool toanHeThong, bool caNhan, IReadOnlySet<Guid> danhSachDonViId)
    {
        ToanHeThong = toanHeThong;
        CaNhan = caNhan;
        DanhSachDonViId = danhSachDonViId;
    }

    /// <summary>Phan quyen toan he thong; khi <see langword="true"/>, <see cref="DanhSachDonViId"/> rong va khong gioi han don vi.</summary>
    public bool ToanHeThong { get; }

    /// <summary>Id cac don vi duoc thao tac khi khong phai toan he thong.</summary>
    public IReadOnlySet<Guid> DanhSachDonViId { get; }

    /// <summary>
    /// Chi ca nhan: chu the chi thao tac ban ghi cua chinh minh (loc theo <see cref="IChuTheHienTai.ChuTheId"/>), khong theo don vi; khi <see langword="true"/>,
    /// <see cref="DanhSachDonViId"/> rong va <see cref="ChoPhepDonVi"/> luon <see langword="false"/>.
    /// </summary>
    public bool CaNhan { get; }

    public static PhamViDonVi TaoToanHeThong() => new(true, false, new HashSet<Guid>());

    public static PhamViDonVi TaoCaNhan() => new(false, true, new HashSet<Guid>());

    public static PhamViDonVi TaoTheoDonVi(IEnumerable<Guid> danhSachDonViId)
    {
        ArgumentNullException.ThrowIfNull(danhSachDonViId);
        return new PhamViDonVi(false, false, new HashSet<Guid>(danhSachDonViId));
    }

    /// <summary>Don vi <paramref name="donViId"/> nam trong pham vi hay khong; pham vi ca nhan khong cho phep theo don vi.</summary>
    public bool ChoPhepDonVi(Guid donViId) => ToanHeThong || DanhSachDonViId.Contains(donViId);

    public bool Equals(PhamViDonVi? other) =>
        other is not null && ToanHeThong == other.ToanHeThong && CaNhan == other.CaNhan && DanhSachDonViId.SetEquals(other.DanhSachDonViId);

    /// <summary>Ma bam theo noi dung tap (phep XOR giao hoan nen khong phu thuoc thu tu); hai pham vi bang nhau cho cung ma bam.</summary>
    public override int GetHashCode()
    {
        if (ToanHeThong)
        {
            return 1;
        }

        if (CaNhan)
        {
            return 2;
        }

        var maBam = 0;
        foreach (var donViId in DanhSachDonViId)
        {
            maBam ^= donViId.GetHashCode();
        }

        return HashCode.Combine(false, maBam);
    }
}
