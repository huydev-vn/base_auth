namespace BaseAuth.ArchitectureTests.TuDienThuatNgu;

internal sealed record DongThuatNgu(string Muc, string KhaiNiem, IReadOnlyList<string> DinhDanh, IReadOnlyList<GiaTriDb> CotDb, IReadOnlyList<string> DoanUrl, string DinhNghia, int SoCot, string Nguon)
{
    public string DinhDanhDau => DinhDanh.Count > 0 ? DinhDanh[0] : string.Empty;

    public override string ToString() => $"{Nguon} muc {Muc}: {KhaiNiem} ({string.Join("; ", DinhDanh)})";
}
