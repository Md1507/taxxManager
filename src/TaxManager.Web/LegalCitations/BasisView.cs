using TaxManager.Core;
using TaxManager.Data.CalculationHistory;

namespace TaxManager.Web.LegalCitations;

public sealed record BasisView(string Label, CalculationSnapshot Snapshot, LegalBasis Basis)
{
    public string Heading { get; init; } = Label;
    public Uri? SafeUrl => SafeSourceUrl(Basis);

    // Display names for existing sources, including catalogs saved before document numbers
    // were supplied. See docs/legal-source-status.md; this does not verify a source.
    public static string SourceTitle(LegalBasis basis) => SafeSourceUrl(basis)?.AbsoluteUri switch
    {
        "https://xaydungchinhsach.chinhphu.vn/luat-thue-thu-nhap-ca-nhan-119260623093630882.htm"
            => "Luật Thuế thu nhập cá nhân — Văn bản hợp nhất 112/VBHN-VPQH",
        "https://datafiles.chinhphu.vn/cpp/files/vbpq/2026/7/253m-ndcp.signed.pdf"
            => "Nghị định 253/2026/NĐ-CP hướng dẫn Luật Thuế thu nhập cá nhân",
        _ when !string.IsNullOrWhiteSpace(basis.DocumentNumber) => "Văn bản " + basis.DocumentNumber,
        _ => "Chưa ghi tên văn bản"
    };

    public static Uri? SafeSourceUrl(LegalBasis basis) => Uri.TryCreate(basis.SourceUrl, UriKind.Absolute, out var uri) &&
        uri.Scheme == Uri.UriSchemeHttps && string.IsNullOrEmpty(uri.UserInfo) &&
        !uri.IsLoopback && uri.HostNameType == UriHostNameType.Dns ? uri : null;
}
