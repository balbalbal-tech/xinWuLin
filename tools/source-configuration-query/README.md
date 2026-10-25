# Unified read-only source configuration query

One **thin dispatcher**, not a new configuration corpus, gameplay engine, readiness
checker or admission policy. Existing readers own parsing, source hashes and all
domain semantics. Their results remain under `readerResult`; no existing reader,
configuration, Host source or default behavior is changed.

Inspected at `9cd7315f69eab6f9410865b55d7ee84274502ef3`: `GsConfigInspect` is a
bounded bootstrap/observation inspector and `configuration-completeness` an
aggregate corpus audit. Neither provides this cross-domain per-entity query.

## Interface

```sh
python tools/source-configuration-query/query.py ROOT views
python tools/source-configuration-query/query.py ROOT skill --id 30023 --level 1
python tools/source-configuration-query/query.py ROOT skill --id 18 --view table-default-diagnostic
python tools/source-configuration-query/query.py ROOT map --namespace client-map \
  --key 10997606fbcb870f23762487239e6a5fa9f7db72:107
python tools/source-configuration-query/query.py ROOT material \
  --key 10997606fbcb870f23762487239e6a5fa9f7db72:0b12f9a1aac6dde4cafd6f5166fc07e4
python tools/source-configuration-query/query.py ROOT item --view restrictions \
  --genre 0 --detail 107 --particular 1
python tools/source-configuration-query/query.py ROOT task --id 924 --view finish-item-links
python tools/source-configuration-query/query.py ROOT task --id 102 --view prize-targets
python tools/source-configuration-query/query.py ROOT npc --view signed-slots \
  --key npcs:914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47:48:755c855309ad8a6c7100c9c99ab823acc59e7b2015605d409ac8e7609857c252
```

`ROOT` is a trusted offline repository root with the published tools/configuration
inputs. No auto-discovery, network request or download occurs. `views` loads no
source data. Each query loads **only its selected domain**.

| Kind | Identity | Read-only views / reused readers |
| --- | --- | --- |
| `skill` | positive source ID; explicit level | `records`: existing `SkillConfigurationIndex.query`; `--profile v1..v4` selects declared inputs; optional `--version` selects a layer within that profile |
| `skill` | positive source ID, no level/version | `table-default-diagnostic`: separate existing diagnostic; opt-in only, no merge or fabricated levels |
| `map` | exact GS/Unity revision and numeric key | existing `MapConfiguration.query`; explicit `gs-map`, `client-map`, `scene`, `teleport` namespaces |
| `material` | exact Unity revision and lowercase GUID | existing optional `MaterialSourceFacts.query`, **map134 recovered snapshot only** |
| `item` | unmodified nonnegative int32 genre/detail/particular | `raw`, `restrictions`, `native-keys`, `native-initial-writes`, `usable-initial-writes`, `genre2-script-initial-writes`; canonical `FindAll`, restriction `FindAll`, exact parsed/stored declaration indexes |
| `task` | positive source main-task ID | `raw`, `references`, `finish-plan`, `finish-item-links`, `prize-targets`, `scalar-prizes`, `progress-declarations`; original `StarterStoryCatalog.SourceAdmission.Tables` and existing immutable source indexes/plans |
| `npc` | exact `npcs:tableSHA:physicalLine:rowSHA` | `raw`, `behavior`, `skill-references`, `signed-slots`, `native-seeds`, `combat-seeds`, `motion-seeds`, `lifecycle-seeds`, `script-initial-hash`; existing owned-template readers |
| `npc-placement` | `--map-id N --origin gs:N:pathSHA:sourceSHA:offset:index` | `raw`, `script`; original placement or script-reference view, distinct from template identity |

The API's historical `SourceMonster*` class names do **not** classify every source
NPC as a combat enemy. Template slots describe conditional initial assignments,
not a current actor. The adapter never calls the selection policy, RNG or cast.

`npc --view native-seeds` forwards the exact-key, ownership-checked
`SourceMonsterTemplateSeeds.ReadTemplate` result without rewriting fields. Its
five initial seeds are NPC kind, vision, table AI, AI-processing interval and
attack speed. The last two remain distinct (`+0xf14` versus `+0xf18`). Raw cells,
parsed/stored integers, conditional consumer operands and unsupported values
remain separate. It does not call AI initialization policies or supply invented
actor observations. `CurrentActorValuesAvailable=false` and
`OriginalTemplateLoadingEstablished=false` survive unchanged. Duplicate names or
native lookup hashes do not select a row; only the full template key is accepted.
Placement origins remain in `npc-placement`, whose views are unchanged. See
`docs/source-monster-template-seeds/` for producer evidence and source scope.

`npc --view combat-seeds` independently forwards the owned exact-row
`SourceMonsterCombatSeeds.ReadTemplate` result: HP, level and four defense source
fields, template bit patterns and conditional initial-store/call arguments.
Unknown HP remains unknown, not fallback 1; signed defense arguments are not
effective defense. No actor-kind gate, repeated template read or initialization
reachability is inferred. This remains a template view, not placement or combat
state. See `docs/source-monster-combat-seeds/`.

`npc --view motion-seeds` forwards the owned exact-row
`SourceMonsterMotionSeeds.ReadTemplate` result for movement speed and three action
durations. Authored/parsed/BYTE/signed/conditional-store values remain distinct;
hurt/dodge/defense destinations remain `18ba/18be/18bc`. Non-five-kind movement
arguments retain the actual actor-kind gate and unchanged separately read `d5`
byte assumption. Kind-5 global values remain null, never template substitutions.
This view does not supply actor observations, current movement, animation binding
or timing conversion. Template and placement identities remain separate. See
`docs/source-monster-motion-seeds/`.

`npc --view lifecycle-seeds` forwards the owned exact-row
`SourceMonsterLifecycleSeeds.ReadTemplate` result for respawn and HP-regeneration
source DWORDs. Exact empty respawn/default0 and regeneration/default1 remain
distinct from nonempty ASCII whitespace/nonnumeric atoi0 in the bounded parser.
Source regeneration58/90 stays
integer58/90, not Boolean1. Raw text, nonempty parsed integer, getter default/value,
template bits and conditional initial-store bits remain separate. No current HP,
regeneration behavior, respawn scheduler or time conversion is supplied; placement
identity is unchanged. See `docs/source-monster-lifecycle-seeds/`.

`npc --view script-initial-hash` forwards the exact owned-template
`SourceMonsterScriptInitialHash.ReadTemplate` result. Authored CP936 bytes, the
79-byte payload, empty direct zero versus nonempty initial hash, name-prelude
eligibility, and separate conditional hash-gate/argument rereads remain intact.
The static `OnCreate`/`d` call descriptor leaves actual actor DWORD `+0x0c` null;
it never substitutes a template or row ID. No AI32 gate is invented: the source
AI2 row also retains its declaration. Lookup, registration, Lua execution and
outcome remain unknown. BodyRadius indexing/schema warnings do not authorize
radius or model mapping. Template and placement identities stay separate. See
`docs/source-monster-script-initial-hash/`.

Item tuples may have several canonical or native declaration candidates. All
candidates and original order survive; no winner is selected. The stored-key
view compares only an exactly representable raw tuple: it does not narrow the
query, prove native insertion/lookup success, or supply inventory availability.

`item --view native-initial-writes` maps the existing owner’s exact parsed-key
and representable stored-key declaration lists through `ForDeclaration`, keeping
all order/duplicates and nullable canonical identities. It exposes common-loader
columns 5/6 and conditional initial writes, **not final price, weight or item
state**. Later family-helper preservation stays `Unknown`; no winner is selected.
Coverage separates 30,132 canonical and 84 native-only projections; 127 unsupported
key rows remain owned/null-field evidence, not fabricated valid-key candidates.
Canonical candidates remain a separate unchanged list. Out-of-range query tuples
are not narrowed or aliased to a stored key. See
`docs/item-configuration/native-base-scalar-initial-write/`.

Task scope is the specific **StarterStory source catalog's original tables**, not
all game tasks. The existing loader compiles metadata transitively, but this tool
does not expose its admission definitions, effective NEW overlays or evaluate
live task/actor state. Unsupported finish plans retain their diagnostics even
when individual item links exist. No finish trace, removal, prize or transaction
is executed. `--resource-root` optionally identifies that trusted resource folder;
otherwise it is `ROOT/server-business/Online/StarterStory/Resources`.

`prize-targets` adds a source-only TaskNext/Rand declaration bridge for the two
source-proven accept-action/finish-reward columns. It retains every lexical prize
reference, duplicate declaration/target candidate, raw target/weight token, and
unsupported/missing diagnostic. A linked target is not accepted or selected;
missing means absent only from this pinned main catalog. No random draw,
probability, branch reachability, execution or recursive task-chain claim exists.
The complete 25-row declaration inventory, including unreferenced rows, is in
`docs/source-task-prize-targets/`; this per-main query does not hide the distinction.

## Output and failure contract

Every query has `entity.namespace`, explicit `rawKeys`, `requestedView`,
`sourceData.available`, `sourceData.readerStatus`, `supportedReadOnlyViews`,
`unresolved`, `provenance`, and the detached `readerResult`.

`supportedReadOnlyViews` lists implemented interfaces, **not** proof that all their
data/semantics are supported for the entity. `sourceData.available=true` means
source evidence exists, not that a skill level is readable or a task plan is
supported; inspect the retained underlying status/diagnostics. A known entity can
have an unsupported requested view. Every result keeps:

```json
{"runtimeAcceptance":"not-evaluated-not-implied","grantsRuntimeAdmission":false,"gameplayExecuted":false}
```

Status values:

- `SourceDataAvailable`: source entity found; no readiness/admission implication.
- `NotFoundInPinnedScope`: key absent from that verified finite corpus; no claim
  about unimported/opaque source or actual inventory/world.
- `BundleUnavailable`: the selected optional/whole source bundle is absent.
- `ConfigurationIntegrityRejected`: partial bundle, corrupt pin, rejected source
  shape or dependency failure. Availability is **unknown (`null`)**, never a
  fabricated default. Original reason text and relevant artifact paths remain.
- `InvalidQuery`: malformed/noncanonical key, mismatched namespace or unsupported
  view. No fallback key/value.
- `ReaderUnavailable`: required tool, standalone build or .NET runtime missing.

Exit 0 includes typed not-found/unavailable source results; exit 2 means integrity,
invalid query or missing reader. CLI syntax errors use ordinary argparse usage.
Optional skill diagnostics are not read/imported in normal mode. Optional map and
material behavior is exactly the underlying reader's behavior; partial/tampered
present bundles never become an apparently successful fallback.

## Standalone Host adapter

Skill/map/material require Python only. Item/task/NPC query a separately built
friend executable referencing the **actual prebuilt Host**, not copied/redefined
reader source or a test fake. This project is not a Host `ProjectReference` and
does not build/start the Host:

```sh
dotnet build tools/source-configuration-query/HostReader.csproj -c Release \
  -p:HostAssembly=/absolute/repository/server-business/Online/bin/Release/net8.0/Jianxia2.BusinessHost.dll
```

The existing friend assembly name `Jianxia2.BusinessHost.Tests` is used in this
tool's isolated output directory. MSBuild copies required DLL dependencies and the
two original `SourceItems/Resources/source-item-capabilities.*` files from that
Host output. Task input files remain at the explicit resource root; do not fake
missing resources. The wrapper defaults to this project's Release/net8.0 build.
For a different build directory, put `--host-reader PATH` before the entity kind.
This option accepts a **trusted build of this adapter**, not arbitrary programs.

The inspected call graph is recorded in `entrypoint-audit.v1.json`. It excludes
Host startup, BusinessEntry/BusinessStore, services, evaluators, world preparation,
original GS/Lua, listeners, selector/RNG/casts and all gameplay mutations. Read-only
metadata compilation is not gameplay execution. Caller-owned offline files are
not a hostile concurrent filesystem sandbox.

## Verification and checkout bytes

```sh
python tools/source-configuration-query/test_query.py ROOT \
  --host-reader /absolute/path/Jianxia2.BusinessHost.Tests.dll \
  --task-resources /absolute/path/StarterStory/Resources
```

Tests compare wrapper payloads to existing readers and exercise unknown keys,
unsupported plans, missing optional diagnostics/layers, absent/partial/tampered
bundles, dangling roots/ancestors/supplement links, and reader byte pins. The separate Host checks compare actual immutable
reader objects and verify copied dependency/content parity. These are bounded
configuration checks, **not** full regression, rendering or gameplay tests.

The dispatcher pins the five existing Python reader/helper files in `PINS` before
importing them. NPC manifest/receipt hashes are fixed in `HostReader.cs`. These
seven paths must retain exact published bytes (`-text` in `.gitattributes`);
intentional reader updates require reviewed pin updates, never silent fallback.
Existing gzip/sidecar/source pins remain owned by their original readers. See
`verification.v1.json` for the exact tested scope and checkout requirements.

Whole Host bundle absence is reported only after metadata probes establish an
actually missing path below an ordinary, non-reparse directory ancestor. Any
link/reparse ancestor on the missing-path branch is conservatively rejected, even
a valid directory link. Existing requested entries still reach the original
authenticated loaders; this probe does not reject them solely for being aliases.
Dangling links, file ancestors, partial bundles, and other I/O failures are
integrity rejections, never optional absence. Existing loaders remain unchanged. The focused regression
uses temporary symlink fixtures only; it does not change permissions. See
`host-absence-regression.v1.json` for final-build cases and ordinary-output parity.

## Additional source-only scalar and usable views

`task --view scalar-prizes` projects the original complete `Tables["prize"]`
through `GsTaskScalarPrizeSourceIndex`, never `EffectiveTables`. It authenticates
both handler and already pinned `globalfunctions.lua` bytes. The 95 declarations
retain 94 literals and one unevaluated level expression; 1,401 lexical references
are not branch reachability or award receipts. Activity is explicitly
`NoActiveGrantCall`, Score keeps two ordered conditional calls, and YinQuan keeps
the original `YinJuan` helper selector. No experience, currency, balance, current
level, grant, completion or transaction is evaluated. See
`docs/source-task-scalar-prizes/`.

`item --view usable-initial-writes` uses the exact native-declaration owner for
477 `usable.txt` genre1 rows; the three genre2 declarations remain separately
matched/excluded, never passed into the genre1 projection. Parsed and exactly
representable stored-key lists, canonical candidates and original row order stay
separate. `projectionAvailable` and `cohortStatus` distinguish an in-domain
projection from known excluded/out-of-domain source evidence and scoped absence.
Thus `SourceDataAvailable` can retain an excluded source declaration without
claiming its initial-write projection is available. No query tuple is narrowed.
Columns 16/17/18/28 retain native arithmetic, offsets and bit widths, not gameplay
units or the 58 effect symbols' admission. Skipped conditional stores are not
zero writes; later final state and native selection stay unknown. The five
existing consumable selections/profiles remain unchanged. See
`docs/item-configuration/native-usable-initial-write/`.

## Genre2 script initial-write evidence, not script execution

`item --view genre2-script-initial-writes` forwards the exact owner-backed
column-24 projections for 11,275 genre2 declarations (11,239 canonical and 36
native-only). Parsed-key and exactly representable stored-key candidates stay
separate; no query tuple is narrowed. Raw native declarations, explicit
outside-genre2 exclusions and canonical candidates are retained even when
`projectionAvailable` is false. Known out-of-domain evidence therefore remains
`SourceDataAvailable`, not an invented supported projection or scoped absence.

Authored script-field text, exact GB18030 bytes, 79-byte payload truncation,
terminators and native byte-fold/hash evidence remain unchanged from the producer.
Empty direct-zero stores and nonempty hash calls are distinct. Hash bits are not
signed script IDs, file-existence evidence or executable/registered Lua. The
three repeated-value counts are 353 each and distinct truncation/fold/hash
collision counts are zero **within this pinned genre2 corpus only**, never a
global uniqueness or winner claim. Later final state, script existence/execution
and native winner remain unknown; no existing gameplay rejection, consumable
profile or admission changes. See
`docs/item-configuration/native-genre2-script-initial-write/` and the focused
`genre2-script-check/` fixtures.

## Original progress declarations, not live progress

`task --view progress-declarations` reconstructs the existing immutable
`GsTaskProgressSourceIndex` from **original `catalog.Tables`** and the authenticated
kill-definition catalog. It deliberately does not reuse `catalog.ProgressSources`,
which was constructed from EffectiveTables. Four original condition/action/reward
columns retain all lexical references, duplicates, syntax and source candidate
order. The full source cohort is 512 Trigger prizes, 470 Killer conditions and
800 kill definitions; 482 type0 Trigger rows have 464 unique and 18 two-candidate
links, while 30 nonnumeric type tokens remain unsupported. Full unreferenced
rows remain in the separate inventory artifact, not silently discarded.

A definition link is not a selected native definition, NPC/name/scene join,
registered trigger, kill receipt or current counter. Original create_trigger
requires task-temp/task-byte state and constructs a runtime ID; none is read or
calculated here. Original check_kill's constant return1 is not proof of kills or
completion. Runtime/transaction/current-progress flags are false. See
`docs/source-task-progress-declarations/`.
