# Real fresh-only GS/Sex bootstrap root (schema17)

## Actual implementation

`FreshCombatQuestStore.CreateGsFreshBootstrap/OpenGsFreshBootstrap` use the existing Store's exclusive filesystem lease, durable directory preparation, immutable content-addressed aggregate, commit-chain/genesis anchor and strict cold decoder. Profile `NEW-all31-gs-explicit-sex-empty-fresh-v1` is distinct from14/15/16. Manifest pins the existing combined source contract, explicit male/female identity policy hashes, GS namespace/layout, zero-only state and read-only/no-runtime-capability boundary.

The actual root contains GS `GsStarterFresh` revision0 with82 explicit zero words, earnedXP0 and execution disabled; a source-sex creation identity; existing empty MultiEquipment and ReviewedGuides1267; and existing fresh level/life/quest seed. Male and female are explicit request choices, not inferred from career. Existing canonical appearance/policy/version pairs are checked and source identity hashes are regression-compared against actual compiled AdventureInitialPolicy. These hash references do not import Adventure actors, credentials, inventory or quest receipts.

Actual Store character IDs are32 lowercase hex (Guid-N), while equipment instance IDs are64 hex. This implementation binds its partition to the existing real32hex root ID and fresh identity generation1. Earlier unadmitted candidate `GsFreshPartitionBootstrap` used a64hex candidate character and is deliberately NOT reused or treated as a Store format. No truncation/conversion or migration occurs. Identity generation1 is not the connection-generation counter, which stays0.

New profile cannot obtain a runtime `AggregateLease`: `BindAuthenticatedOwner` rejects it. Commit also has a defense-in-depth read-only guard. No MapJoin, generic task, equipment claim, task acceptance, reward or mutation is enabled. Current ordinary seed has no gender field; the new GS identity is the sole explicit source-sex authority within this disabled profile, not a rewrite of an old character.

## Compatibility and negative coverage

Tests create six real roots (two genders × three careers), close/reopen and verify exact committed bytes, namespace identity and empty balances. They verify file-lease exclusion, wrong-sex open, fresh-directory-only creation, old14/15/16 cross-profile rejection, unchanged file fingerprints after rejected/open operations, and absence of new optional fields in old serializers. Runtime-capability rejection leaves root bytes unchanged.

Negative fixtures are copies of successful disposable roots. Tests deliberately update state/commit/genesis hashes after corrupting completion, XP, execution, source sex, required partition/variable or unknown field, so failure exercises semantic/strict decoding rather than only hash mismatch. Rejection must not rewrite the fixture. No real or old user save is changed.

Current schema14/15/16 manifests, field serialization and default factories/entry remain unchanged. New optional marker/aggregate/snapshot fields are omitted when null; old profile reads explicitly reject foreign GS fields. No old profile is admitted by the new factory. The existing frozen full-scene/Client work is untouched.

## Dependencies and testing

Fixed Store base e70fbaf9c2348018790a5b5e03236a855ef08f47 includes NPC's1269 level-up visit fix. NPC concurrently owns only CombinedGuideRootJournal.cs for its next fixes; this slice does not edit that file. Parent authorized this fresh-only empty-root stage after NPC handed over the other Store files.

Test project compiles actual Store+Core sources via the existing small Store project, plus unchanged AdventureInitialPolicy for identity-pin checks. Other dependencies use the previously verified Host output. No full Host/Client/Godot is built or started. Use existing shared lock and unchanged120s / group1024MiB / process768MiB guard:
`dotnet run --project tests/GsFreshProfileStore/Test.csproj -p:HostAssemblyDirectory=<verified-output> -p:UseSharedCompilation=false -p:BuildInParallel=false -- <repo> <fresh-output> <verified-maps>`

This is a real durable empty root, not authenticated lobby creation or a playable GS task profile. Future stages need a separately reviewed manifest/protocol capability and actual261→265 sources/contact, full room/weight/cash/item semantics, task bitmap/action history and same-root XP/instance receipts. Original hook remains unproved; no access is inferred from creating this root. Opening/upgrading this format into active gameplay is not implemented.

## Recorded result

Actual schema17 tests:108 checks,10.78s, peak group474396KiB/process290484KiB. Unchanged existing combined bootstrap/old14/15/16 regression:45 checks,6.52s, peak group428500KiB/process246432KiB. Both exit0, no guard failure. `Compatibility.csproj` compiles the existing unmodified CombinedGuideEquipmentBootstrap Program against the new actual Store source; its ordinary claim/CAS/cold-open checks remain intact. Source/dependency hashes and the actual new manifest hash are in dependencies.json. No full application acceptance is claimed.
