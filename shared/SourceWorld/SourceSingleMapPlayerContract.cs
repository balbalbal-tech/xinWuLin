using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared.SourceWorld;

public sealed record SourceSingleMapPlayerIdentity(string Profile,SourceSingleMapPlanIdentity Domain,string PopulationPreparationSha256,string PolicySha256);

// Explicit NEW component admission. This is not original native footprint recovery.
public static class SourceSingleMapPlayerContract
{
    public const string Profile="NEW-single-map-player-component-v1";
    public const string AuthoritativeProfile="NEW-single-map-owner-motion-component-v2";
    public const string ProgressProfile="NEW-single-map-confirmed-progress-component-v2";
    public const string PersistentProfile="NEW-single-map-persistent-progress-component-v1";
    public const string PersistenceSchema="NEW-single-map-player-save-v1";
    public static bool IsPersistent(SourceSingleMapPlayerIdentity? value)=>value?.Profile==PersistentProfile;
    public const double AuthoritativeSegmentMetres=2;
    public const double StationaryExclusionRadius=1;
    public const float Speed=4;
    public static string PolicySha256 {get;}=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
        Profile+"/one-player/fresh-owned-session/no-listener/metric-point-pinned-nav/owned-rectangular-typed-world/stationary-root-radius1/single-inflight-target/target-segment/speed4/no-gameplay"))).ToLowerInvariant();
    public static SourceSingleMapPlayerIdentity Create(SourceSingleMapPlanIdentity domain,string populationPreparationSha256)
    {var value=new SourceSingleMapPlayerIdentity(Profile,domain,populationPreparationSha256,PolicySha256);Validate(value);return value;}
    public static string AuthoritativePolicySha256 {get;}=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
        AuthoritativeProfile+"/one-player/fresh-owned-session/no-listener/metric-point-pinned-nav/owned-rectangular-typed-world/stationary-root-radius1/authority-terminal-after-exact-token-and-durable-snapshot/latest-pending-goal/segment2/real-origin-revalidation/no-predicted-arrival49/explicit-stop49/speed4/no-gameplay"))).ToLowerInvariant();
    public static bool IsProgress(SourceSingleMapPlayerIdentity? value)=>value?.Profile is ProgressProfile or PersistentProfile;
    public static bool IsAuthoritative(SourceSingleMapPlayerIdentity? value)=>value?.Profile is AuthoritativeProfile or ProgressProfile or PersistentProfile;
    public static string ProgressPolicySha256 {get;}=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
        ProgressProfile+"/one-player/fresh-owned-session/no-listener/pinned-nav-owned-WOR/stationary-root-radius1/owner-wire-v2-progress2976/actual-step-after-existing-save/epoch-operation-sequence-frame-revisions/confirmed-only-interpolation64/ordered-corners/no-extrapolation/render-delta-cap125ms/edge-duration1to125ms/latest-pending-goal/segment2/no-predicted49/explicit-stop49/speed4/no-gameplay"))).ToLowerInvariant();
    public static string PersistentPolicySha256 {get;}=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
        PersistentProfile+"/save-schema:"+PersistenceSchema+"/exact-domain-population-player/new-or-validated-reopen/no-legacy-migration/held-file-identity-and-hash/no-overwrite-new/atomic-owned-replace/preserve-preexisting-on-startup-failure/new-runtime-leases-and-operation-scope/no-listener/no-connect/"+ProgressPolicySha256))).ToLowerInvariant();
    public static SourceSingleMapPlayerIdentity CreatePersistent(SourceSingleMapPlanIdentity domain,string populationPreparationSha256)
    {var value=new SourceSingleMapPlayerIdentity(PersistentProfile,domain,populationPreparationSha256,PersistentPolicySha256);Validate(value);return value;}
    public static SourceSingleMapPlayerIdentity CreateProgress(SourceSingleMapPlanIdentity domain,string populationPreparationSha256)
    {var value=new SourceSingleMapPlayerIdentity(ProgressProfile,domain,populationPreparationSha256,ProgressPolicySha256);Validate(value);return value;}
    public static SourceSingleMapPlayerIdentity CreateAuthoritative(SourceSingleMapPlanIdentity domain,string populationPreparationSha256)
    {var value=new SourceSingleMapPlayerIdentity(AuthoritativeProfile,domain,populationPreparationSha256,AuthoritativePolicySha256);Validate(value);return value;}
    public static void Validate(SourceSingleMapPlayerIdentity value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if(value.Profile is not (Profile or AuthoritativeProfile or ProgressProfile or PersistentProfile)||value.PolicySha256!=(IsPersistent(value)?PersistentPolicySha256:IsProgress(value)?ProgressPolicySha256:IsAuthoritative(value)?AuthoritativePolicySha256:PolicySha256)||value.Domain is null||value.Domain.Domain!=SourceSingleMapDisplayProfile.PlanDomain||
            !Hex(value.Domain.ConfigurationSha256)||!Hex(value.Domain.NavigationSha256)||!Hex(value.Domain.PlanSha256)||!Hex(value.PopulationPreparationSha256))
            throw new InvalidDataException("single_map_player_identity");
    }
    private static bool Hex(string? text)=>text is{Length:64}&&text.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
}
