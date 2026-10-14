# Finite GS occupancy mutation candidate

Source-backed Add `0x6cfab6` / Remove `0x6d048c`, raw modes **0, 1, 2** only. Independent module, no live-world hookup. It does not certify Ready, entry, exit, reconnect, command dispatch, a whole movement step, or gameplay restoration. Original GS was never executed/emulated. Validation is run by the implementation worker under an exclusive assigned SDK gate; fixtures/harness are authored independently by the tester. See the validation report for actual results.

## API and exact domain

Namespace `Jianxia2.Server.GS.MovementOccupancy`:

- `New_OwnedOccupancyState(ReadOnlySpan<byte?> observed1170, observed1370, observed1570, string provenance)` copies three exact 512-element planes. A null entry is unknown; zero is an explicit observed value. Nonblank provenance is mandatory but is caller-attested, not automatically verified.
- `CopyPlane(int sourceOffset)` returns a detached nullable-byte copy for `0x1170`, `0x1370`, or `0x1570`. Calls serialize against mutation on the same model.
- `Recovered_MovementOccupancy.AddAt6cfab6(state, x, y, mode, value)` and `RemoveAt6d048c(state, x, y, mode)` return status, nullable exact source return, nullable first unknown region-byte offset, and ordered logical read/write diagnostics.
- All signed-int coordinates/modes accepted. Test x<0, x>15, y<0, y>31 before mode/state. Invalid coordinates or modes outside0..3 return source0 without access. Valid mode3 returns NEW UnsupportedMode3, not source0. Missing state for modes0/1/2 is NEW UnsupportedMissingState, not native invalid-memory behavior.
- Valid mode0 targets1170; mode1 targets1370; mode2 first targets1170 then independently clipped3x3 at1570. Dynamic index is **16*y+x**, not static-grid **32*x+y**.
- Add's fifth argument is unused in the supported domain, including negative/extreme values. Counts saturate at255/0; duplicate operations are not made idempotent.

## Mutation ordering and unknown observations

Mode2 gates on center1170: Add255 / Remove0 returns0 without footprint reads. Otherwise mutate center, then visit (x,y+1), (x,y-1), (x,y), (x+1,y+1), (x+1,y-1), (x+1,y), (x-1,y+1), (x-1,y-1), (x-1,y). Independently skip clipped coordinates; independently skip saturated/empty footprint writes; successful completion returns1 even if footprints skipped. No neighbor spill, wrap, all-cells capacity test, rollback, or count repair.

The NEW host stops at the first unknown byte and returns Unsupported with `SourceReturn=null`. Earlier writes are retained and diagnostic reads include the unknown. This is a **partial projection**, not an original GS return and not an atomic failed transaction. Do not blindly retry after partial writes. Later footprint bytes are not demanded when the center gate terminates. Unknown irrelevant planes never block a source-supported access path.

Trace access records contain Kind(Read/Write), RegionByteOffset, Before, After; reads have Before=After, including null. It is a logical cell trace: repeated native reads of the same cell are folded. This is justified only by the NEW exclusive private ownership/lock that fixes values during each operation. No callbacks, shared external arrays, native pointers, live races, or atomic source-function guarantee are implied. Snapshotting several planes separately does not create a cross-plane transaction.

## Ownership and constructor provenance

Inspected actual integration modules `server/GS/RegionConstruction/Recovered_RegionConstruction.cs` and `server/GS/RegionGrid/Recovered_RegionGrid.cs`. Normal constructor6cdbfc explicitly clears1170/1370/1570 (each0x200) and1770 (0x800), recorded as ConstructorWrite evidence. Static170..96f is **not** constructor-cleared; static/trap indexes differ from the occupancy byte arrays. Constructor evidence supports zero only for a genuinely fresh constructed region, not an arbitrary online region or later snapshot.

RegionConstruction owns private region bytes and private write/evidence methods. This candidate deliberately has **no constructor factory, no RegionConstruction adapter, no static terrain copy, no movement-query replacement**. Its three explicitly supplied arrays define a separate isolated caller-owned model. It cannot be attached as a second zero-filled overlay to an existing live region. Future integration must put mutation and observations on the same actual owned region (and preserve evidence/producers), with independently known static barrier load; copying observations alone does not establish shared mutable ownership.

## Source pins

Read-only contract: `/tmp/jianxia-gs-occupancy-contract-20261014/OCCUPANCY_CONTRACT.md` and FUNCTION_EVIDENCE.json, plus raw function bytes and ASM. ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

- Add FDE `[6cfab6,6d048b)`,2517 bytes, raw SHA256 `89f69edf7978dddcf3d8c26459f0368dc84b0791b9e33957c82d66006985ea69`; ASM SHA256 `dbb3f56c4e331c8cee1e0bd3a24cdf94f3d7b97088baa7ccf553a140e50a39df`.
- Remove FDE `[6d048c,6d0e58)`,2508 bytes, raw SHA256 `dc005f327be096e2eb350d88e7f42c29c6d95a60de0b0638c1f03b906e0c663c`; ASM SHA256 `ab57daa041c8f57d93aaeaed4aa288ddbc139821f9a6a9fec377739e55ac492c`.
- Entry bounds: Add6cfad4..6cfaf1 / Remove6d04a6..6d04c3. Modes0/1 selected at6cfb1f/6cfb32 and6d04f1/6d0504, shared scalar tails6d0428..6d0488 and6d0df5..6d0e55.
- Mode2 center gates6cfb65..6cfb6a /6d0537..6d053c, center writes6cfbae /6d0580.
- Add footprint writes, in order:6cfc54,6cfcef,6cfd72,6cfe1f,6cfecc,6cff62,6d000f,6d00bc,6d0152. Remove:6d0626,6d06c1,6d0744,6d07f1,6d089e,6d0934,6d09e1,6d0a8e,6d0b24. Return1 at6d0154 /6d0b26.

The implementation worker rechecked both raw/ASM hashes against FUNCTION_EVIDENCE and reviewed supported-domain read/write instructions. Independent tester reports an extra mode3 Add store at6d0417 (`+1f7c=1`) beyond the contract's summary; mode3 remains excluded so no incomplete implementation is claimed.

## Unclosed caller boundaries

No kind mapping exists in this API. Raw leaf mode must come from source-backed caller inputs, never mobile TID11. In5ffd94 the observed resolved NPC root+15c selects type4=>mode2, otherwise mode0, and flag400 can suppress calls; those wrappers and identity proof are not implemented here. Source rereads flags/kind. Same-cell movement still removes then adds; this module does not combine them or fabricate rollback.

Creation4ca9f6 can choose mode0 for type4 depending on6d22aa vicinity and sets1354 accordingly, whereas movement chooses mode2. That unresolved lifecycle mismatch keeps **live type4 activation unsupported**. List membership, world activation, position normalization, cross-region behavior, action completion and trigger dispatch remain outside this module.
