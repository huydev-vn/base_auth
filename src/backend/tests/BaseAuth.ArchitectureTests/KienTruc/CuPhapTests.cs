using BaseAuth.ArchitectureTests.TuDienThuatNgu;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests.KienTruc;

/// <summary>KTB-AT-23, KTB-AT-37 (ROS) va S108/S2486 thay SonarAnalyzer (ADR-0007 QD 8): Roslyn doc nguon <c>src/backend</c> (khong test) va dung ca vi pham.</summary>
public sealed class CuPhapTests
{
    private static readonly Lazy<IReadOnlyList<(string Tep, string Noi)>> NguonThat = new(() =>
    [
        .. new[] { "Foundation", "Hosts", "Modules" }
            .SelectMany(t => ThuMucRepo.LietKeTep(Path.Combine(ThuMucRepo.Backend, t), "*.cs"))
            .Where(t => !t.EndsWith(".g.cs", StringComparison.Ordinal) && !t.EndsWith(".Designer.cs", StringComparison.Ordinal) && !t.EndsWith("ModelSnapshot.cs", StringComparison.Ordinal))
            .Select(t => (Path.GetRelativePath(ThuMucRepo.Backend, t).Replace('\\', '/'), File.ReadAllText(t))),
    ]);

    [Fact]
    public void Nguon_KhiQuetTatCaTepBackend_KhongViPhamLuatCuPhap()
    {
        NguonThat.Value.Count.ShouldBeGreaterThan(100);
        var tapSchema = TuDienDaDoc.DocTep(Path.Combine(ThuMucRepo.Goc, "docs", "rules", "tu-dien-thuat-ngu.md"), null).TapSchema;
        var viPham = new List<string>();
        foreach (var (tep, noiDung) in NguonThat.Value)
        {
            viPham.AddRange(CuPhapLuat.KiemTraAt23(tep, noiDung));
            viPham.AddRange(CuPhapLuat.KiemTraS108(tep, noiDung));
            viPham.AddRange(CuPhapLuat.KiemTraS2486(tep, noiDung));
            var phan = tep.Split('/');
            if (phan.Length > 2 && string.Equals(phan[0], "Modules", StringComparison.Ordinal))
            {
                var schemaModule = ChuyenTen.SangSnake(phan[1]);
                viPham.AddRange(CuPhapLuat.KiemTraAt37(tep, phan[1], [.. tapSchema.Where(s => !string.Equals(s, schemaModule, StringComparison.Ordinal))], noiDung));
            }
        }

        viPham.ShouldBeEmpty();
    }

    [Fact]
    public void Handler_KhiCoKhoiCatch_ThatBai()
    {
        const string nguon = "class TaoDonViHandler { void Handle() { try { Lam(); } catch (Exception e) { Log(e); } } void Lam() { } void Log(object o) { } }";

        CuPhapLuat.KiemTraAt23("a.cs", nguon).ShouldHaveSingleItem().ShouldContain("KTB-AT-23");
        CuPhapLuat.KiemTraAt23("a.cs", "class TaoDonViService { void Lam() { try { } catch (Exception) { throw; } } }").ShouldBeEmpty();
        CuPhapLuat.KiemTraAt23("a.cs", "class TaoDonViHandler { void Lam() { } }").ShouldBeEmpty();
    }

    [Theory]
    [InlineData("db.Database.ExecuteSql($\"select * from phan_quyen.vai_tro where id = {id}\");", true)]
    [InlineData("db.Database.ExecuteSqlAsync($\"select * from \\\"phan_quyen\\\".vai_tro\");", true)]
    [InlineData("const string Bang = \"PHAN_QUYEN.vai_tro\"; db.Database.ExecuteSql($\"x\"); db.Vai.FromSql(Bang);", true)]
    [InlineData("migrationBuilder.Sql(\"create view to_chuc.v_xem as select 1\" + \" from phan_quyen.vai_tro\");", true)]
    [InlineData("db.Database.ExecuteSql($\"select * from to_chuc.don_vi where id = {id}\");", false)]
    [InlineData("var chuoi = \"phan_quyen.vai_tro\"; Console.Out.Flush();", false)]
    public void Sql_KhiNhacSchemaModuleKhac_ThatBai(string thanh, bool coViPham)
    {
        var nguon = $"class DonViRepo {{ void Lam(dynamic db, dynamic migrationBuilder, Guid id) {{ {thanh} }} }}";

        var viPham = CuPhapLuat.KiemTraAt37("to-chuc.cs", "ToChuc", ["phan_quyen", "dinh_danh"], nguon);

        (viPham.Count > 0).ShouldBe(coViPham);
        viPham.ShouldAllBe(v => v.Contains("KTB-AT-37", StringComparison.Ordinal));
    }

    [Fact]
    public void Sql_KhiTenSchemaLaDuoiCuaTuKhacHoacHangTrungTenOHaiLop_DocDungTungLop()
    {
        // 'xphan_quyen.' khong phai schema phan_quyen (ranh gioi tu); hai lop co hang cung ten 'Bang' khac gia tri khong doc nham nhau.
        const string nguon = """
            class DonViRepo { const string Bang = "to_chuc.don_vi"; void Lam(dynamic db) { db.Database.ExecuteSql($"select * from xphan_quyen.vai_tro"); db.Vai.FromSql(Bang); } }
            class VaiTroRepo { const string Bang = "phan_quyen.vai_tro"; void Lam(dynamic db) { db.Vai.FromSql(VaiTroRepo.Bang); } }
            """;

        var viPham = CuPhapLuat.KiemTraAt37("to-chuc.cs", "ToChuc", ["phan_quyen"], nguon);

        viPham.ShouldHaveSingleItem().ShouldContain("KTB-AT-37");
        viPham[0].ShouldContain(":2]");
    }

    [Fact]
    public void S108_KhiKhoiLongNhauRong_ThatBai()
    {
        CuPhapLuat.KiemTraS108("a.cs", "class A { void M(bool b) { if (b) { } } }").ShouldHaveSingleItem().ShouldContain("S108");
        CuPhapLuat.KiemTraS108("a.cs", "class A { void M(bool b) { while (b) { /* cho tin hieu */ } } }").ShouldBeEmpty();
        CuPhapLuat.KiemTraS108("a.cs", "class A { void M() { } A() { } int P { get { return 1; } } }").ShouldBeEmpty();
        CuPhapLuat.KiemTraS108("a.cs", "class A { void M() { try { Lam(); } finally { } } void Lam() { } }").ShouldHaveSingleItem();
    }

    [Fact]
    public void S2486_KhiCatchNuotException_ThatBai()
    {
        CuPhapLuat.KiemTraS2486("a.cs", "class A { void M() { try { Lam(); } catch (Exception) { } } void Lam() { } }").ShouldHaveSingleItem().ShouldContain("S2486");
        CuPhapLuat.KiemTraS2486("a.cs", "class A { int M() { try { Lam(); return 1; } catch { return 0; } } void Lam() { } }").ShouldHaveSingleItem();
        CuPhapLuat.KiemTraS2486("a.cs", "class A { void M() { try { Lam(); } catch (Exception e) { Log(e); } } void Lam() { } void Log(object o) { } }").ShouldBeEmpty();
        CuPhapLuat.KiemTraS2486("a.cs", "class A { int M() { try { Lam(); return 1; } catch (OperationCanceledException) { return 0; } } void Lam() { } }").ShouldBeEmpty();
        CuPhapLuat.KiemTraS2486("a.cs", "class A { void M() { try { Lam(); } catch (Exception) { throw; } } void Lam() { } }").ShouldBeEmpty();
        CuPhapLuat.KiemTraS2486("a.cs", "class A { void M() { try { Lam(); } catch (InvalidOperationException) { /* bo qua co chu dich */ } } void Lam() { } }").ShouldBeEmpty();
    }
}
