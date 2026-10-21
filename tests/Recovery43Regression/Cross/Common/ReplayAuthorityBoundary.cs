using System.Text.Json.Serialization;
using Jianxia2.BusinessHost;
using Jianxia2.Server.GS.WalkStep;

// Immutable scalar/record and bounded list copies made under actual Host gate.
// Serialization and disk logging must happen after leaving that gate.
internal sealed record ReplayAuthorityBoundary(
    StoredMobileTumoCasts Ledger, StoredMobileBladeRootCombat Rng,
    SourceIdleMpAudit.Mark Mana, long ActualPeerId,
    [property: JsonIgnore] object ActualScope,
    [property: JsonIgnore] NewMobileRuntimeHandle ActualRuntime);
