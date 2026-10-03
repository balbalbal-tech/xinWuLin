# Player +0x350: versioned external string boundary

## Decision

The original native constructor remains unresolved. The finite next implementation option is an explicitly **NEW owned byte-string semantic state**, reviewed separately from native recovery. No C# adapter, Player readiness claim, or successful native-call substitute is delivered here.

The default-string language contract supports an empty value after normal completion. It does not recover the imported body, native allocation, representation, capacity, failure path or process-global effects. The existing +0x35c implementation cannot bypass this earlier source-order boundary.

## Exact original ELF evidence

Pinned SHA-256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

- `0x4d909d` loads Player `this`; `0x4d90a1` forms `this + 0x350`; `0x4d90a7` supplies it in RDI
- `0x4d90aa` calls PLT `0x44af68`, which jumps through GOT `0x1e8e658`
- This `R_X86_64_JUMP_SLOT` has addend 0, dynamic symbol index 27, `_ZNSsC1Ev`, GLOBAL/FUNC/DEFAULT, undefined section, value 0 and size 0
- `.gnu.version[27] = 2`; `.gnu.version_r` binds index 2 to `GLIBCXX_3.4`, provider name `libstdc++.so.6`
- The demangled type is `std::basic_string<char, std::char_traits<char>, std::allocator<char> >`; `C1` names the complete-object constructor variant
- Normal continuation is `0x4d90af`; the next child call is `0x4d90bc -> 0x4f2ce2`, with `this + 0x35c`

The caller fragment has no read of the string's previous value and no direct string-field write; it passes an address to the unresolved provider. It proves neither the callee's complete write footprint nor the source `sizeof`. In particular, the 12-byte distance from +0x350 to +0x35c is not an object-size proof. The exact field name is unknown.

`DT_NEEDED` lists, in order: libdl.so.2, libpthread.so.0, librt.so.1, libstdc++.so.6, libm.so.6, libgcc_s.so.1, libc.so.6, ld-linux-x86-64.so.2. The libstdc++ version-needs record contains `CXXABI_1.3` and `GLIBCXX_3.4`. There is no DT_RPATH or DT_RUNPATH. These are compatibility requirements, not a hash, filesystem path or proof of the actual runtime provider/resolution.

`.comment` contains GCC 4.4.7 Red Hat -23, GCC 4.4.7 Red Hat -16 and GCC 4.8.5 Red Hat -39 producer strings. Multiple object producers and one old symbol-version label cannot select an exact libstdc++ build. GNU documents cumulative symbol versions and continuing support for the old string ABI; using the currently installed system library would not recover the original provider. [GNU ABI policy](https://gcc.gnu.org/onlinedocs/libstdc++/manual/abi.html), [GNU dual ABI](https://gcc.gnu.org/onlinedocs/libstdc++/manual/using_dual_abi.html)

## COPY relocation and caller-side inline dependency

`_ZNSs4_Rep20_S_empty_rep_storageE@GLIBCXX_3.4` is a 32-byte dynamic OBJECT at `0x1f5af40`, in SHT_NOBITS `.bss`. It has both a COPY relocation at `0x1f5af40` and a GLOB_DAT relocation at GOT `0x1e8a078`. Its source bytes/runtime initialization therefore remain provider-dependent; a zero-filled local BSS view is not a proved post-loader value.

Two executable-section GOT references were found. The byte witnesses demonstrate:

- `0x1348cae` reads a stack-held data pointer, `0x1348cb3` loads the empty-storage identity, and `0x1348cba` subtracts 0x18 before comparison
- `0x134b756` reads another stack-held pointer; `0x134b75b` subtracts 0x18; `0x134b75f` compares against the same relocated identity
- The non-empty-storage path includes atomic DWORD decrement at representation +0x10 (`0x134b775`) and an external `_Rep::_M_destroy` call (`0x134b787 -> 0x44beb8`)

These are real original caller-side representation dependencies consistent with GNU's old copy-on-write string implementation. They are not the +0x350 constructor, a complete enclosing-function audit, or proof that a particular provider/configuration was used. No native layout is synthesized from them. The literal +0x350 scan is explicitly limited to `[0x4d0000, 0x4f4000)` and is not an exhaustive Player field-use analysis.

## Later operations remain separate

The same normal Player constructor later calls `0x4d9b7e -> 0x44b848`, `_ZNSsaSEPKc@GLIBCXX_3.4`, with RDI = Player+0x350 and RSI = `0x136351c`. Its first source byte is 0, proving an empty C-string argument. The assignment body, valid prior-string precondition, allocation/refcount/global effects and failure path remain external. It cannot be erased just because the default and later assignment have the same empty abstract value; intervening calls are also not assumed harmless.

Constructor unwind code includes `0x4da1d7 -> 0x44c1a8`, `_ZNSsD1Ev@GLIBCXX_3.4`, on +0x350. This is cleanup evidence, not a normal-path constructor call. This slice does not recover unwind-table routing or native destruction.

## Supplied-input scope

`input-inventory.json` records filename-only depth-one scans of inputs, analysis-inputs, inputs/gs-packages and analysis-downloads. It also records the complete central-directory metadata of four explicitly named supplied ZIP archives: 146331 + 48999 + 313 + 52 = 195695 entries. No libstdc++/libgcc filename or nested package/archive candidate was found. Matching .so names are client xlua files, whose payloads were not read. Central-directory-through-EOF hashes bind the metadata scan without opening member contents.

Database archives/directories, browser state, auth material and system-library paths were excluded. Absence applies only to the recorded scope; it does not cover renamed/opaque/encrypted data or unscanned locations.

## Language contract and NEW adapter proposal

GNU's historical API source states that default construction creates an empty string, and shows configuration-dependent shared-empty versus constructed-storage paths. This is published reference source, not recovered provider code. [GNU 4.8.1 basic_string.h, lines 434–442](https://gcc.gnu.org/onlinedocs/gcc-4.8.1/libstdc++/api/a01053_source.html)

WG21's public N1905 draft, §21.3.1, Table 40, specifies size 0, a non-null data pointer with limited permitted operations, and unspecified capacity after the default allocator constructor completes. It is a historical draft, not proof of the original compiler dialect or deployed implementation. Only the empty sequence is proposed for adaptation; no unconditional no-throw/no-allocation conclusion is drawn. [WG21 N1905, printed page 459 / PDF page 473](https://www.open-std.org/jtc1/sc22/wg21/docs/papers/2005/n1905.pdf)

For review, the smallest useful NEW design is:

1. A separately named `New_OwnedByteString` with an explicit `CreateEmptySemanticState` factory, private managed byte storage and logical byte length 0. A one-byte owned zero terminator is a NEW backing choice, not a native object image
2. Return detached raw-value and zero-terminated snapshots; byte semantics impose no unproved text encoding or UTF-16 conversion. Native address, native capacity, allocator identity, COW/refcount and native object bytes have no fabricated values
3. Allocation failure propagates before an object is returned. Tests may exercise an explicit NEW allocation seam/failure case without claiming original allocator or exception equivalence; no catch-and-return-empty fallback
4. Tests check distinct ownership, exact zero-length value/terminator, snapshot mutation independence, index bounds and allocation failure. No unsupported operation returns apparent success
5. This semantic object is not installed in ActorPool/Player and cannot be a token satisfying native-construction or materialization checks. Later assignment and cleanup need their own explicit treatment. Nonempty mutation APIs should be scoped separately rather than added speculatively

To close native equivalence instead, obtain the authoritative original x86-64 provider file and provenance, statically inspect its symbol/version/COPY source and constructor paths, then audit allocator, global initialization and unwind dependencies. No library download/install or execution is proposed in this slice.

## Reproduce

Use Python 3 and GNU binutils already authorized for static analysis. Run from the delivered root; set GS_ELF to the pinned file. For staging, set READER to the target's tools/gs_network/verify_elf.py. After integration the reader defaults only in verify_elf.py; the tests and scan take it explicitly.

```sh
python -B tools/gs_player_string_boundary/verify_elf.py --elf "$GS_ELF" --reader "$READER"
python -B tools/gs_player_string_boundary/test_static_contract.py --elf "$GS_ELF" --reader "$READER"
python -B tools/gs_player_string_boundary/scan_caller_references.py --elf "$GS_ELF" --reader "$READER"
python -B tools/gs_player_string_boundary/inventory_inputs.py --input-root "$SUPPLIED_INPUT_ROOT"
python -B tools/gs_player_string_boundary/check_whitelist.py --published-root "$TARGET"
```

No .NET implementation/build is claimed. The public N1316 directory returned HTTP 401 during optional research; that URL was not retried or bypassed. The already accessible GNU source and N1905 support the bounded language comparison above.
