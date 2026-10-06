# Ordinary positive EXP and explicit level advancement

Status: finite static evidence, 2026-10-06. No original GS execution, runtime changes, build, or publication. All names below are analytical descriptions unless linked to a verified Lua registration or source spelling.

## Result that changes implementation planning

`ModifyExp` and `LevelUp` are separate registered APIs in this executable. On the ordinary mode-zero path, `ModifyExp` changes the actor EXP field and clamps it. It does **not** change the actor level field read by `GetLevel`, subtract the next-level threshold from that actor EXP field, or dispatch `OnLevelUp`.

The independent `LevelUp` API checks `EXP >= threshold(currentLevel + 1)`, advances **one** level, subtracts that threshold, grants the target row's potential points, then invokes the script dispatcher with `OnLevelUp(newLevel)`. There is no actual-level multi-level loop in this function. A separate player-side bookkeeping pair does have a multi-level arithmetic loop; it is not the actor state returned by `GetLevel`/`GetExp`.

Therefore adding an implicit level-up loop to wanted-killer `ModifyExp` would contradict this finite native path. The existing threshold-crossing guard was a conservative boundary of the earlier host implementation, not a requirement of native ModifyExp. Under the proven ordinary award prerequisites, that guard can be removed and actual EXP may reach or pass the next-level threshold while actual level stays unchanged. Manual LevelUp may remain explicitly unsupported until its separate refresh and callback requirements are implemented. These are supported implementation boundaries; this evidence package itself changes no runtime capability.

## Evidence identity

- Original static ELF: `inputs/original-gs-static-20261006/SO2GameSvrD.unpacked`, 26,589,960 bytes, SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`
- Configuration: [settings/uplevel.txt](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/uplevel.txt), Git blob `5bfe179827e1549ff43eb6aa71668dfb56fab64d`, 1,383 original GBK bytes, SHA256 `48253d936e687e54cc4c52d7e2f0ece05809a68f249178680cab5e43f8eb8511`
- The local `uplevel.txt` reproduces those original bytes. The connector returned base64 of transcoded UTF-8; decoding that text and encoding GBK reproduced the expected Git blob and SHA256 exactly
- `evidence-manifest.json` records every finite ELF range, original file offset, byte hash, registration pair, and constant used here. `fn-*.bin` are data only, not executable programs. The matching assembly files remove objdump's misleading nearest-exported-symbol annotations
- Function ranges end at the next `.eh_frame_hdr` function start and may include alignment padding. The protocol evidence is only the 20-byte call fragment, not its large dispatcher

## Verified call and storage map

| Proven API / analytical operation | Address or storage | Evidence |
|---|---|---|
| `ModifyExp` registration | Lua wrapper `0xe576ff` | Registration pair plus name bytes |
| ordinary award helper | `0x5c3346(actor, signedDelta, mode=0)` | Call `0xe579cf`; mode zero at `0xe579c5` |
| actor current EXP | signed 64-bit `actor+0x1800` | Award write `0x5c367c`; `GetExp` read `0xe589a3` |
| actor current level | signed 16-bit `actor+0xd6` | `GetLevel` read `0xe32dbf`; increment `0x5a94ff` |
| `GetLevel` registration | `0xe32c9e` | Registration pair |
| `GetExp` registration | `0xe58877` | Registration pair |
| `LevelUp` registration | wrapper `0xe570ff` -> helper `0x4e1040` | Call `0xe5715b` |
| `ForbitLevelUp` registration | wrapper `0xe7382f` | Exact source spelling preserved |
| forbid bit | `player+0x8721c`, mask `0x200` | Setter `0x4e48fc`, getter `0x4e4a02` |
| potential-point storage | 32-bit `player+0x87180` | Add `0x4e1212..0x4e1244`, target-row column4 |
| separate arithmetic bookkeeping | signed 32-bit `player+0x6874`, signed 64-bit `player+0x6878` | `0x4e6992` |
| table selector | byte `player+0x268`, here called `c` | Threshold callers, range `0..5` in `0xae32ce` |

The last two names are analytical descriptions, not recovered original C++ field names. This audit does not identify the business meaning of selector `c`; the supplied four-column catalog supports ordinary selector `c=0`.

## Table indexing and formula

Loader `0xefaa76` opens `\\settings\\uplevel.txt`. For zero-based `i=0..99`, it requests physical table row `i+2`. For selector `c`, it reads numeric columns `4*c+2`, `4*c+3`, `4*c+4`, each with default zero. It also requests optional string column `4*c+5`, default empty, length32.

Its in-memory values are:

- `T_c(i+1) = int64(column[4*c+2]) + 2,000,000,000 * int64(column[4*c+3])`
- `P_c(i+1) = int64(column[4*c+4])`
- `G_c(i+1) = optional string column[4*c+5]`

Evidence: loop/read setup `0xefab05..0xefabb3`, 2e9 multiplier and threshold write `0xefabb5..0xefabdb`, potential write `0xefabdf..0xefabf9`, optional gate-string write `0xefabfc..0xefac4a`. Accessors `0xefacd4`, `0xefad0e`, `0xefad4a` select index `level-1`, proving correspondence to the row bearing that level in this contiguous catalog. The loader does not use the displayed first-column label as a lookup key.

For `c=0`, all `ExpAdd0` cells are empty. With the loader's requested zero defaults, this gives the listed EXP column as `T_0`. Threshold access accepts levels1..100; potential and gate access accept1..99. The fifth column is absent in this four-column file. Successful normal table loading with those defaults is a prerequisite of the numeric vectors, not a reason to infer parsing behavior for other files.

## ModifyExp: ordinary positive state transition

Ordinary numeric domain: valid current player and actor, integer existing EXP in **0..2,000,000,000 inclusive**, finite positive Lua number, selector0, and successfully loaded table. The native signed64 actor addition occurs before the clamp, so a merely finite nonnegative EXP domain would be too broad. Within this normal domain and the wrapper's delta limit, the sum is at most4,000,000,000 and cannot overflow signed64. Out-of-domain states and overflow behavior are not established by these vectors. The side helpers complete normally and no concurrent/reentrant operation changes the actor. For an award to be applied, actor predicates5 and6 must both be false and the configured global award cap must be zero or above the current level; the separately identified early-return vectors intentionally exercise failure of those award gates.

1. The wrapper bounds the input number to ±2,000,000,000 and truncates toward zero to a signed 32-bit delta: `0xe577e4..0xe57857`; constants at `0x1551070/78`
2. It records the award log timestamp and calls `0x5c3346` with mode0. Mode0 skips the bonus/penalty block `0x5c340f..0x5c3660`
3. The award helper returns0 immediately when configured global cap `g_GlobalVariable+0x1309c0` is nonzero and actor level is at/above it, or predicate5/6 is true: `0x5c335b..0x5c33d4`. These exits precede both the bookkeeping call and the actor EXP write. The Lua wrapper still returns the actor's unchanged existing EXP; this is not a partial award followed by a clamp
4. With a related player, it calls the separate bookkeeping helper `0x4e6992` before touching actor EXP: `0x5c33d9..0x5c3400`
5. It stores `actorEXP += delta`: `0x5c3665..0x5c367c`
6. It calls clamp helper `0x5cf434`. With a related player, the positive cap is `abs(T_c(100))`: `0x5cf465..0x5cf4bd`. An over-cap value is replaced and the helper returns0 immediately. Otherwise a further hard numeric clamp at65,535,000,000,000 applies; it is unreachable for normal selector0 EXP bounded by2e9
7. The wrapper ignores the helper result and returns the actor EXP as one Lua numeric result: `0xe579d4..0xe579f0`

For the stated ordinary selector0 domain with passing award gates: `E_after = min(E_before + min(trunc(award), 2,000,000,000), 2,000,000,000)`, `L_after = L_before`. No threshold at `T(L+1)` is consumed or used to reject this call, including when the initial EXP is already at/above that threshold. The forbid bit does not appear in this ordinary award call path. A forbid may block the later `LevelUp` while EXP continues to accrue. If a cap/predicate award gate fails, there is no actor EXP write and `E_after = E_before`. If EXP is already2e9 and the award gate passes, the native add/write and clamp path is still reached even though the final EXP is again2e9.

The shadow/bookkeeping helper increments its own EXP field, then repeatedly subtracts `T(shadowLevel+1)` while affordable and shadowLevel≤98. It can reach99. A zero delta resets that pair from the current actor before recalculation. Its separate fields must not be mistaken for the actual actor; `GetLevel` reads neither of them. The audit does not establish every consumer or persistence policy for this bookkeeping pair.

## LevelUp: one independent advancement request

Helper `0x4e1040` has the following finite order:

1. Resolve the actor and require forbid bit0x200 clear (`0x4e1073..0x4e109d`)
2. Require actual level≤98 (`0x4e10a3..0x4e10b2`)
3. Fetch `T_c(L+1)` and require actor EXP≥it; equality succeeds (`0x4e10c9..0x4e1111`)
4. If `G_c(L+1)` exists, run the condition helpers; a false result exits before advancement (`0x4e1117..0x4e1199`). Empty/missing ordinary gate is a prerequisite here
5. Call `0x5a94c2`. It independently requires `L+1≤99`, writes the incremented actor level, then calls several native stat/state helpers, and returns1 (`0x5a94c2..0x5a95d6`)
6. Call `0x4f2662` with the new level; this small helper sets two ancillary fields to999,999,999 (`player+0x50ec/+0x50f0` after its receiver adjustment). Their business meaning remains unnamed
7. Subtract the previously fetched next-level threshold from actor EXP, preserving remainder (`0x4e11d8..0x4e11ee`), then invoke the clamp helper (`0x4e11fc`)
8. Add `P_c(newLevel)` into `player+0x87180` (`0x4e1212..0x4e1244`)
9. Call the script dispatcher with script `\\script\\global\\player_level_up.lua`, function `OnLevelUp`, format `d`, and **new actor level** (`0x4e124a..0x4e1293`)
10. Call subsequent native synchronization/ancillary helpers and return1. Failed prerequisites return0. The registered Lua `LevelUp` wrapper itself returns zero Lua values

There is no loop back inside this function. Native cap99 is proven here by two explicit comparisons; it is not inferred from the100-row table. Row100 supplies the EXP storage cap in the ordinary award path. The second OnLevelUp native call site (`0x4e12fa`) also increments one level but lacks the threshold comparison/subtraction. It is not a substitute for the normal `LevelUp` transition and its trigger is outside this audit.

## Source callback boundary

The already inspected source [player_level_up.lua](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/global/player_level_up.lua), blob `2af7147dd2bd61f193923cc1f525b8bb2e26f76f`, delegates to `levelTianMing()` in [playerloginin.lua](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/global/playerloginin.lua#L1656), blob `cc4214d6c746588652b578076abc72bde0f8215d`.

That callback requests `ForbitLevelUp(1)` when `GetLevel()==99`. It also manages trigger2024 and destiny/task state. The textual callback parameter name does not establish its incoming value; the native call site passes the already incremented level. The native actor and potential/EXP writes happen before the dispatcher call. This audit does not inspect dispatcher `0x4b223a`, so it does not separately prove script completion/error/rollback semantics or dispatch synchronicity. Successful callback delivery and its complete side effects remain required for runtime parity.

## Golden vectors and remaining implementation prerequisites

`golden-vectors.json` separates `ModifyExp` from explicit `LevelUp`. These are mathematically checked static expectations under its listed prerequisites; they are **not observations from executing GS**. In particular:

- L1/E9 + award1 -> immediate L1/E10; explicit LevelUp -> L2/E0 and +3 potential; callback dispatch argument2
- L1/E0 + award35 -> immediate L1/E35; first LevelUp -> L2/E25; second -> L3/E5; a third fails below threshold40
- L30/E32048 + award1 -> immediate L30/E32049; explicit LevelUp -> L31/E0, +6 potential
- L98/E1,950,000,000 -> explicit LevelUp -> L99/E0, +12 potential; another call cannot reach100 even if forbid remains clear
- With forbid1, positive ModifyExp still adds on the stated path, while LevelUp does nothing
- At L86, E477,675,627 + award88,752 -> E477,764,379 exactly; L86 is unchanged. An already-ready E477,764,379 +88,752 -> E477,853,131, still L86. Neither call dispatches OnLevelUp
- At L86, E1,999,950,000 +88,752 -> E2,000,000,000; an already capped E2,000,000,000 remains capped through the native add/clamp path
- A nonzero global cap at/below actual level, or either actor predicate5/6 true, returns the existing EXP without reaching the actor EXP write; a global cap above level permits the normal award

Precise remaining dependencies, without broadening the analysis:

1. Which host/client action should request explicit `LevelUp`. One direct caller is the registered Lua API; the other observed direct call is protocol fragment `0x664f53..0x664f67`. The enclosing large protocol dispatcher and its packet/command selection were not reconstructed
2. Exact native stat/state recomputation calls inside `0x5a94c2`: `0x60d976`, `0x5c3a7e`, `0x60731c`, `0x60dbae`, `0x7132d0`, plus attribute getter/setter calls. Their order is saved; their complete formulas and effects are not. Do not substitute demo level×30 or arbitrary HP/MP formulas
3. Complete original callback host dependencies and error semantics. A runtime that advances level/EXP/potential but omits the callback effects is partial
4. Selector0 and actual award predicate/global-cap state must be established for the actor being modeled. The identified cap/predicate failure paths have the narrow no-write outcome above; no broader conclusion is made for other selectors, other restricted states, negative awards, malformed data, or missing player/actor relationships
5. Persistence and transactions are the replacement host's architecture; these bytes prove local mutation order, not original durable commit semantics

No stopped parser, stopped VM branch, unrelated combat algorithm, or original GS execution was required.

## Current wanted actor: level86 readiness checklist

This checklist concerns the independent level86→87 upgrade feature, not ordinary EXP accumulation across its threshold. `T_0(87)=477,764,379`, `P_0(87)=11`. Starting at L86/E477,675,627, ModifyExp(88,752) leaves L86/E477,764,379; an independent LevelUp can reach L87/E0, add11 potential, and dispatch OnLevelUp(87), subject to the upgrade prerequisites above. The award-only operation neither needs nor invokes those LevelUp callback effects.

The verified original callback file is saved as `source-player_level_up.lua` (original GBK bytes, matching Git blob). It imports `\\script\\online_activites\\xinshouzhiyin\\head.lua` and calls `SendScript2VM("\\script\\global\\playerloginin.lua", "levelTianMing()")`. `source-playerloginin-excerpt.json` preserves connector text for source lines1527..1680 with its commit-pinned URL and full-file Git blob metadata; it is an excerpt, not reconstructed full original bytes.

Required source-visible operations for level87, in textual order:

1. Same authoritative `GetLevel` returns87. At99 the callback additionally calls `ForbitLevelUp(1)`
2. `CreateTrigger(1,2024,2024)` returns a real trigger handle and `ContinueTimer(handle)` resumes it. The trigger definition, timer state and eventual callback behavior must exist; a placeholder ID is insufficient
3. `GetTask(3510)` reads the same player's actual destiny task value. The source's contiguous LevelTianMingItem table has row86 fourth value71 and row87 fourth value74
4. `CastState("state_destiny_attack_point_add", task3510+74, -1, 1, 122745)` applies the real persistent state and its combat/stat effect
5. `CastState("state_ignore_poison_damage", 100, -1, 1, 222890)` applies the source-defined state and poison-damage behavior
6. `gf_SetTaskByte(1538,1,0)` performs the shared task-byte helper's actual mask/update behavior, preserving other parts of task1538
7. `GetPKEnmityState()` reads real player state. If positive, the source executes Talk, NewWorld(100,1414,2985), then SetFightState(0)

The whole original import/VM route must execute with supported `Include`, `SendScript2VM`, current-player context and failure behavior. This audit has not established whether SendScript2VM completes immediately or schedules later execution. Native writes precede the OnLevelUp dispatcher call; cross-VM completion is a separate prerequisite, not something the replacement should silently invent.

The future host needs durable same-authority level, 64-bit EXP, potential points, level-up forbid state, selected table class, relevant task words/bytes, PK/fight state, trigger/timer state, destiny and poison state, and real refresh results. Native `0x5a94c2` invokes refresh helpers and sets attribute slots2 from1 and15 from14 via its getters/setter before EXP subtraction; the names, full formulas and propagated effects of those slots are not proven in this audit. Do not relabel them as source-backed HP/MP behavior without the missing evidence. The separate native bookkeeping pair also cannot be presented as current actor level.

An intentionally limited implementation may explicitly reject unsupported selector classes or unknown state before committing an award. Known cap/predicate failures have the no-EXP-write behavior proved above. For the separate LevelUp operation, unsupported condition strings or the PK>0 relocation branch may be rejected before committing upgrade mutations. It cannot skip ordinary ≥70 destiny, poison, task-byte and trigger work and still claim level86→87 upgrade parity. Missing mandatory refresh/callback capabilities justify keeping **manual LevelUp unsupported**, while proven ordinary ModifyExp accumulation may independently be allowed to cross the next-level threshold. The previous crossing guard is an old feature boundary, not a native requirement. A standalone low-level arithmetic check is not a completed upgrade feature.
