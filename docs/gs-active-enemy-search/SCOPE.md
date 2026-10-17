# Original GS active-enemy search: isolated pure module

## Delivered boundary

`server/GS/ActiveEnemySearch` is an independent .NET 8 library. No existing Host,
runtime project, map, NPC, launch option, protocol or saved state is changed.

The library represents table AI **5 → registry 3 → KActiveAttack2AI**, its seven
constructor member descriptors, the proactive enemy-search leaf, and the subsequent
acquisition-condition leaf. It consumes explicit known/unknown scalar and helper
observations. Unknown required data returns `Unsupported` at the corresponding
source call/read; rejected candidates short-circuit without reading irrelevant fields.

These observations are inputs to pure functions, **not owner capabilities**. The
caller has not thereby proved a current pool, region list, relationship, coordinates,
AI callback, epoch or root identity. The module does not read a live world, scan Host
players, invoke a delegate supplied as native AI, mutate a root or issue a command.
`EnterHeldEf8Callback()` and `ContinueCommand3()` explicitly return unsupported.

## Source chain and exact rules

- `5f6eec`: original `npcs` columns 23/24/25 load signed-short vision/AI/interval
  into template `+7a/+7c/+7e`. `5ad3f6` applies vision to NPC `+f10`, interval to
  `+f14`. The template jump table at `13876f0`, branch `5ade9e`, selects registry 3.
- `554718` factory calls `dfcec0`; this constructor installs `KActiveAttack2AI`
  vptr `1c25ad0`. `StrategyDescription.VtableVa` is the vtable symbol start,
  not the stored vptr/address point; the stored vptr is `VtableVa + 0x10`.
  Member `+50` is encoded token `79`, zero adjustor, resolving
  virtual `+78` to `e0a656`. The common loop invokes the member at `e09991`.
- `e0a656 → 641c32 → 641ab4 → 6422fe`: relation mask 8, excluded UID 0, filter
  mode 0; current region first, then eight neighbor slots in native order. Negative
  neighbor indices are skipped. Each region uses its original pool-list order.
- Candidate filters: nonnull pool result, UID nonzero, relation result `&8`, mode-0
  predicate `5d0b00`, action neither 5 nor 6, attribute `c2 & 1 == 0`. Predicate
  `5d0b00` rejects flags `1448 & 8`; if target AI exists its virtual `+20(0)` must
  return nonzero. Its semantics are not renamed “visible” or guessed from a mobile flag.
- Source kind 13 uses relation helper `4c8f0a`; other kinds use `4c8dc8`.
  The library requires the corresponding observed result and does not recreate the
  relation subsystem or substitute a guessed monster-versus-player relation.
- Distance is signed, wrapped int32 `abs(dx)+abs(dy)` from `5ffc8a` coordinates.
  It must be strictly below vision and the best distance, initially 65535 in each
  region. Equal distances retain the earliest list/region candidate. Overflow matches
  the original machine instructions; this is not a meter conversion or Euclidean scan.
- **After** nearest selection, `e0a656` rejects flags `1448 & 80000`. It does not
  try the next candidate. A returned index zero stays a no-enemy result.
- The separate `e099cf..e09a6b` leaf requires a successful selected-index pool
  relookup and the actual `4ca0a4` distance result strictly below vision. Then it
  accepts `flags138 & 200`, **or** signed source `d6 > target attr c0`, **or** signed
  source `d6 > signed target d6`. The helper result is required, not estimated.
  A true condition is only `EligibleForSourceWrites`; the following writes
  `f20=frame`, `efc=UID`, `f00=index`, `f24=0` are deliberately unimplemented.

`SOURCE_PINS.json` records original ELF/function byte hashes and branch addresses.
Disassemble the pinned ELF at each `entry..fde_end_exclusive` to reproduce the
evidence; its `.text` file offset is virtual address minus `400000`.
The original executable was only read, never run.

## Correction and human-template identity

Registry identifiers are not original table AI values. The verified mapping is
table `1→registry1`, `2→5`, `3→6`, `4→4`, `5→3`. An early research hypothesis
equating table 3 with ActiveAttack2 was corrected before implementation. Table 3
is GroupAttack; current 无赖 table 4 is PickCorpse and is not reclassified.

Original GS physical rows 47 地痞, 49 混混 and 107 恶霸 are human-named table-5
templates with their matching NpcResType names, HP 1000, vision 300, AI interval 9,
skill 701 level 2/chance 100, level 20 and boss 0. Their source rows are pinned.
Rows 1474 回风寨精英 and 1476 马厩守卫 are table-1 alternatives, outside this module.

No human template is spawned by this change. A trustworthy GS-template → mobile
prototype/model identity remains open: mobile text has duplicate 回风寨精英/马厩守卫
names with different prototypes/models; similarly named 恶霸/混混 entries do not
prove the GS row join. Name resemblance and existence of a model are insufficient.
The test-map requirement remains all humanoid; animal rows were read-only references.

## Integration work still required

The current held heartbeat already reaches the real `58b392` schedule and stops at
`58b41b` when a nonnull EF8 callback would be invoked. Current fresh roots retain
the constructor-produced null AI pointer. A live next step must establish owned
strategy construction/binding, real region/pool observations and relation/coordinate
helper producers before continuing the source virtual call. Full common-loop gates,
acquisition writes, existing-target handling, skill selection and command3 remain open.

Existing practice Chase starts from a NEW received-positive-hit capture and uses
NEW bounded approach/replan/expiry rules. It is not this proactive acquisition path.
The original native approach/command3 evidence does not turn that practice policy
into original AI. This library adds neither a Host scan nor an alternate gameplay path.

## Validation

2026-10-17: the first focused build exited naturally with 0 warnings / 0 errors;
the first fixture run exited naturally 0 with **70 checks passed**. No source or
fixture repair was needed. Commands, input hashes and log hashes accompany this
candidate's validation receipt. The fixture checks pure source predicates, order/ties,
wrap behavior, unknown-data stops, and explicit unsupported live boundaries. It does
not claim original-binary differential testing, Host/TCP gameplay, active monster
behavior, GUI or end-to-end AI recovery.
