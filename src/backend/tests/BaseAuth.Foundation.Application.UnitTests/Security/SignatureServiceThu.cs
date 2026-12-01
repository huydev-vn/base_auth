using System.Security.Cryptography;
using BaseAuth.Foundation.Application.Security;

namespace BaseAuth.Foundation.Application.UnitTests.Security;

/// <summary>
/// Cai dat thu cua port ky so chi trong project test (QD-029: base khong co cai dat mac dinh): ECDSA P-256 + SHA-256 tren <c>System.Security.Cryptography</c>,
/// mo phong cai dat du an theo chung thu so cua co quan co tham quyen.
/// </summary>
public sealed class SignatureServiceThu : ISignatureService, IDisposable
{
    private readonly ECDsa _khoa = ECDsa.Create(ECCurve.NamedCurves.nistP256);

    public async ValueTask<byte[]> TaoSignatureAsync(Stream noiDung, CancellationToken cancellationToken)
    {
        var bam = await BamAsync(noiDung, cancellationToken).ConfigureAwait(false);
        return _khoa.SignHash(bam);
    }

    public async ValueTask<bool> LaSignatureHopLeAsync(Stream noiDung, ReadOnlyMemory<byte> signature, CancellationToken cancellationToken)
    {
        var bam = await BamAsync(noiDung, cancellationToken).ConfigureAwait(false);
        return _khoa.VerifyHash(bam, signature.Span);
    }

    public void Dispose() => _khoa.Dispose();

    private static async Task<byte[]> BamAsync(Stream noiDung, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(noiDung);
        return await SHA256.HashDataAsync(noiDung, cancellationToken).ConfigureAwait(false);
    }
}
