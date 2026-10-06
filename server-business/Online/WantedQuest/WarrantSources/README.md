# Finite warrant source inputs

These eight raw inputs are pinned to GS commit
`5988037fa7f800370581c30c23d3b12a37655a9c`. `manifest.json` records Git blob
identity, SHA-256, original byte count, source URLs and exact emitted spans.
The item file is the already verified 186-byte GDP(2,0,338) row slice from
`settings/item/quest.txt:321`; its recorded Git blob identifies that slice,
not the whole quest table. It binds the warrant to `script/item/tongjiling.lua`.
No original GS binary, old Lua runtime or Include graph is executed.

`WantedWarrantSource.BuildBytes(root)` verifies all eight inputs through bounded
single-handle reads before emitting a module. It copies original line bytes,
including GBK text and CRLF, without decoding/re-encoding source spans. Table
cells use decimal byte escapes and preserve all 100 surnames, 100 firstnames
and 329 positions in physical row order. The local table backend and exact
KTabFile/getKillerName/getPosData helpers follow the verified lifecycle assembly.
No reward, officer, trigger, random-selection or world-spawn body is loaded.

The exact original OnUse, go_to_kill_pos and nothing bodies are unchanged.
The NEW integration has four explicitly bounded adaptations:

- Fixed entry aliases `WantedWarrantOnUse=OnUse` and
  `WantedWarrantNothing=nothing`; raw names and callback expressions are not
  general dispatcher entries
- The existing display-only integer-spelling insertion in TurnTime, after the
  original floor/mod arithmetic and before string concatenation
- A module-local Say wrapper, visible only to the item functions, which accepts
  original Say0 or exactly one/two dense string options. A private native helper
  rejects sparse arrays, extra/hash keys, metatables, non-string values, empty or
  oversized strings, and extra arguments including nil. The wrapper checks the
  exact pinned close string and source travel-expression grammar, then forwards
  unchanged title/option bytes through the existing scalar Say ABI. It never
  executes the option string; the authoritative service must parse and validate
  the frozen source triple before creating opaque client option identities
- The separate fixed `InvokeWarrantTravel(long player,int map,int x,int y)` ABI
  dispatches only go_to_kill_pos with three binary64 int32 base values. The source
  itself adds3 to both coordinates and calls NewWorld then SetFightState(1).
  Invalid worlds and out-of-int32 destination results remain host rejections;
  the bridge does not invent world admission or clamp arithmetic

Required host calls are exactly GetTask, GetTime, Say, Talk, NewWorld and
SetFightState. Reached numeric observations must be explicit binary64 values;
unknown task/VIP/time/world facts must throw. GetTime is observed twice on the
active menu path and task1300 is read even though its value is unused by the VIP
predicate. No item consumption, task write, money charge, party leave or
interaction cleanup is added. The source ignores ordinary NewWorld return
values: failure in this finite host must throw to prevent the Fight1 suffix.
Choice ownership, expiry checks, world admission and durable effects belong to
the service and are NEW policies, not additional source statements.

`wanted_lua_warrant_api_version()==1` is an independent feature-startup probe.
It allocates no VM and makes no callbacks; the existing death ABI 1 keeps its
meaning. Source errors, callback exceptions, memory/instruction budgets and
stack/context cleanup remain inside the existing protected bridge.
