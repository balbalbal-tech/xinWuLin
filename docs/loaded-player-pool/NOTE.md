# Loaded Player pool lifecycle

Fixed GS ELF ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf, static only.

4b073c..49 passes1800/300 to4babb0 (165B). It sets slotCount/blockSize, signed quotient blockCount=6; allocates and zeroes pointer table (4bbe18), constructs all permutation blocks (4bbd36), then loads block0 (4bbbaa,396B). Every block reserves local0. Loading constructs299 Player objects of stride92e90 with4d9010, and writes only table[block*300+1..+299]. Other blocks load lazily on demand.

4d60ca (329B) scans blocks in order, skips count==blockSize-1, uses table[base+1] to distinguish loaded backing. In a loaded nonfull block it decrements empty-loaded-block count if count0, then f61386(consume1) advances membership before returning base+local. The lazy path is outside this component. 4d52d2 then returns the actual pointer. 4cb325/372/383 acquires, calls4dacd6 reset, then4dcf06 writes index; NPC allocation/binding follows later. AcquireAndReset preserves only this prefix with both callbacks mandatory and exceptions propagated without rollback.

4d5136 (233B) tests membership, removes with the existing permutation algorithm, increments empty-loaded count if now empty. It does not clear table entries or destroy Players. Normal removal caller4ca7b0 invokes4db5de before this tail at4ca7cb, followed by NPC removal4ca7df. The full cleanup body remains external.

Supported domain: all supplied blocks are already loaded, preconstructed identities unique/nonzero except each local0. Constructor rejects any missing block before operations. Geometry must be explicit and integral; tiny test geometry is NEW and does not replace observed1800/300. Backing must outlive this object. Owned managed arrays are serialized normal-domain state; no native allocation failure/concurrent write equivalence. Existing raw readonly provider remains available for exact fresh-read observation.

No Host hookup: current Registry Prepare creates a new PlayerBacking address per lifetime; Retire revokes it and clears the slot. Original backing persists after Release, including Find results. A future NEW Host lifetime mapping must say when original membership is represented and how stale addresses are fenced. RootSlot, Player index and network link are not equated. No WorldSet iteration, raw24, packet, or permission change.

Validation: one Debug build and11 small checks, including block-local0, cross-block allocation, release/reacquire same backing, actual reset callback order and throwing reset retaining membership, and unsupported unloaded-block rejection.
