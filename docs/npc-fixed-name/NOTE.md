# Fixed original NPC name storage

Static evidence: fixed GS ELF ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. CreateNpc registration at 1E9A450/1E9C840 names E3923A. E392B0 reads the second Lua argument. After the actual creation call, E39992 selects N+AC, E399AB calls strncpy with size32, and E399B7 forces N+CB to NUL. SetNpcName E68CB8 independently has the same32-byte copy and terminal-NUL effect. GetNpcName E3A70C reads actual NPC storage. Three complete FDEs/3042 instruction bytes are verified against ELF PT_LOAD by npc-fixed-name-study/extract_static.py.

Original autoexec blob26e3f989b54f5ad4ca2ca7d38303f9180d98a5a7 line423 passes name李丰收 as literal bytes C0 EE B7 E1 CA D5 to CreateNpc; line424 binds its returned index to the verified script. No UI-name transcoding is used.

The NEW bounded profile now applies that exact six-byte name to the same24860 actual projected ordinary root at the existing unpublished script admission. It preserves strncpy zero padding and terminal NUL over N+AC..CB. The original create/name stage precedes SetNpcScript; this finite binding does not claim the entire CreateNpc allocator/AI path is recovered. Other NPCs and arbitrary name setters remain outside this capability.

Runtime name reads validate actual live held authority, current UID/index, all32 name bytes and existing source-script identity, then return a copy of the six raw bytes. Existing SourceScript reads now also validate name binding. Duplicate/retired/wrong-root use is rejected. UI metadata is not treated as source memory.

Validated with the actual combined Host chain in driver2117: natural exit0, Debug0 warnings/errors, FINALPASS52. Both production inputs were byte-compared with the tested source tree. Actual typed target name reads consume the bound root during this test. This does not claim original command4 target selection or a completed menu.
