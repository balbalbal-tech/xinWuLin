using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using G = XinWuLin.GenericNewQuest;
namespace XinWuLin.All31ManualLevel.Persistence;

public sealed partial class FreshCombatQuestStore
{
    public const int OrdinaryGroundSchema = 23;
    public const string OrdinaryGroundProfile = "NEW-ordinary-ground-on-guide1267-fresh-v1";
    public const string OrdinaryGroundItemKey = "NEW-mobile-item-v1:31827";
    public const int MaximumGroundDecisions = 4096;
    public const int MaximumGroundAvailable = 128;
    public const int MaximumGroundPickups = 4096;
    public const int MaximumGroundItemQuantity = 9999;
    public const string GroundItemSourceSha256 = "24fba180f4034155185a7d8b69eb41ba1512bf76887d7d2e3e0537e0ed5374d8";
    public static string OrdinaryGroundPolicySha256 => G.Policy.Hash(new {
        Version = "NEW-deterministic-one-arrowhead-map3-prototype1184-v1", SourceMetadata = GroundItemSourceSha256,
        Registry = All31Registry.FileSha256, Map = 3, Prototype = 1184, Item = 31827,
        ItemKey = OrdinaryGroundItemKey, Quantity = 1, Stack = MaximumGroundItemQuantity,
        MaximumGroundDecisions, MaximumGroundAvailable, MaximumGroundPickups,
        Exclusions = "all-other-deaths-no-item; task-items-and-training1009-never-granted",
        Pickup = "same-owner-live-map-epoch-instance-root-cas-range1.5-server-geometry",
        Expiry = "none-within-finite-experiment; old-map-epoch-offers-are-not-pickable",
        SourceClaim = "item-and-monster-identity-only-not-original-drop-rate-or-table" });
    public static string OrdinaryGroundManifest => G.Policy.Hash(new {
        Version = 1, Schema = OrdinaryGroundSchema, Profile = OrdinaryGroundProfile,
        Preserved1267Manifest = Default1267Manifest, GroundPolicy = OrdinaryGroundPolicySha256,
        Migration = "none", Activation = "explicit-fresh-only-no-default-host-route",
        Restore = "cold-history-verified; runtime-owner-rebind-not-validated; no-player-route" });
    public bool IsOrdinaryGroundProfile => marker.Profile == OrdinaryGroundProfile;
    // Reviewed 1267 behavior family only. This is not schema/wire compatibility.
    private static bool IsDefault1267ReviewedFamily(string profile) =>
        profile is Default1267Profile or OrdinaryGroundProfile;

    public static FreshCombatQuestStore CreateOrdinaryGroundFresh(string directory, PinnedPolicy policy,
        QuestWorldPosition position, All31Registry registry, G.Deployment normal,
        G.Deployment reviewed, OrdinaryGenericFreshCreationPolicy creation, TimeProvider? clock = null)
    {
        RequireDefault1267(normal, reviewed, creation);
        if (Directory.Exists(directory) || File.Exists(directory)) throw Conflict("ground23_new_directory_only");
        return CreateInternal(directory, policy, position, registry, clock, false,
            deployment: normal, ordinaryLife: true, ordinaryCreation: creation,
            trainingEquipment: true, trainingDamage: true, ordinaryGround: true);
    }
    public static FreshCombatQuestStore OpenOrdinaryGroundFresh(string directory, PinnedPolicy policy,
        All31Registry registry, G.Deployment normal, G.Deployment reviewed,
        OrdinaryGenericFreshCreationPolicy creation, IQuestStoreFaultInjector? faults = null, TimeProvider? clock = null)
    {
        RequireDefault1267(normal, reviewed, creation);
        return OpenInternal(directory, policy, registry, faults, clock, false,
            deployment: normal, ordinaryLife: true, ordinaryCreation: creation,
            trainingEquipment: true, trainingDamage: true, ordinaryGround: true);
    }
    private static void ValidateOrdinaryGroundMarker(Marker m, bool expected)
    {
        if (!expected)
        {
            if (m.OrdinaryGroundManifestSha256 is not null || m.Profile == OrdinaryGroundProfile)
                throw Conflict("ground23_foreign_marker");
            return;
        }
        if (m.Profile != OrdinaryGroundProfile || m.SchemaVersion != OrdinaryGroundSchema ||
            m.OrdinaryGroundManifestSha256 != OrdinaryGroundManifest || m.Default1267ManifestSha256 is not null ||
            m.GenericDeploymentSha256 != Default1267OrdinaryDeployment || m.CombinedManifestSha256 is not null ||
            m.GsFreshManifestSha256 is not null || m.GsFreshIdentity is not null)
            throw Conflict("ground23_manifest_identity");
    }
    private static void ValidateOrdinaryGroundReviewedPartition(Aggregate a)
    {
        // Same reviewed content constraints, checked against the distinct schema23 identity.
        // Never relabel a schema23 aggregate as schema22 even in a validation projection.
        var p = a.ReviewedGuides1267;
        if (a.Profile != OrdinaryGroundProfile || a.SchemaVersion != OrdinaryGroundSchema ||
            a.MultiEquipment is not null || a.GsStarter is not null || a.Equipment is null ||
            !CombinedPartitionShape(p) || p!.Revision > 4 || p.Transactions.Any(x =>
                x.Transaction.After.Quests.Any(q => q.QuestId != 1267) ||
                x.Transaction.After.Rewards.Any(r => r.QuestId != 1267) ||
                x.Transaction.After.TotalEarned is not (0 or 650)))
            throw Conflict("ground23_reviewed_partition_scope");
    }
}
