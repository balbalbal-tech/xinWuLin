# Wanted GetItemCount / DelItem: finite original filtering and effects

## Integration result

The original calls are **not equivalent to counting every held matching instance and deleting the lowest cell**. Both exact registered APIs select location code **2** inside the current player's owned item list. The final literal **1** in `DelItem(2,0,338,1,1)` is an active comparison threshold for the **signed 16-bit field at item+0x74**. It is not an established boolean, status/binding flag, or ignored parameter.

There is an exact asymmetric native condition: DelItem's availability pass counts matching entries with raw74 **>=1**, but its consumption pass selects matching entries with raw74 **<=1**. `GetItemCount(2,0,338)` has no raw74 filter at all. Therefore a positive source count does not establish that DelItem will dispatch any removal, or that it will succeed. Preserve both inequalities as written; do not repair them to equality and call that recovered behavior.

The existing host policy is already explicitly NEW, so this evidence alone does not justify silently changing production behavior to an invented native mapping. It does identify concrete conditions needed for a native-shaped profile: separately proven location code, raw74, quantities, and list order. The current AddItem `RawStatus` must **not** be used as raw74. Existing finite AddItem evidence initializes descriptor+0x40 to zero; the only direct raw74 override requires that different field to be positive and is bypassed. The allocation-provided raw74 remains **Unknown**. The warrant row's source level column is 1, but the row-to-runtime-raw74 mapping is not proven here.

For an explicitly restricted host profile, known location2/raw74=1 makes these particular predicates agree; record that as a declared host/import capability with provenance, not an inferred original default. Otherwise preserve the new-policy label or stop native-parity admission for missing metadata. Do not guess field values, reinterpret AddItem argument5, or widen count to all held locations. No production changes were made.

## Exact authority and bounded ranges

Original ELF: 26,589,960 bytes, SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. It was read as data and never executed.

The `GameScriptFuns` registration table is VA `0x1e98900`, size `0x3e40`, with 16-byte pairs. Exact registrations:

- Index375, pair `0x1e9a070`: name `GetItemCount` at `0x154ce5b`, function `0xe3e554`
- Index378, pair `0x1e9a0a0`: name `DelItem` at `0x154ce8a`, function `0xe3e96b`

These are distinct from the similarly named `BigGetItemCount` and `BigDelItem`. Their wrappers are not substituted for the source calls. Registration names/pairs were byte-verified directly. The ELF dynamic symbol gives the table address/size; .eh_frame verifies each complete selected function's exclusive end. Unrelated nearest-symbol labels printed by objdump are not semantic names for these functions.

The capture contains 10 complete functions and two prior AddItem excerpts, totaling 3,679 code bytes. All new writes are confined to this directory. Full SHA256 values, file offsets, binary extracts and disassemblies are in `evidence-manifest.json`. The exact ranges and hashes are listed at the end of this report.

Source authority is `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`:

- `script/中原二区/成都/npc/捕头.lua`, Git blob `4f2be387a03fe03dbb7bab26d90ea42de40ee4e0`, SHA256 `c19c9015f51efc8eba0e1a4c393a7d315a225d391c24de166bf8a28654e877b3`
- `settings/item/quest.txt`, Git blob `04ae9189bc726ac5a0d04ada3de9f90a7f1fa7db`, SHA256 `ac86bcdf2e2c5262da90306a66609b37b220cfab66901eaaf136e9c7fa8b78e5`
- Warrant row321, GDP(2,0,338), name 通缉令, weight1, maximum stack1; exact row SHA256 `c883c9d43cab06a1c75c35b7a784a62eb2c99a853f1c3e08a238421be3f33b98`

Original source calls remain `GetItemCount(2,0,338)` and `DelItem(2,0,338,1,1)`. Task_Finish lines195–216 first performs reward, quest resets, daily increment and point storage. It then calls count, calls delete only if count>0, and **ignores DelItem's return**. No warrant precondition is inserted before rewards, and no return0 rollback or reward retry is introduced. An actual error/termination still stops ordinary continuation at that point.

## Registered wrappers and owned scope

GetItemCount `0xe3e554–0xe3e6a7`:

1. Requires at least three arguments; retrieves the current player and converts supplied GDP through numeric getter `0xf8569a` and `cvttsd2si` to signed32 integers. This audit does not reopen the numeric getter or VM internals.
2. The fourth integer defaults to **0**, and is overwritten only when a fourth Lua argument is supplied. The actual three-argument source call keeps 0.
3. Checks current player index1..1799 and resolves its object with `0x4d4f3c`. For a valid object it calls `0x766042(player+0x3a8, 2, 2, 0, 338, 0)`.
4. Pushes the signed32 result as **one Lua numeric return value**. Invalid arity/index/null-player branches call the alternate output helper `0xf859b2`; they are outside the admitted valid-owner path, and are not replaced here with a fabricated numeric count0.

DelItem `0xe3e96b–0xe3eb23`:

1. Requires at least four arguments. Converts GDP and requested count with the same numeric getter/conversion. A negative requested count takes the alternate output path; the wanted literal count1 is accepted.
2. The fifth integer defaults to **0** and is overwritten by the supplied literal1. It is passed unchanged as the seventh native argument on the stack; argument1 of the native function is the owned list `this` pointer.
3. Calls `0x76a31e(player+0x3a8, 2, 2, 0, 338, 1, 1)` for a resolved player. The visible player-index conditional is not the usual correct range rejection: it reaches lookup for both branches covering all signed32 values. Do not claim that wrapper itself enforces1..1799. New-host ownership validation remains a separate admission requirement.
4. For normal dispatch return, pushes numeric **1** if native return is nonzero, otherwise numeric **0**, and returns **one Lua value**. Null player yields numeric0. The success constant at `0x1551048` was decoded and verified as binary64 1.0.

Both calls use entries at `I+0x2a0+20*k`, where `I=player+0x3a8`. Entry+0x08 holds item index; entry+0x0c holds the raw location code. The iterator operates on `I+0x4ce0`, starting with cursor0 and calling `0x4a2746`. The inspected iterator follows its cursor/index data; it does not numerically sort inventory cells. A source-level lowest-cell selection rule has no support here. Location2's user-facing name and its mapping to host containers remain unproven.

The item object resolver `0x4f3e80` performs an index bounds check then returns its pointer slot. The GDP accessors are simple unsigned byte/byte/word reads at item+0x62c/+0x62d/+0x62e. Owned-list state, global item pointer validity, insertion/deletion link maintenance, and durable ownership are not reconstructed.

## Exact count and deletion predicates

Let L be the entry's raw location code, H be signed16(item+0x74), Q be signed16(item+0x96), and T the threshold. For the wanted calls GDP is exactly (2,0,338), requested quantity is1, count T=0 and delete T=1.

`0x766042` walks the owned list, checks L==2, resolves the item and compares exact GDP. The optional H predicate is skipped when T=0; otherwise it skips H<T. For genre2 it adds Q to a signed32 accumulator, rather than adding one per instance. Genre0's distinct count-one branch is not the wanted branch. The source warrant row's maximum stack1 does not by itself prove every runtime item has Q=1 or that corrupt/negative quantities are repaired by this wrapper.

`0x76a31e` performs two walks:

- Availability: matching L2, positive item index, resolved matching GDP, then skip H<T when T is nonzero. At `0x76a46f`, `jl` is the skip branch. It adds Q. If the resulting total is below requested count, it returns0 before any quantity-removal call
- Consumption: repeats L/index/GDP tests, then skip H>T when T is nonzero. At `0x76a5e9`, **jg** is the skip branch. The direction differs from availability. With source T1 this admits H<=1

There is no comparison of H in the three-argument source count call. DelItem's general GDP -1 wildcard branches are unused by the exact source literals. Neither the count loop nor these delete predicates checks item+0x624 flags; assigning this fifth argument a flag meaning would discard the inspected comparisons.

Examples in `predicate-examples.json` are synthetic raw-state branch examples, not executed GS or proof those runtime states occur:

- One location2/Q1/H0 warrant: source count1; deletion availability0; return0 before removal
- One location2/Q1/H2 warrant: source count1; deletion availability1; consumption finds no candidate; return0
- One location2/Q1/H1 warrant: availability1 and eligible candidate; reaches quantity-removal dispatch
- H0 followed by H2, each location2/Q1: availability1 from H2 permits the consumption pass, whose first candidate is H0. This is why replacing both passes with H==1 is not faithful
- One location0/Q1/H1 warrant: source count0, so Task_Finish does not call DelItem

The first two cases establish why a positive count cannot be promoted to guaranteed deletion. They do not establish that ordinary source-created warrants have raw74 of0 or2.

## Normal returns, visible mutation prefix, and stop boundary

For wanted genre2, the consumption pass uses `0x769a8c(I, listEntryIndex, amount)`:

- If Q exceeds remaining demand, pass only remaining demand, then advance local progress to demand
- Otherwise, add Q to local progress **before** invoking the helper for Q, and reset the cursor afterward
- **The helper's return is ignored in both branches**. Once local progress reaches1, the outer routine returns1; a later special branch for detail11/15 is skipped for detail0
- Exhausting the list below demand returns0. The function has no rollback suffix. The precheck does not make the larger operation transactional

The 901-byte direct quantity helper is the last inspected mutation layer:

1. Rejects negative amount, nonpositive list index or unresolved item with return0
2. If current Q>amount, writes the reduced signed16 quantity directly at `0x769b8d`, **before** a conditional maintained-weight update through `0x76bfb2`, client notification through `0x64e132`, and optional runtime logging through `0xc8da2a`
3. If Q==amount, marks full removal. For L2/GDP(2,0,338), the special location1/detail11-or15 callback branch is bypassed. After optional logging, it calls owned-list removal `0x763654(I,index,0,0)`, then item cleanup `0x779e18(...,itemIndex,0)`, then returns1. Neither downstream return is checked here
4. If Q<amount, returns0. The outer routine nevertheless does not inspect that result. This is a visible control-flow limitation; no claim is made that a stable valid single-item state enters that mismatch

For a proven normal warrant Q1 and source amount1, the reached mutation branch is full removal, whose actual detach/weight/callback/cleanup internals remain opaque. A normal numeric1 means the wrapper's conditions/progress completed, **not** independently verified durable deletion. For larger Q, the direct quantity store is a proven earlier effect which precedes later opaque calls. If a later call errors or terminates, no visible rollback undoes that store in the inspected layer. Do not describe the whole Task_Finish suffix as atomic, or infer that a failed final call undoes its earlier reward/tasks/points.

The audit stops at `0x763654`, `0x779e18`, `0x76bfb2`, `0x64e132`, runtime logging/owner helpers and any deeper callbacks. It does not inspect those bodies, engine construction, item template loading, live location/field provenance, database persistence, recovery, or packets. Dynamic callback mutation, delivery, failure/exception policy and crash behavior remain unresolved.

## Raw74 is not AddItem argument5

Only existing finite AddItem evidence was reused:

- Registered AddItem `0x999a87–0x999b33` zeroes a0x44-byte descriptor and assigns the15 arguments only through offset0x38. Argument5 goes to descriptor+0x10. Descriptor+0x40 remains0
- Player wrapper `0x4eb68f–0x4eb6b1` tests descriptor+0x40>0 and only then overwrites item+0x74. That conditional is bypassed for this API path
- The prior report proves argument5's divide/mod100 and item+0x624 flag path. It does not prove raw74 or the raw list-entry location created by opaque placement

Thus neither source AddItem(2,0,338,1,1), the host's RawStatus1, nor quest.txt column25=1 proves H1. The new host can require an explicitly known/imported H1 profile, but must name that provenance separately. No deeper constructor/parser route was opened to fill the gap.

## Reproducibility and integration checks

Run `python capture_evidence.py`, then `python verify_evidence.py` from this directory or by absolute path. These only read the original executable/source bytes and write this audit directory. They use binutils disassembly, SHA256/Git-blob checks, FDE range checks and exact critical-instruction assertions. They never execute original GS/Lua. The verified source excerpt retains both exact call vectors and ignored delete return.

For any future native-shaped host change, check: L2 versus another location; independently supplied H0/H1/H2; preflight/consumption asymmetry; omitted count filter0 versus supplied delete filter1; quantities rather than instance count; observed indexed-iteration selection versus host lowest-cell policy; normal return0 continuing the source suffix; helper result not equated to transaction success; and a failure after the earliest actual mutation retaining the reached prefix. Unknown raw metadata must not be defaulted. No build or production verification is claimed by this static audit.

## Finite code-range hashes

All ends below are exclusive. SHA256 is over original raw bytes, not the disassembly text.

- `getitemcount-entry`: `0xe3e554–0xe3e6a7`, 339 bytes, `bee746778c5b56f73926009f05739e8fc0072de1b320e259362e872bd8ea34d6`

- `delitem-entry`: `0xe3e96b–0xe3eb23`, 440 bytes, `f2840fc666f4e5bb7a7e7a2373bd65f38b0d462e2be4486d5bf52624c92b03be`

- `owned-inventory-count`: `0x766042–0x76618f`, 333 bytes, `dfc500a43bff22cb5de3eca90a67d41cb554b7a03ae81dab7a275d344acf1c92`

- `owned-inventory-delete`: `0x76a31e–0x76a7e7`, 1225 bytes, `91e4e0d13c73994cce27ec138c747b60db4f100046234a3e416719aaf614befd`

- `owned-quantity-remove`: `0x769a8c–0x769e11`, 901 bytes, `cf44f92f20c9eb4a4da4fbdb44d8d0a8a110fe4d6af18e28a56d426d1fd0a1a0`

- `owned-list-next`: `0x4a2746–0x4a27ac`, 102 bytes, `057b9910e919305f3c5c4a1d09c8cb49dbcfa13edd58fd78c2af6f15a413ea67`

- `item-object-resolver`: `0x4f3e80–0x4f3ebd`, 61 bytes, `12926e35fced528c0574c33cc8b0effd90af68ad36b0db2a366bcf8fbd92c2a1`

- `item-genre-getter`: `0x74cf50–0x74cf68`, 24 bytes, `99068d2342757bd0d9886477a7702d5635d2be2e1224d1738708095cc32842af`

- `item-detail-getter`: `0x74cf86–0x74cf9e`, 24 bytes, `9d3443b5830dce55e3371c1b803db99fcf5a2d26f0c55eb3094fe6fce529fa96`

- `item-particular-getter`: `0x74cfbe–0x74cfd6`, 24 bytes, `2281dfbe5acbd5f94adb90661a514f46649c3a95e2e870693855d55e1b0c16af`

- `prior-additem-descriptor`: `0x999a87–0x999b33`, 172 bytes, `88adc4d37846f04d567283709b2ca5430ade9754d3a6798d53937b8b8728e432`

- `prior-additem-raw74-override`: `0x4eb68f–0x4eb6b1`, 34 bytes, `450de623387e6d26020d66b07abbbc59fbcefc9cb9021ee3a30df6cabbc706ae`
