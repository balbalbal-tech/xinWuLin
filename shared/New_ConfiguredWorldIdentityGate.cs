namespace Jianxia2.Shared.ConfiguredWorld;

/// <summary>Only the existing catalog/version portion of handshake admission.
/// A match never grants authentication, map entry, capabilities, or save access.</summary>
public static class NewConfiguredWorldIdentityGate
{
 public static bool MatchesRequest(NewConfiguredWorldJoinRequest request,string expectedCatalog)
  =>request.Version==1&&request.Profile==NewConfiguredWorldContract.Profile&&request.CatalogSha256==expectedCatalog;
 public static bool MatchesResult(NewConfiguredWorldJoinResult result,string expectedCatalog)
  =>result.Accepted&&result.CatalogSha256==expectedCatalog&&result.Position is not null;
}
