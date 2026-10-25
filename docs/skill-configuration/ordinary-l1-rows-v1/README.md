# Four existing ordinary L1 source rows consume sealed configuration

GS **1/2/3/6**, respectively empty-slot/glove/blade/staff ordinary attack, now construct their already-existing `BasicAttackSourceRow` from a **1,864-byte original-source-sealed snapshot** and six explicit master cells. All four full records and serialized bytes remain identical. This is configuration consumption, not new skill, level, cost, effect or runtime admission.

## Inventory and coherent cohort

The cross-provider scan found **five literal-built source `Row` API candidates**: the four ordinary rows here plus Daxumi41 L1. Daxumi has a distinct damage-plus-defense-amplifier shape and remains for a separate bounded change. This count is not a claim that every constant or other configuration gap is closed: the inventory explicitly records passive Dacheng values, Jingang NPC coefficient constructors and Lieyang intent/owner shapes separately. Already-configured Luohan/child, Jiaye/child, Weituo/child, Wenshu/child and Fuhu row families are not repeated.

The selected four rows share the actual original producer `script/skill/普通攻击/普通攻击.lua` at GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`, Git blob `c053160a0741ef5be58f94fb331e0213ed79fa5e`, SHA-256 `b2d12b8bdea5ef17bc9b9c5c4e4746e1d5c414d47fce24c56e59ebcd7a258df1`, **982 bytes**. Its original comment says 暗器普通攻击, but the distinct original master rows really reference this shared path; no per-weapon Lua or renamed source identity is invented. Original raw path spelling is preserved.

The two original L1 records are:

- `SKILL_LEVEL_MISSLE_ATTRIB[1] = missle_damage_interval,-1` (evidence only; no timer semantics activated).
- `SKILL_MAGIC_DAMAGE_ATTRIB[1] = damage_life,0,0,0,0,0,0,0,100,0,0,0,0,0,100,100`.

Distinct master lines **2/3/4/7**, each with original MaxLevel1, supply range96/96/112/144 and missile prototype74/74/71/1. DamageType0, burst raw17, missile-wait raw6 and missile-count1 are explicit nonblank table cells for each row. The new narrow compiler validates those six exact column names/indices, canonical nonnegative Int32 text and the bounded Type0 domain. It does not implement general blank/default precedence, target masks, weapon permission or time conversion.

## Exact boundaries preserved

Each original provider guard and error remains verbatim, before the shared binder call. The binder separately accepts only IDs1/2/3/6 at L1; other aliases sharing the same Lua are not admitted. It checks each original master ID, line, row hash, raw script path and maximum against the sealed catalog. All four non-Row prefixes and complete non-Row tails are byte-identical, including `ValidateSource` witnesses, Resolve/sampling, clocks, collision/geometry adapters, equipment and target policy, RNG order, recipe/receipt strings and save behavior.

The new source seal is checked before JSON parsing, uses an8 KiB size budget and retains detached immutable values. It does not depend on `RuntimeSkillCostSource` or `MobileSkillRuntimeConfiguration`; no cost-profile variation can select new ordinary row parameters. The whole original damage vector is preserved rather than rebuilding it from X. The shared producer is deduplicated, but four master identities and four serialized row IDs remain separate.

## Configuration-only verification

The focused checker references the real Host, not signature/reader stubs. It verifies original helper/table/script byte lengths, SHA-256 and Git blobs, statically reproduces both source records, compares all244 original master cells, and checks four full records plus exact JSON serialization. It verifies179 bounded rejection cases and demonstrates that the pure compilers consume changed valid source/master values rather than returning hidden literals. Snapshot byte corruption, truncation, oversize, duplicate/missing/misindexed records, malformed vectors/cells and invalid source/level domains reject.

To materialize the exact original script from the already-published source bundle, without invoking Lua:

```sh
python - <<'PYCODE'
import base64,json
from pathlib import Path
bundle=json.loads(Path('config/skill-configuration/literal-sources.inventory-21.v1.json').read_text())
source=next(s for s in bundle['scripts'] if s['gitBlob']=='c053160a0741ef5be58f94fb331e0213ed79fa5e')
Path('/tmp/ordinary-original.lua').write_bytes(base64.b64decode(source['base64']))
PYCODE
dotnet run --project tools/ordinary-l1-row-configuration-integrity/OrdinaryL1RowConfigurationIntegrity.csproj -c Release -- <repository-root> /tmp/ordinary-original.lua
dotnet build tools/configuration-startup-preflight/ConfigurationStartupPreflight.csproj -c Release --disable-build-servers -m:1
dotnet tools/configuration-startup-preflight/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll --source-root <repository-root>
```

Actual Host+checker and Host+preflight builds each pass with zero warnings/errors. No original GS/Lua execution, Host entry point, store, listener, cast, gameplay, RNG, Unity/GPU or broad regression was run.

## Additive v6 preflight

Only one already-reviewed v5 source pin changes: the Host project containing the new embedded-resource line. Seven provider/compiler/binder paths become newly reviewed and the single resource is added: **43 source pins /42 resources /unchanged29 runtime sources /26 cost rows**. V6 invokes only the four existing Row providers, adds their frozen serialization hashes, and emits67 JSONL lines. All61 prior v5 non-checkpoint observations remain identical. Eight altered source/project pins and one altered v6 manifest reject before consumer output. Historical expected.v1–v5 and their evidence are untouched.

The four row hashes are listed in `preflight-lock-delta.v6.json`; dated result SHA-256 is `dc194c1c3c5d79019f520aac046148782cbbb2f315fd3a4fa83578afec13e7de`. The new expected.v6 hash is `94b4797a1fd8a4d42ff4122a50c25f53b098b92c16de64b40fd124ae96c75cdd`.

Completeness/unified/literal/default query inputs are unchanged; there is no readability, missing-script, unsupported-level or unknown-max change. Nine newly raw-byte-pinned paths need exact `-text` protection (seven code files, snapshot JSON and expected.v6). The Host project is already protected. Root owns checkout fixture, shared integration and Git publication.
