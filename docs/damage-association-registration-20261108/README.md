# Reached association append and owner binding

This component executes only the established 94f49e–94f5b7 slice, after the original NPC creation, property updates and lifetime setup have already been reached. It does not create a native NPC or bypass the frozen registration entry.

It reads the new NPC index and identity, fills the native 84-byte entry fields (index, identity, ClassificationKey, skill WORD, level byte), preserves reached byte15, copies the complete 68-byte payload, appends a value copy, then reads the source index/identity and writes new NPC E8/EC in order. Explicit input snapshots are required; omitted fields are not manufactured as zero. Managed vector storage is NEW infrastructure, not an emulation of the original allocator.

The exact appended finite list implements the existing live held-entry reader. Tests feed an original GBK corpse-classification name/key through registration and the already-recovered held damage executor. The separate cleanup consumer's identity gate is deliberately not imported into damage selection.

End boundary is before 64a1ae, capacity debit at 68E0, 94fa1a and 4e03b2. BoundBefore94f5b7 means this narrow boundary only, not successful creation or full gameplay registration. Callback failure after append retains the appended entry and any owner write; it cannot replay or pretend to roll back. Live native pools, original full class loader, complete creation preconditions, transport and full HP behavior remain unresolved. No Host or frozen entry changes.

The 281 instruction bytes are freshly compared to the original derived ELF. Complete caller and vector helpers remain in evidence commit 2d30700ae38a5eafa88bc16379e9924328f7fc91. Test identities, prior bytes and HP writes are explicitly synthetic; the classification key is original-source derived.

Validation: 13 checks passed in 3.52 seconds under the unchanged 120s / 1024 MiB / 768 MiB guard, exit 0, no guard trigger.
