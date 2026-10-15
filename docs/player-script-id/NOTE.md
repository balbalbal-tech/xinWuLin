# Player Lua PlayerId production and lifetime

Static ELF ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf; never executed. Managed baseline fixed main2294823518e758e16b7f53077719f32a3e3ed919, official connector payloads retained. This report concerns only P+8, not current-script875A8 or menu execution.

## Actual producer

4b9eca is a plain DWORD getter at core-object+8. The Lua bridges zero-extend this uint before double conversion for PlayerId. Setter4d4878 writes its uint argument to +8.

Complete4cb2f2..4cb5e9: allocate actual Player through pool(global+12a9e0).4d52d2; zero allocation returns0. Call4dacd6 on that Player, write actual pool index using4dcf06, copy the caller's separate16-byte identity to P+188/+190. Then create paired NPC through4ca9f6. A nonnull NPC at4cb404 is read with4b9eca;4cb41b passes the result to4d4878 on the Player. Therefore Player+8 is explicitly copied from that specific paired NPC+8. Subsequent steps bind reciprocal actual indices/pointers; no persistent identifier conversion supplies PlayerId here.

Complete4ca9f6..4cb242: NPC allocation/setup calls5ae3ee, calls4cbb32→4b3b5e for a new identity, and stores it with4d4878 at4caac2. GlobalFunction startup4b0945 initializes global-variable+12ef0c to10000. Complete4b3b5e increments this32-bit counter; if `(counter+1)&0x7ff == 0`, increments once again; returns counter. Thus source runtime IDs skip values whose low11 bits are all1. This is a global runtime object generator shared with other objects; it is not a hash or conversion of saved character identity, and not actual pool index. Current managed SourceId allocation is explicitly NEW and need not be falsely described as this original generator.

## Constructor and reuse

Player ctor4d9010 invokes base4f3376. Inspected base constructs its map at+10 and installs vptr; it does not establish a known P+8 value. Do not mark fresh P+8 as zero merely from allocation. The successful paired-NPC producer above is the qualification for the live value.

Complete4db5de..4dbf5c contains4dbadd→setter4d4878(P,0). Actual removal4ca520..4ca7ee captures NPC index, calls4db5de at4ca7b0, returns Player membership through4d5136 at4ca7cb, then removes NPC via4ca324. Creation's NPC-allocation failure also calls4db5de at4cb5bd before returning pool membership. On subsequent successful allocation the new paired NPC receives a new runtime ID and is copied again. This evidence does not claim every possible login/save path was reconstructed.

## Current host mapping and minimal proposal

Official main PlayerBacking blob85abfdbe1a03999add2e6c2310d262f067327195: NewBindNpc stores onlyP+178/+180; P+8 stays unknown. Main registry allocates a NEW never-reused SourceId, writes it into the actual paired root with Recovered_StoreIdentityAt4d4878, checks exact shared AvatarNpcs membership, then calls NewBindNpc before publication. The root already exposes CurrentIdentityAt08 as a known-byte readback.

Therefore sufficient data exists for a narrow explicit admission mapping: copy **the validated paired root.CurrentIdentityAt08** into the same owned Player+8 before publishing, alongside exact NPC association; read via existing Player lease rather than deriving from wireGUID/persisted CharacterId/slot. Preserve source copy-before-reciprocal-association ordering within the admitted subset. Never accept an arbitrary public uint setter for this binding.

Existing retirement revokes wrapper/connection first and releases owned slot; all old lease reads must remain rejected. A new admission must overwrite P+8 from its new exact root. Source cleanup zero is evidence for old native cleanup, not permission to let retired managed leases read0. Targeted tests should cover two simultaneously distinct pairs, equality P+8 to each actual root, uint semantics, old lease rejection, same-slot reuse producing the new rootID, and no bleed to the other player. Any test asserting a numeric identity must not silently equate the NEW SourceId generator with original10000/skip policy.

The preceding source research itself used no production edits or SDK. The paired-root copy is now source-qualified; broader Lua runtime,875A8,KMis/date/menu prerequisites remain separate.

## Bounded admission implementation

Three production files add the qualified copy: the registry supplies its already validated paired root, the private Player partial reads root.CurrentIdentityAt08 and writes P+8, then the existing NPC association is stored. Cleanup writes0 at the proved scalar reset before revoking the wrapper. No public arbitrary-ID setter, new allocator or positive-Player Lua execution is added. P+8 remains unavailable before pairing.

BoundedTransfer retains the same root and actual PlayerData. CommitReplacement changes only the authorized wrapper lease, so its P+8 is preserved; the retired old wrapper's idempotent RetireCanonical early return cannot reset the new wrapper. Normal retirement still clears data and revokes all read capabilities. Existing NEW SourceId policy remains explicit.

Validation: driver19751 naturally exited0; Debug build0 warnings/errors;18 paired-ID, duplicate-binding rejection, retirement and same-slot reuse checks passed. This is an isolated core fixture, not TCP or positive-Player Lua validation. Candidate preimages: main845114c (Registry blob0b9842b9710741b310ff9499e754e8d36237596e, PlayerBacking blob85abfdbe1a03999add2e6c2310d262f067327195). Test dependency snapshot includes the published ca186235 LiFengShou/shared-pool capacities; no production files from that batch are duplicated here.
