using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BaseAuth.ArchitectureTests.KienTruc;

/// <summary>
/// Luat cu phap bang Roslyn (<c>Microsoft.CodeAnalysis.CSharp</c>, KTB-TEST-01): KTB-AT-23 (Handler khong catch), KTB-AT-37 (SQL khong nhac schema module khac),
/// va thay the SonarAnalyzer (ADR-0007 QD 8, CH-01 (B)): S108 (khoi long nhau rong), S2486 (nuot exception).
/// </summary>
internal static class CuPhapLuat
{
    private static readonly string[] HamSql =
    [
        "FromSql", "FromSqlInterpolated", "SqlQuery", "SqlQueryRaw", "ExecuteSql", "ExecuteSqlAsync", "ExecuteSqlInterpolated", "ExecuteSqlInterpolatedAsync", "Sql",
    ];

    public static SyntaxNode Doc(string nguon) => CSharpSyntaxTree.ParseText(nguon, new CSharpParseOptions(LanguageVersion.Latest)).GetRoot();

    /// <summary>KTB-AT-23: kieu ten ket thuc <c>Handler</c> khong co khoi <c>catch</c>.</summary>
    public static List<string> KiemTraAt23(string tenTep, string nguon)
    {
        var viPham = new List<string>();
        foreach (var kieu in Doc(nguon).DescendantNodes().OfType<TypeDeclarationSyntax>().Where(k => k.Identifier.ValueText.EndsWith("Handler", StringComparison.Ordinal)))
        {
            foreach (var c in kieu.DescendantNodes().OfType<CatchClauseSyntax>())
            {
                viPham.Add($"KTB-AT-23 [{tenTep}:{DongSo(c)}]: kieu {kieu.Identifier.ValueText} co khoi catch; loi nghiep vu dung Result/LoiMien, exception de GlobalExceptionHandler xu ly");
            }
        }

        return viPham;
    }

    /// <summary>
    /// KTB-AT-37: trong <c>*.Modules.&lt;M&gt;.*</c>, doi so chuoi (literal, noi suy, hang) cua ham SQL khong chua <c>&lt;schema_n&gt;.</c> hoac <c>"&lt;schema_n&gt;".</c> cua module N khac M
    /// (khong phan biet hoa thuong).
    /// </summary>
    public static List<string> KiemTraAt37(string tenTep, string module, IReadOnlyCollection<string> tapSchemaKhac, string nguon)
    {
        var viPham = new List<string>();
        var goc = Doc(nguon);
        // Hang theo ten day du (lop.hang): hai lop co hang trung ten khong doc nham gia tri cua nhau.
        var hang = goc.DescendantNodes().OfType<VariableDeclaratorSyntax>()
            .Where(v => v.Initializer?.Value is not null && (v.Parent?.Parent is FieldDeclarationSyntax { Modifiers: var m } && m.Any(SyntaxKind.ConstKeyword) || v.Parent?.Parent is LocalDeclarationStatementSyntax { IsConst: true }))
            .Select(v => (Lop: v.Ancestors().OfType<TypeDeclarationSyntax>().FirstOrDefault()?.Identifier.ValueText ?? string.Empty, Ten: v.Identifier.ValueText, GiaTri: v.Initializer!.Value))
            .ToList();

        foreach (var goi in goc.DescendantNodes().OfType<InvocationExpressionSyntax>().Where(g => HamSql.Contains(TenHam(g), StringComparer.Ordinal)))
        {
            var lopHienTai = goi.Ancestors().OfType<TypeDeclarationSyntax>().FirstOrDefault()?.Identifier.ValueText ?? string.Empty;
            var chuoi = string.Concat(goi.ArgumentList.Arguments.Select(a => LayChuoi(a.Expression, hang, lopHienTai, 0)));
            foreach (var schema in tapSchemaKhac)
            {
                // Ranh gioi tu: 'xto_chuc.' khong khop schema 'to_chuc'.
                var ten = Regex.Escape(schema);
                if (Regex.IsMatch(chuoi, $"(?<![A-Za-z0-9_]){ten}\\.|(?<![A-Za-z0-9_])\"{ten}\"\\.", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2)))
                {
                    viPham.Add($"KTB-AT-37 [{tenTep}:{DongSo(goi)}]: SQL trong module {module} nhac schema {schema} cua module khac");
                }
            }
        }

        return viPham;
    }

    /// <summary>S108 (thay SonarAnalyzer): khoi long nhau rong (khong lenh, khong chu thich) trong cau lenh dieu khien.</summary>
    public static List<string> KiemTraS108(string tenTep, string nguon)
    {
        var viPham = new List<string>();
        foreach (var khoi in Doc(nguon).DescendantNodes().OfType<BlockSyntax>().Where(k => k.Statements.Count == 0 && k.Parent is not (BaseMethodDeclarationSyntax or AccessorDeclarationSyntax or AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or ArrowExpressionClauseSyntax)))
        {
            if (!khoi.OpenBraceToken.TrailingTrivia.Concat(khoi.CloseBraceToken.LeadingTrivia).Any(t => t.IsKind(SyntaxKind.SingleLineCommentTrivia) || t.IsKind(SyntaxKind.MultiLineCommentTrivia)))
            {
                viPham.Add($"S108 [{tenTep}:{DongSo(khoi)}]: khoi long nhau rong; them lenh hoac chu thich giai thich, khong de {{}}");
            }
        }

        return viPham;
    }

    /// <summary>S2486 (thay SonarAnalyzer, NTLV CAM-07): <c>catch</c> nuot exception — khong throw, khong dung bien exception, khong goi ham xu ly/ghi log, khong chu thich.</summary>
    public static List<string> KiemTraS2486(string tenTep, string nguon)
    {
        var viPham = new List<string>();
        foreach (var c in Doc(nguon).DescendantNodes().OfType<CatchClauseSyntax>())
        {
            // Huy co chu dich (tat dich vu theo CancellationToken) khong phai nuot loi: S2486 cung mien OperationCanceledException.
            if (c.Declaration?.Type.ToString() is "OperationCanceledException" or "TaskCanceledException" or "System.OperationCanceledException")
            {
                continue;
            }

            var thanBlock = c.Block;
            var coChuThich = thanBlock.DescendantTrivia().Any(t => t.IsKind(SyntaxKind.SingleLineCommentTrivia) || t.IsKind(SyntaxKind.MultiLineCommentTrivia));
            var ten = c.Declaration?.Identifier.ValueText;
            var xuLy = thanBlock.DescendantNodes().Any(n => n is ThrowStatementSyntax or ThrowExpressionSyntax or InvocationExpressionSyntax or ObjectCreationExpressionSyntax)
                       || (ten is not null && thanBlock.DescendantNodes().OfType<IdentifierNameSyntax>().Any(i => string.Equals(i.Identifier.ValueText, ten, StringComparison.Ordinal)));
            if (!xuLy && !coChuThich)
            {
                viPham.Add($"S2486 [{tenTep}:{DongSo(c)}]: catch nuot exception, phai throw, ghi log hoac xu ly co chu dich");
            }
        }

        return viPham;
    }

    private static string TenHam(InvocationExpressionSyntax goi) => goi.Expression switch
    {
        MemberAccessExpressionSyntax m => m.Name.Identifier.ValueText,
        IdentifierNameSyntax i => i.Identifier.ValueText,
        _ => string.Empty,
    };

    private static string LayChuoi(ExpressionSyntax bieuThuc, List<(string Lop, string Ten, ExpressionSyntax GiaTri)> hang, string lopHienTai, int doSau)
    {
        if (doSau > 4)
        {
            return string.Empty;
        }

        return bieuThuc switch
        {
            LiteralExpressionSyntax l => l.Token.ValueText,
            InterpolatedStringExpressionSyntax n => string.Concat(n.Contents.Select(c => c is InterpolatedStringTextSyntax t ? t.TextToken.ValueText : "{}")),
            BinaryExpressionSyntax b when b.IsKind(SyntaxKind.AddExpression) => LayChuoi(b.Left, hang, lopHienTai, doSau + 1) + LayChuoi(b.Right, hang, lopHienTai, doSau + 1),
            ParenthesizedExpressionSyntax p => LayChuoi(p.Expression, hang, lopHienTai, doSau + 1),
            IdentifierNameSyntax i => GiaTriHang(hang, lopHienTai, i.Identifier.ValueText, lopHienTai, doSau),
            MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax lop } m => GiaTriHang(hang, lop.Identifier.ValueText, m.Name.Identifier.ValueText, lopHienTai, doSau),
            _ => string.Empty,
        };
    }

    // Hang cung lop truoc; khong co thi lay moi hang cung ten (bao thu: du am tinh con hon bo sot).
    private static string GiaTriHang(List<(string Lop, string Ten, ExpressionSyntax GiaTri)> hang, string lop, string ten, string lopHienTai, int doSau)
    {
        var cungTen = hang.Where(h => string.Equals(h.Ten, ten, StringComparison.Ordinal)).ToList();
        var chon = cungTen.Where(h => string.Equals(h.Lop, lop, StringComparison.Ordinal)).ToList();
        return string.Concat((chon.Count > 0 ? chon : cungTen).Select(h => LayChuoi(h.GiaTri, hang, lopHienTai, doSau + 1)));
    }

    private static int DongSo(SyntaxNode nut) => nut.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
}
