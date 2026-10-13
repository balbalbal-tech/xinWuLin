# Independent scalar/pair oracle review

Reviewed 2026-10-13. This oracle was transcribed from the supplied original-GS disassembly and jump-table source bytes, without reading the candidate implementation. No SDK, original-GS execution, emulation, network, Host integration, or runtime patching was used. REPORT.md and CONTRACT.json were consulted as source summaries, then all 59 mappings and the relevant instruction witnesses were checked independently against asm and EVIDENCE.json source_hex. The TSV mapping and golden values were entered as explicit literal rows, not generated from implementation metadata.

## TSV interpretation

- Exactly 59 data rows plus one header: 7 / 8 / 8 / 9 / 18 / 9 for helpers 0x531ff6 / 0x532334 / 0x53284a / 0x5329b2 / 0x532b2e / 0x532e00. There are 47 scalar and 12 double-pair cases.
- `cache_offset` is the original checker offset. The proposed +0xa8..+0x14b window uses index offset-0xa8; the oracle itself does not assume that representation.
- `cache_kind`: u16 truncates raw32; u32 preserves raw32; s32to64 sign-extends the 32-bit input; split8 writes bits8..15 at offset and bits0..7 at offset+1.
- `cache_bytes` and `pair_bytes` are literal little-endian goldens for raw32=0x89abcdef, initially count=0. Pair bytes concatenate type16/value16 in transmission order. Non-written bytes and unused slots must remain unchanged.
- Every row has exact instruction addresses and text for its cache write and common-tail pair type write; double-pair rows also witness the high type, high value extraction, intermediate count write, and low16 mask.

## Independently checked

All six asm files have contiguous instruction bytes covering exactly their supplied extents; rebuilding their byte streams matches their source SHA256 values. Their file hashes match EVIDENCE.json. All six switch `source_hex` blobs hash correctly; signed little-endian relative targets were recomputed for all 277 entries. Every nondefault target has exactly one explicit TSV row, and every listed cache witness lies in that target block before the next case block. Every pair high-type immediate agrees with the handwritten ordered types; every tail loads the original DWORD selector and stores its low WORD. Literal golden strings were separately checked for little-endian field order. No table/selector gap remains within these six captured functions.

The relevant instruction chains give pending type at +0x1a8+4*n and value at +0x1aa+4*n. Count is a signed BYTE at +0x1bc. All six entry gates compare AL with 4 then use signed jle. Double branches compute 5-signext8(count), compare with 2, and reject on signed jle before writes. Normal scalar acceptance is count0..4; double acceptance is count0..2, not count3. The six selectors use 32-bit range subtraction/comparison, so high-word aliases must not be accepted.

Special mappings retained:
- 0x531ff6 selector0x0f: input32, movsxd at 0x5320e1, QWORD +0xa8 store at 0x5320e8, two types [0x0e,0x0f]. This is not the different 0x53326c helper.
- 0x531ff6 selector0x1b: sar eax,8 at 0x532276, BYTE stores +0xbc at 0x53227f and +0xbd at 0x53228e; one original-low16 pair.
- 0x532e00 selector0x1c: high pair type0x1d at 0x532e9b; shr16 at 0x532eb8; count at 0x532ee2; DWORD +0x134 at 0x532eef; low16 mask at 0x532ef5; original selector type0x1c at common tail0x53304f/0x533062. The order [0x1d,0x1c] is intentional.
- 0x532b2e selector0x47 and 0x532e00 selectors0x1c/0x60 are also double-pair cases with strict capacity.
- DWORD caches 0x531ff6/0x1a, 0x532334/0x18,0x19, 0x532b2e/0x44, and 0x532e00/0x70 emit only one pair.
- 0x532b2e selectors0x86,0x87,0x88,0x89,0x8a map to +0x12c,+0x12e,+0x130,+0x128,+0x12a respectively, not monotonically increasing cache offsets.
- Double success writes high pair, count+1, cache, low pair, count+1. Scalar success writes cache, pair, count+1. Final-state tests alone do not prove these intermediate write-order properties.

## Literal special goldens

All numbers/bytes below are hexadecimal unless explicitly a decimal count. Each successful example assumes enough capacity; unrelated bytes and unused slots are preserved.

1. Sign extension, helper0x531ff6 selector0x0f:
   - raw32=89abcdef: cache[+a8..+af] `ef cd ab 89 ff ff ff ff`; pairs `0e 00 ab 89 0f 00 ef cd`; count byte `02`.
   - raw32=80000000: cache `00 00 00 80 ff ff ff ff`; pairs `0e 00 00 80 0f 00 00 00`; count `02`.
   - raw32=7fffffff: cache `ff ff ff 7f 00 00 00 00`; pairs `0e 00 ff 7f 0f 00 ff ff`; count `02`.
2. SplitBYTE, helper0x531ff6 selector0x1b raw32=89abcdef: cache[+bc..+bd] `cd ef`; pending pair `1b 00 ef cd`; count `01`. This cache is not the little-endian u16 bytes `ef cd`.
3. Reverse pair order, helper0x532e00 selector0x1c raw32=89abcdef: cache[+134..+137] `ef cd ab 89`; pairs `1d 00 ab 89 1c 00 ef cd`; count `02`.
4. Strict capacity, same helper0x532e00/selector0x1c/raw32=89abcdef:
   - Initial cache window: every one of its 164 bytes is `a5`. Initial five physical slots: `10 00 01 00 11 00 02 00 12 00 03 00 13 00 04 00 14 00 05 00`.
   - Initial count `02`: returns1; +134 cache bytes `ef cd ab 89`; pending becomes `10 00 01 00 11 00 02 00 1d 00 ab 89 1c 00 ef cd 14 00 05 00`; count `04`; all other cache bytes remain `a5`.
   - Initial count `03`: returns0; +134 cache remains `a5 a5 a5 a5`; pending remains `10 00 01 00 11 00 02 00 12 00 03 00 13 00 04 00 14 00 05 00`; count stays `03`; every cache byte remains `a5`.
   - Initial count `04`: same complete preservation with count `04`. Initial count `05`: same complete preservation with count `05`.
   - Scalar comparison: helper0x531ff6/selector0x1a/raw32=89abcdef with initial count `04` succeeds; +b8 cache `ef cd ab 89`; pending `10 00 01 00 11 00 02 00 12 00 03 00 13 00 04 00 1a 00 ef cd`; count `05`. Starting at count `05` must preserve the entire initial state and return0.

## Bounds of this review

The original ELF SHA below is the identity pinned by supplied evidence; this reviewer checked the captured instruction/table byte streams, not a newly downloaded whole ELF. This is an independent source oracle, not an executable comparison with live GS. Business enum names/value domains, getters, lifecycle, network delivery, concurrency, unrelated helpers, and Host integration remain outside scope. Existing caller evidence does not show a direct selector0x0f call to helper0x531ff6 even though its branch is unambiguous.

Original BYTE counts0x80..0xff are signed-negative and can reach negative indexing. They are outside the memory-safe original normal domain. A public C# int-count API that rejects count<0 or count>5 is an explicit engineering guard, not a recovered rejection behavior; tests should label that difference. Short cache/pair spans are likewise a managed API boundary absent from original valid-pointer assumptions. All-32-bit input values are described bitwise; no deduplication or normalization is authorized by this oracle.

## Exact evidence SHA256

Evidence root: gs-attribute-helper-closure-20261013/overlay/docs/gs-network-attribute-helper-closure-20261013/helpers/

Pinned original ELF: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`

- REPORT.md: `e280b786514953cfac0806f362ab2487230e94516197dfae3a10179c47ed3222`
- CONTRACT.json: `c4dd32114deb7138c452b8ac9154b6bb28daa5d7a06151a958c491010ac530a5`
- EVIDENCE.json: `665492f21b78a2d3dea1f738c42f505b6c559a6594cff851d00a0f0f9a041306`
- asm/531ff6.asm: file `5d970f04006b31ee0a36b1d1fb9cb2a2948c62ecd0835e2726cb846365693762`; instruction bytes `8016b8ae3444b694c9526a2da9871be4dc0a1ed12845fbbbad7cbfec80600378` (830 bytes, 0x531ff6..0x532334 exclusive).
- asm/532334.asm: file `a59974c86bce0aee3927b9ec58ce20adaccf4a564fae66752af82b44ddf8b8aa`; instruction bytes `4a30ad83ddb51cac8175c80ad57b7485c669625b16e3f203aaf71f51b07f8bba` (1301 bytes, 0x532334..0x532849 exclusive).
- asm/53284a.asm: file `6cb330a789d364eb1f4c7dca1438488967b9d4f1044efc9710d750cce0c8200c`; instruction bytes `b0d60cd87627f799a3657364732dea4daa4922d43918de5865c2e2f1688bd0f2` (359 bytes, 0x53284a..0x5329b1 exclusive).
- asm/5329b2.asm: file `95b5910f3cad4ffbcdff76e51ba2e3b8be8ffacb0cb0b7801126acffcb105bbe`; instruction bytes `fe16faf0c3fbf46931c6de0e2c15cfbb87f069d9e816c8ff1bacd0bec94c9f32` (380 bytes, 0x5329b2..0x532b2e exclusive).
- asm/532b2e.asm: file `ee0aa8bbc7efc6eba2bc0f36a47bae839521eaf34db070aca4f4443452ec358e`; instruction bytes `27e0bc5f08521b97a0bcf542570719e7858fee0e9ad3755c7809b94bff4122a9` (722 bytes, 0x532b2e..0x532e00 exclusive).
- asm/532e00.asm: file `63a5e9d9c0d2455dae1c195505585974a7607c82d6285ec5194b308b9a11666d`; instruction bytes `2dacee6685439963d8281583924e0e1f3bce3c1de8681111bc72ed161700e4b3` (689 bytes, 0x532e00..0x5330b1 exclusive).
- 0x531ff6 table 0x136d8b8: `2b6f0cd75588c9c73dad54b3a104fab0def47ebe12f89f596458945b0f876c0f` (51 entries).
- 0x532334 table 0x136d984: `74854d2518ec65ed2efb62d773eef7fec7b7efac56d48d1af9a1c3ad7563c355` (27 entries).
- 0x53284a table 0x136d9f0: `247d8ba10f2dd657b315533fdfca4e0a7288f215c5ea86b97cb5e30d4aa83217` (13 entries).
- 0x5329b2 table 0x136da24: `ce6b3391c890ca185c6c505c2c1dbb1f6d880f11fac3f6c2d01fb5a308ff2a4b` (28 entries).
- 0x532b2e table 0x136da94: `bef8780906386ea58e01cfc3ef4f0f80526bddbd622831fe7a3d8f676bfd544a` (73 entries).
- 0x532e00 table 0x136dbb8: `921c00eaf8e17fc726290cd9f1ad7e843e67b946fb12635644b4cef57cca4ce5` (85 entries).

Oracle TSV SHA256: `13730d54a46e49d4c4fe36810c0f50b70fab5ea8f0dad61bb4e1543cf1e1f931`.

## Separate implementation and test source review

This section was added after the independent oracle above was frozen. Only now was the candidate C# implementation read. No SDK/build/test process was run by this reviewer. The source review does not independently certify the author's reported managed test totals.

### Result

No mismatch was found for the recovered normal domain: valid independent storage, full 32-bit selector/value, count0..5, serial invocation. All 59 switch entries were compared against the already-frozen TSV in a separate static check: original offsets, cache widths/kinds, and ordered types agree, with no extra switch cases.

- All six public methods switch on int selector without low-WORD truncation. The mapping default has Offset0, which cannot collide with any real cache offset. Mapping evaluation before the common native-like count gate is pure and has no object writes.
- After NEW storage validation, count5 and unrecognized selectors return0 without mutation. Two-pair branches reject when 5-count<=2, before writing either pair or cache. Scalars accept0..4 and doubles0..2.
- Word/Dword BinaryPrimitives writes are explicitly little-endian. The unchecked int conversion followed by implicit long widening passed to WriteInt64LittleEndian correctly sign-extends every raw32 pattern; logical-shift-and-byte-truncate in SplitByte reproduces the final low BYTE of native SAR for every raw32 input.
- Every mapped destination range lies within +0xa8..+0x14b. Since cache length is exactly0xa4, pending length is exactly5, and count is validated first, neither accepted path has a reachable bounds/overflow failure between the high pair and low pair on ordinary valid storage.
- Source order is high Pair assignment, count increment, cache write(s), low Pair assignment, count increment; scalars start at cache. SplitByte performs +0xbc then +0xbd in source. This proves logical managed operation order under the stated serial/nonaliased assumptions. It does not promise native individual WORD-store order within a managed Pair assignment, atomicity, exception-injection behavior, debugger-observable JIT machine-store order, or concurrent observability. The test suite checks final states, not instruction-level event traces.
- Recovered_RawAttributePair is the existing readonly record struct of two ushort values. Byte-level MemoryMarshal views for overlap detection are compatible with that reference-free value type. No native-layout mapping is implied by its reuse.

### NEW safety boundary review

New_ValidateStorage runs before every mutation, including default-selector and native count5 rejection. Its order is: reject count outside0..5; require exactly164 cache bytes; require exactly5 Pair slots; then reject all three byte-span intersections (cache/slots, cache/count, slots/count). Count's byte span covers its full managed int. Converting both slot/count spans to bytes avoids cross-element-size overlap mistakes. No copy or allocation obscures overlap detection. Read-only overlap validation itself has no object writes.

These guards intentionally define stronger managed API boundaries than the native valid-pointer assumptions. They may throw for invalid lengths/aliasing/count even when native normal-domain rejection would otherwise return0. In particular negative/native signed-BYTE counts are not claimed equivalent. Exact-length enforcement also deliberately rejects oversized spans; callers must pass the required slices.

### Test review and remaining blind spots

The suite uses the separately transcribed TSV and literal raw89abcdef byte columns, not implementation metadata. It checks all59 cases at each normal count, whole cache including guards, all five physical slots including inactive ones and surrounding slots, single-bit/complement/edge/random vectors, exhaustive each-half32 subdomains, all low-WORD selectors, and high-WORD aliases of valid selectors. The independent arithmetic expected-cache construction uses division/modulo and explicit sign-byte filling rather than implementation BinaryPrimitives operations. Explicit special byte goldens agree with the independent oracle.

Two test blind spots were reported, then corrected by the author and independently re-read in the final Program.cs snapshot:
1. RepeatedCalls now builds the expected cache and pending slots from the frozen literal goldens after every successful duplicate and checks complete cache/slots/count. It no longer relies only on return/count or preserving an unchecked successful state.
2. Aliasing now covers all six families with both a valid and default selector, count0 and count5, all three pairwise overlaps at start/shifted/near-end positions (216 rejecting invocations). Every rejection checks the entire shared backing buffer. Six exact-adjacency cases place cache[0,164), slots[164,184), count[184,188) in one array, then verify successful complete state and the untouched suffix against literal goldens. This correctly distinguishes byte-interval overlap from merely sharing an array.

These were test-strength improvements, not observed implementation defects. No source-level blocker remains. A minor reporting caveat was also shared: the `_calls` counter records normal-return helper invocations, but does not include intentionally throwing NEW-validation calls; run reports should retain that distinction when quoting the counter.

Other bounded coverage: final-state tests cannot independently observe intermediate write ordering; every raw32 value across all states is not exhaustively enumerated; high-WORD enumeration is exhaustive for valid low-WORD selectors, not for the complete 2^32 selector space. Static full-int switch review closes the relevant alias concern. The suite intentionally does not test original unsafe negative-index behavior, live GS, network delivery, or production/Host integration. The SAR instruction comment has been corrected to0x532276 in the reviewed implementation.

### Reviewed implementation/test snapshot hashes

- overlay/server/GS/ScalarPairAttributeHelpers/Recovered_ScalarPairAttributeHelpers.cs: `ce7c0340bd2ea66307c73fc12a5f2dce14f8843578eb1e33b82ada38b88e7574`
- overlay/tests/GsScalarPairAttributeHelpers/Program.cs: `a44cfb610a975ebaf400909659b3760d55bf65366d6501384d680f340d7b7dc7`
- overlay/server/GS/ScalarPairAttributeHelpers/GsFoundation.ScalarPairAttributeHelpers.csproj: `e9985638b02330b38c666137b4195997f158df1887b86b24688b895e0a29f1cf`
- overlay/tests/GsScalarPairAttributeHelpers/GsScalarPairAttributeHelpers.csproj: `e4b55dff77778fae14d781e0b73b741b0b5faa802844a53ad8d9708aac193cb8`
