# Conditional NPC selection to skill-manager lookup probe

This probe composes the existing production C# four-slot selection policy with
the recovered read-only manager metadata and mode-0 admission components. It
answers which initial source slots have explicit nonnegative EAX witnesses and
what the selected pair's separate conditional manager query would return.

It does not duplicate the selection implementation, modify runtime rules, create
an RNG or enable any AI. The production selector is loaded from an explicitly
chosen already-built Host assembly; this project never builds or starts Host.

## Valuable narrowing of the earlier 108 level discrepancies

All 4,952 source rows were processed. Their initial projection yields 1,826
nonpositive-total rows, which correctly make no random call. For positive totals,
the probe constructs and verifies 5,682 first-success witnesses and 1,469
all-failed/fallback witnesses using the actual selector. There are 5,682 distinct
source slots with a selected-output witness in this domain.

Of the earlier 108 above-manager-maximum pairs:

- **102 have initial weight zero** and have no selected-output witness in this
  nonnegative-EAX, unchanged-initial-assignment domain. Zero cannot beat a
  nonnegative remainder, and a positive total's fallback must have positive
  maximum weight. Their existence in the table is not a live skill failure.
- **Six have explicit selection witnesses**, followed by a rejection at the
  separate conditional mode-0 manager maximum gate:
  - Physical line 3098, 昆仑剑尊首座, slot 1: 2063 / level 7, witness `[0]`.
  - Line 3578, 绝世剑魔, slot 2: 1366 / level 12, witness `[100,0]`.
  - Line 4680, 玩家NPC1, slots 1/2: 70/73 at level 10, witnesses `[0]` / `[100,0]`.
  - Line 4681, 玩家NPC2, slots 2/3: 136/140 at level 17, witnesses `[100,0]` /
    `[100,100,0]`.
- All 19 missing-master references likewise have an explicit selected-output
  witness. The report lists their exact source rows and complete draw traces.

Repeated fallback witnesses can select the same slot, so the 30 failing witness
queries (8 maximum / 22 missing index) represent **25 distinct source slots**
(6 maximum / 19 missing). The other 7,121 witness queries reach only the cache
boundary. These are witness counts, not probabilities or observed game events.

The three signed -12 slots (lines 3942, 3943, 3950, slot 3) occur in initial
weights `[100,0,-12,0]`, total 88. Their first slot always wins for remainder
0..87 before slot 3 is visited. Merely treating raw chance 500 as a percentage
would miss both signed storage and ordered short-circuit behavior.

## Witness construction and its limits

Let the initial signed total be T > 0. For an explicitly supplied nonnegative
EAX, signed remainder is in 0..T-1. No distribution or real RNG state is assumed.

- A positive weight has success witness remainder 0, provided every previous
  slot can fail.
- Failure has witness remainder `max(weight,0)` precisely when weight < T.
- Weight >= T always succeeds in this domain, so later slots cannot be reached.
- When all four failure witnesses exist, the actual selector must return the
  earliest largest-weight fallback. Every attempted slot still consumes a draw,
  including zero and negative weights.

The chosen EAX values equal these bounded remainders. They are explicit inputs
to the existing pure API, **not claimed libc rand sequences, actual random
observations, original probabilities or guaranteed jointly reachable RNG states**.
The selector's default unavailable-state behavior is checked for every row;
evaluations require the explicit unchanged-initial-assignment assumption.

The subsequent lookup is deliberately a **separate conditional query** using
the selected pair and unchanged manager snapshot. The intervening caller's boss
override, current-skill setter, distance, range, flags and other gates are not
executed. In particular, this probe does not prove all selected pairs reach mode0
in live AI. Later array/manager changes and other selector variants remain out
of scope. Source line numbers do not certify imported-row ownership or spawn
eligibility; the probe uses the existing lexical entry point.

## Verification and reproduction

Release compilation: zero warnings/errors. **46,019 checks PASS**. Every witness
is submitted to `SourceMonsterSkillSelectionPolicy.Evaluate`; its selected slot,
signed ID/level, actual attempt count and failure/success or fallback trace are
checked. Every subsequent manager result retains `GrantsRuntimeAuthority=false`.
Pinned NPC and skill source SHA256 values are checked before processing.

The existing successful isolated Release Host/Shared build was reused. Its four
relevant selector/reference/behavior/configuration source files and coverage
bytes were compared to this checkout before the run. Selected assembly hashes
and final probe/component hashes are in `validation.json`. This is not a fresh
full Host rebuild or Host service execution.

```sh
dotnet build tools/npc-skill-selection-lookup/NpcSkillSelectionLookup.csproj \
  -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false \
  -p:HostAssemblyDirectory=/absolute/path/to/verified/host/Release/net8.0
dotnet tools/npc-skill-selection-lookup/bin/Release/net8.0/NpcSkillSelectionLookup.dll .
```

The explicit Host/Shared pair is mandatory; no silent fallback or automatic
large build is performed. No production behavior, source values, original
binary, live NPC, Lua, network, save, client or gameplay was modified or run.
