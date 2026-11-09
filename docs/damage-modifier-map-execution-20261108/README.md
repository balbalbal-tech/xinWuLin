# Recovered packed modifiers feeding receiver normalization

`DamageModifierMaps` owns three separate signed-key maps at the NPC-relative offsets 9C0, 9F0 and A20. It directly implements the existing raw-normalization source interface, so values produced by the recovered handlers are consumed in the original key/container sequence rather than copied into a second test snapshot.

729364/729448/729546 extract a logical high WORD key and unsigned low WORD increment. The first queries 5d7250 even for key zero; the other two accept key zero without querying. A negative query rejects both addition and removal. Mode zero adds with DWORD wrap and creates missing zero-valued entries, including a zero increment. Any nonzero mode first finds, skips absent keys, then subtracts with wrap without erasing or clamping. Find itself never inserts. 4f3770 does insert a missing zero entry and preserves existing values.

Tests cover all three producer gates, key 65535, nonzero negative modes, absent removal, zero creation/retention, negative results, wrap through repeated original producer calls, signed find keys, and producer-created maps flowing into normalization and split defense. Original source bytes for five functions are freshly checked against the fixed ELF; they are not executed.

This is NEW managed successful-allocation storage, not a native red-black-tree/allocator failure implementation. Attribute access, manager type lookup, reached packed arguments and raw308 remain explicit dependencies. In particular Lua Z is not asserted to equal the handler argument, nor raw308 to equal the final HP loss. Initial empty storage is a deliberately constructed finite owner, not evidence of a live NPC's initial state. No Host, original GS, frozen constructor, live NPC pool, full receiver or network entry is connected. Reset lifecycle and effect activation dispatch are not added by this component.

Validation: 48 checks passed in 3.27 seconds, original 120-second/1024-MiB-total/768-MiB-process guard, no guard trigger. Full Host/Client and online combat were not run.
