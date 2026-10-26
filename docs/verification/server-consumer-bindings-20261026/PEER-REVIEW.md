# Bounded source review: crafting, Root weapon and ordinary task Item consumers

Reviewed on 26 October 2026 against retained preimages and the exact output hashes
below. **No blocking issue was found in these six production files.** This is a
read-only source and evidence review, not an independent build, service execution
or gameplay test. Integrated Host/PDB and V17 results belong to their separate
parent evidence; they are not represented as reruns by this review.

## 1. Ordinary crafting: frozen V1 constants

Scope: `OrdinaryCraftingModels.cs`, `OrdinaryCraftingCatalog.cs` and
`OrdinaryCraftingService.cs`, under `server-business/Online/OrdinaryCrafting/`.

The complete differences are substitutions of the existing `const int` values
`InitialStamina = 100`, `Cost = 2` and `DurationMs = 3000`. Inverse substitutions
reproduce all three retained preimages byte-for-byte. Default owner stamina,
recipe/view display, affordability, reservation/debit, cancellation refund, clock
upper bounds/due time and historical stamina reconciliation retain the same
values, numeric types, arithmetic and evaluation order. Policy ID, source hash,
schema, receipt fields, ownership and transaction gates do not change.

Original recipe assertions `StaminaCost = 2` and `MakeTime = 54` remain literal
source checks; no meaning for the original 54 time units is invented. The existing
V1 refund is still the frozen cost 2. Receipts do not record a variable reservation
cost: this patch does **not** make changing these V1 constants safe for historical
or pending crafts. A future different policy requires versioned accounting.

Recorded component evidence covers a policy slice and the edited catalog, default
serialization and pure arithmetic boundaries, not an independently compiled full
service/model or Start/Tick/Cancel execution. This review did not rerun it.

## 2. Root weapon 116/722: static source loading

Scope: `RootWeaponSourceConfig.cs` and `RootWeaponCombatArithmetic.cs`, under
`server-business/Online/ActiveSkills/`, compared with recorded remote preimages
at `dfdb0d4dee35d60d2a753e176634d2b92dddec82`.

The original catalog → level → manifest → deployed identity → master path →
helper/script identity preparation is preserved byte-for-byte. The old `Read`
method is recovered exactly by reversing the extraction; its VM route remains
available. The arithmetic consumer differs by one call only, from `Read` to
`ReadOriginalLiteral`; all other ownership, finite-domain, cache, Resolve,
RNG/seed, snapshot and receipt code is unchanged.

The new configuration path reaches `SourceSkillLiteralReader.ReadLevel`, the pure
`OriginalManaBatch.ReadManaPointCost`, unchanged exact seven/four-record validation
and `SourceDamageLifeParameters.Parse`. Neither that path nor the cost parser's
static initialization constructs `OriginalManaBatch.Reader` or `LuaVm`. The
parameter owners remain the existing private L1 Lazies, reading the independent
original resource tree, not the NEW runtime cost-profile tree. Caller-supplied
records do not replace those caches.

The helper, both original scripts, master table and source manifest bytes/Git
blobs match the recorded authority. Master physical rows 110 and 684 match their
row hashes. Full L1 witnesses retain MP3, C55/E45/X80 for 116, X30 for 722 and PB20
with the original helper defaults; the commented F100 remains inactive/F0.
Existing production callers include `PlayerRootExtensionDefinitions.ValidateOriginalSources`
and `BusinessStore.MobileBladeRootCombat.cs:679–681`. This conclusion concerns
these two parameter loads, **not every other callee of the aggregate initializer**.

Operational errors intentionally change after the preserved identity boundary:
native-Lua availability/load/query failures disappear from this consumer; static
syntax/helper fences can instead reject unsupported inputs. All historical
failure behavior is therefore not claimed identical. The recorded 70-check thin
component used the old compiled pure validator and pure factor comparisons, not
legacy VM reads, Resolve, Cast/Tick, replay or RNG execution. It was not rerun here.

## 3. Ordinary task Item adapter: whole-phase capability rejection

Scope: `server-business/Online/StarterStory/StarterStoryService.cs` only. The four
added lines, including comments, are the sole difference from the retained
preimage. Removing that exact block reproduces the old file byte-for-byte.

The ordinary adapter owns only the exact source argument string
`0,0,10015,1,1,-1,-1,-1,-1,-1,-1` and `StarterStoryCatalog.RewardName`. The new
`starter_item_capability_unsupported` guard prevents a different source-admitted
Item from reaching the fixed original-weapon `GrantWeapon` consumer. It is an
adapter capability rejection, not a declaration that the alternative source item
is invalid.

Both `AcceptCode` and `FinishCode` check the **whole action phase** through
`OrdinarySourceGrantCapacityCode`. `Execute` invokes this preflight before setting
its execution guard, cloning or invoking `stage`: task-slot/bitmap updates,
preceding Experience/Cash actions, item mutations, revisions and commit therefore
cannot occur on the rejected path. `GrantWeapon` invokes the same check again
before item mutation. Earlier owner, revision, prerequisite, reserve and overflow
gates retain their priority; the new error is not globally highest-priority.

The exact original tuple/name matches the unchanged pinned descriptor (weapon
0/0/10015, weight 35). Recorded old/new capacity cases remain equal. Non-Item
actions and persistence schemas are unchanged. MobileV2 is selected before the
ordinary Accept/Finish route and uses its separate `StageTaskGrant` adapter, not
this guard; the recorded alternative 2/96/1 clothing-bag capability and binding
remain admitted there. No ordinary inventory/equipment capability is expanded.

Six output hashes/Git blobs and six unchanged callgraph pins were reconciled.
Recorded component evidence invokes the read-only gate on private constructor-free
fixtures and compiles/loads the alternative configuration; it does not execute
Execute, GrantWeapon, transactions or saves. This review independently inspected
the call order but did not rerun those checks. The subsequent, separate ordinary
predecessor-chain proposal is outside this review.

## Exact reviewed production outputs

| Repository path | SHA-256 |
|---|---|
| `server-business/Online/OrdinaryCrafting/OrdinaryCraftingModels.cs` | `4b9849bae7adfd27f947d97a8a3629254a174bcd81f24561a0468dd0962c2f89` |
| `server-business/Online/OrdinaryCrafting/OrdinaryCraftingCatalog.cs` | `7bf0828f7e4f6e68d0409249b5e2457b1c4bb76c0fc65efadad34d4e4e6df039` |
| `server-business/Online/OrdinaryCrafting/OrdinaryCraftingService.cs` | `9b393963428d0c7d5d9287b99173dcddc6ba4ca8fc6fc91c9489bc281bd2bbbd` |
| `server-business/Online/ActiveSkills/RootWeaponSourceConfig.cs` | `180970338f623f30fbc0e6c3445d8eea4887b920087935272ae3fca98c955654` |
| `server-business/Online/ActiveSkills/RootWeaponCombatArithmetic.cs` | `fae0821b0b324dafffbc4b251c71e4aa058ffee52f6ffe12235dfdbaaca51d0a` |
| `server-business/Online/StarterStory/StarterStoryService.cs` | `eb447382e4027ff3ac365d9520c81b5ed9d754131f2af290a05e6557a98220ba` |

None of these six paths intersects V16's 84 reviewed source pins. The separate
V17 additions and final integrated Host are not certified by this source review.
No original Lua/GS execution, real user save, network/engine behavior, animation,
complete gameplay acceptance or broader source/admission completion is claimed.
