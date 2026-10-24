# Source NPC/monster behavior configuration query

`SourcePopulationAudit.LoadImportedConfiguration(reference)` returns the existing strictly pinned bundle. `configuration.ReadBehavior(sourceRowId)` now exposes all 54 original cells and explicit source-column views for respawn frames (9), AI type (23), AI interval frames (24), drop file (37), drop count (38), BossAISetting (46), and behavior-tree script (52). Original GS headers are retained and must agree across template shards; the behavior projection checks each named column's exact header before attaching its label.

Identity is the original physical template row, not its name or hash alone. Field keys prefix the source revision and append `:cell:{zeroBasedColumn}` to that row's source key. All 4952 rows, including description rows, blank names and duplicate names, remain distinct. Raw strings are never trimmed or rewritten. Integer is only invariant Int32 lexical classification: it does not validate domain, interpret zero, evaluate a formula, convert frames to seconds or schedule respawn. Empty and opaque are distinct states; out-of-range numbers remain opaque.

Nonempty drop/AI/script strings are `UnresolvedSourceReference`, not verified files or executable references. Empty strings are `NotReferenced`, not a statement about inherited/default native behavior. Drop table loading, probabilities, quantities, boss AI, script arguments, conditions and behavioral semantics are explicitly unbound. No file is opened from these strings. All returned views have `RuntimeEnabled == false`.

`configuration.ReadPlacementScript(sourceGsMapId, originKey)` exposes the existing exact script text and raw hex, prefixes the source revision and preserves fixed/dynamic identity in the script key and carries the placement's Imported/Unlinked status. It does not resolve a template by display name or promote an unlinked record. Native positions, unknown opaque fields, duplicate templates, null model bindings and the existing NEW display fallback are untouched.

## Validation boundary

At xinWuLin base `7a1078e5fdb2a885f19682b75ee886b817460034`, 39 original template shards were independently verified against their manifest's compressed and decoded sizes/hashes. All 4952 physical row hashes/keys and 54-cell layouts matched; the seven named header positions matched throughout (267408 source fields). Nonempty values include 3675 respawn fields, 889 drop-file fields, 77 BossAISetting fields and 103 behavior-tree fields; these counts include description/opaque rows and are not counts of supported behaviors.

The two production C# files pass an isolated .NET 8 compile with external reader/portable-file dependency signatures checked against the pinned production source. Those external signatures are compile-only substitutes, not runtime validation or a full Host build. No gameplay, listeners, original GS binary, script execution or functional tests were run. Configuration-first work does not imply runtime admission.
