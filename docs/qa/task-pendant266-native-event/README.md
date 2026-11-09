# Native NPC event boundary, not global-task authorization

This source-only leaf follows e615fa45 (exact original shop scripts). No Store,
profile, task enablement, reward, Lua execution, listener, or native GS execution
is introduced. The original 266/267 route remains closed.

## Verified native evidence

The derived original GS ELF is SHA256
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
The complete FDE is `0xe09b42..0xe09bd3` (readelf FDE offset `0xbfd90`).
`event.asm` preserves its disassembly; neighboring-symbol names emitted by objdump
are not names of this stripped function.

- The function initializes a local DWORD to zero at `0xe09b59`.
- It requires two non-null object arguments and a nonzero result from helper
  `0x4b9eee` on the third argument before taking the dispatch branch. The precise
  object types, helper semantics and upstream contact authorization are not proved
  by this leaf.
- It obtains a value from helper `0x4b9edc`, invokes `0xd6d65a`, and passes the
  exact `event_npc_talk` literal at `0x15388c0` to dispatch `0xd6d774`.
- At `0xe09bc7`, immediately after dispatch, it loads its initialized local zero
  into EAX and returns. It does not propagate the dispatch result. This says
  nothing about Lua callbacks executed inside dispatch.

The spelling is **event_npc_talk**, not `global_task/npc_talk.lua`. This native
event cannot be substituted for the unproved global-task interceptor. Neither
this routine nor the previous shop-file audit proves how the latter script's
`1`/`nil` result is interpreted, whether ordinary shop fallback executes, or which
266/267 source instance is currently within an authenticated player's reach.

## Validation

The verifier checks the entire ELF identity, uniquely file-backed segment mapping,
complete function bytes, instruction/call target anchors, exact event literal and
five corrupted-window negatives. Original machine code is never loaded/executed.
Run with the existing 120s/1024MiB group/768MiB process guard:

    python3 tools/task_sources/review_pendant266_native_event.py --elf <pinned-derived-ELF>

This is Python/static validation only, not a C# build or gameplay test.

## Remaining authority boundaries

Existing StarterStory fixed-contact proof remains limited to 261–263. Its
OnlineState/StoredAdventurePlayer transaction domain (including long item IDs)
is separate from schema16's 64-hex equipment instances and reviewed Unity guides.
No completion bits, task3359 values, receipts or item identities may be copied
between those domains to manufacture authorization. A future fresh-only GS
profile requires explicit state ownership and a verified contact/dispatch policy;
this leaf does not create either.
