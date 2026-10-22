# NEW ordinary GS NPC health v2

## Delivered boundary

The default-off `--mobile-gs-npc-health-v2 true` uses the existing ordinary unarmed/basic-attack entry, not a test-only combat mode. It supports stationary map8 spawn28732, prototype1183/model4058, linked by an explicit NEW display adapter to the unique full GS key 无赖. Original GS base HP144 remains source-derived; NEW deployment multipliers1/2/3 produce144/288/432. The JSON declares a multiplier, never a second authoritative baseHP.

Source: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`, `settings/npcs.txt`, Git blob `5e5d855977571fe3d577b615a24ab88ab1d15c57`,699994bytes, SHA256`914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`. Full54-column rows and original row byte hashes remain authoritative. HP is column5. Identity1183/4058 and deployment multipliers are NEW adaptations, not claimed original GS numeric identities. Existing spawn positions/maps are unchanged and are not newly attributed to that GS commit. No worlddb field is gameplay authority here.

No AI, drops, defense4/3, player HP/MP, spell cost or other-skill health domains change. The v2 profile rejects simultaneous learned-skill/root44/endurance/wander/chase/retaliation/observer/equipment-combat modes. It does not claim the other31 production health constraints have all been migrated. Those remain classified in the design inventory, separate from old constants/tests/history.

## Version and persistence rules

- A domain binds schema, complete GS SHA, original row SHA, exact unique template key, NEW display identity, source HP, multiplier and derived maximum. Registry loading verifies the pinned original file and existing display adapter for EVERY current and archive entry. Another real GS template cannot be substituted in a non-current archive under the same display identity. A save's self-consistent hash alone is not authority.
- Trusted archive declarations allow historical validation independently of `current`. Registry instances are immutable and load once per process; deployment changes require restart, not hot editing.
- V1 policy/profile hashes and absent-field JSON bytes remain unchanged. V1 records are never reinterpreted as v2, nor v2 records as v1. A different existing health-domain history cannot be appended to; the user must use compatible fresh history/profile. No automatic user-save conversion is provided.
- NPC remaining HP is NOT persisted as a world save. Cold Host construction validates stored domain/receipt/RNG history exactly, then creates a new native NPC at full configured HP. The test proves this after real nonlethal damage; it does not claim to restore wounded NPC HP.
- The existing compatible pending-cast cancellation path is retained. This batch's cold E2E exercises fully resolved history, not every pending-crash point.
- Original native death transitions temporarily report dead HP1 after the committed HP0 hit. Do not reinterpret this existing sentinel as regeneration. Lethal176/client171 and the source540-frame corpse boundary lead to83/new82 with the same captured domain and full maximum.
- Missing source/archive, ambiguous/empty GS keys, invalid multiplier, forged or cross-domain target maxima and unknown fields fail closed. No names/row numbers are guessed into identities.

## Negotiation and integration

`GsNpcHealthVersion`, `GsNpcHealthAcceptedVersion`, and `GsNpcHealthDomainV2` are independently named feature fields. Default0/null is omitted from v1 JSON. The server's decision helper is pure. Registration rejects before adding/checkpointing an account; login checks credentials before rejection but before ticket/selection/account mutation; resume checks the ticket before rejection but before transfer. Root must combine every feature's pure decision before publishing any negotiated Peer state.

Only apply `COMMON_PATCH_EDITS.json` as coordinated small edits to the seven shared wiring files. Never overwrite other lanes with whole-file snapshots. Replay of all NPC edits from the260 candidate was checked byte-equivalent. The actual Godot constructor argument is in `BusinessMain.MobileReconnect.cs`; `BusinessMain.cs` is unchanged. Its earlier proposed location was corrected before any candidate write.

## Verified tests

`tests/OrdinaryGsHealthDomainV2` performs55 source/domain/shape/archive-negative and legacy-header checks. Host and production-networking test builds completed with0warnings/0errors.

`tests/OrdinaryGsHealthDomainV2Client` runs actual TCP register, character creation, task261, level2 growth, native navigation and portal25→8, actual unarmed187/source impact/durable receipt, lethal176/171, source540 corpse replacement83/new82, nonlethal wound and cold Host read. Only deployment selection changes between multipliers. It also checks old-client register/password-login/valid-token-resume rejection without account/ticket/current-owner mutation, and cross-domain append rejection with unchanged proposal. The same program's optional `legacy` argument runs the old v1 route and cold-read regression.

Final post-hardening runs: v1=38 checks; v2x1=45; v2x2=57; v2x3=65; all exit0. Counts vary with actual source RNG hit/miss outcomes. Each new run uses a fresh output directory. Source tests do not need map data; TCP tests require the authorized original maps package and the candidate's actual projection/navigation/growth/story resources.

Example: `dotnet tests/OrdinaryGsHealthDomainV2Client/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll <candidate-root> <original-maps_s.pak> <fresh-output> 2`. Append `legacy` with multiplier1 for v1. Set `LD_LIBRARY_PATH` to the verified native Lua library. The test changes only its own build-output deployment copy before the first registry load, never the candidate source JSON.

The single serialized full Godot Client build completed with exit0, 0 warnings and 0 errors (1:56.45). It used the same final Client/Shared sources; the subsequent archive hardening changed only the server registry and its focused test. The final Host and source/networking tests were rebuilt and rerun after that hardening. No Git commit/push or user-local operation was performed.
