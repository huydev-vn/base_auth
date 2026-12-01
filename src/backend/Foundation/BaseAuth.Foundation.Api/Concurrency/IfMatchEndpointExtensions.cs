using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace BaseAuth.Foundation.Api.Concurrency;

/// <summary>Gan kiem tra <c>If-Match</c> len endpoint (API-15, KTB-SLICE-05).</summary>
public static class IfMatchEndpointExtensions
{
    /// <summary>
    /// Kiem <c>If-Match</c>: <paramref name="batBuoc"/> <see langword="true"/> cho <c>CapNhat</c> (<c>PUT</c>) va <c>Xoa</c> (<c>DELETE</c> dang 3) - thieu thi <c>428</c>; <see langword="false"/> cho hanh dong dang 4
    /// (co header thi kiem tra).
    /// </summary>
    public static TBuilder WithIfMatch<TBuilder>(this TBuilder builder, bool batBuoc = true)
        where TBuilder : IEndpointConventionBuilder
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.WithMetadata(new IfMatchMetadata(batBuoc));
        return builder.AddEndpointFilter<TBuilder, IfMatchFilter>();
    }
}
