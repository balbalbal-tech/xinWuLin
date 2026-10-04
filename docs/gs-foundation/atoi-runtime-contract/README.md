# Original GS atoi / locale boundary

This is a read-only static contract, not a numeric conversion implementation. It leaves the published Tab getter, NPC first-field fragment, original data and overflow policy unchanged.

## What the supplied ELF proves

Input: `SO2GameSvrD.decoder-verified.elf`, SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`, ELF64 little-endian x86-64.

| Imported function | Dynamic symbol index | Version requirement | PLT | R_X86_64_JUMP_SLOT |
|---|---:|---|---:|---:|
| atoi | 82 | GLIBC_2.2.5 | 0x44b298 | 0x1e8e7f0 |
| setlocale | 215 | GLIBC_2.2.5 | 0x44ba98 | 0x1e8ebf0 |
| strtol | 249 | GLIBC_2.2.5 | 0x44bcb8 | 0x1e8ed00 |

All three symbols are **undefined imports**. Their version requirements name `libc.so.6`. The ELF also requests `/lib64/ld-linux-x86-64.so.2`, has no RPATH/RUNPATH, and has other libc symbol requirements including `GLIBC_2.7`. These are ABI/version requirements, not the content, build-id or precise release of the old deployed runtime. A version label does not pin a library implementation.

The actual Tab getter `0xf5afd8` calls the raw cell reader at `0xf5b01d`, with a 32-byte buffer. On raw-cell status 1, it calls `atoi` at `0xf5b032` and directly stores **EAX as four bytes** at `0xf5b03b`. It neither checks `errno` nor branches on an integer-range result. Its own return at `0xf5b048` is the saved raw-cell status. Empty/missing-cell paths assign the caller default. This proves the GS caller's receiving/storage width; it does not reveal the imported atoi body's overflow conversion or establish a 64-bit-to-32-bit wrap rule.

## Locale calls in the ELF

A full executable-section disassembly scan finds these three **direct references** to `setlocale@plt`. It is not a claim that indirect calls or external libraries cannot change locale.

1. **0x4b0030**, inside the global-initialization function bounded by `0x4affe1..0x4b0efb`, passes category **6** and an empty NUL string at `0x135d779`. The returned RAX is not checked and is overwritten at `0x4b0048`. The numeric category matches `all` in this ELF's explicit option mapping below. The complete global initialization and the actual environment/locale result remain unproved.
2. **0xf98c5c**, inside `0xf98bce..0xf98c7a`, has an exact registration pair at `0x1c1e110`: literal `setlocale` and function address `0xf98bce`. Its option-name table at `0x1c1e1e0` maps `all/collate/ctype/monetary/numeric/time` to the six DWORDs `6/3/0/4/1/2` at `0x1580bc0`. Category is selected through the VM-argument helpers; the locale pointer comes from `0xf9f9b6(VM argument, 1, null default)`. Those helpers and the complete registration/reachability chain are not recovered here. This is not a claim that an authenticated player can invoke it.
3. **0xfbb938**, in the function bounded by `0xfbb840..0xfbbafe` whose original name is not established, passes category **0** and an empty string at `0x180186f`. It checks RAX; the non-null path next calls `nl_langinfo(14)` at `0xfbb94b`. Do not assign it a guessed original class/method name.

An empty locale string asks the library to select a locale using the environment; it is not the literal `C`. Failure can leave the prior locale unchanged. The actual locale at NPC-table parsing is therefore unknown. These semantics are documented in the [GNU libc locale manual](https://sourceware.org/glibc/manual/latest/html_node/Setting-the-Locale.html); the ELF-specific argument and return observations above come from exact bytes, not from running that library.

## Bounded search for the original runtime

`check_known_inputs.py` queries metadata only in four explicit known input directories:

- `analysis-inputs`
- `inputs/gs-packages`
- `inputs/gs-authority-source-texts`
- `inputs/gs-script-registry-source`

It also checks only central-directory filename/size/CRC metadata of five already supplied archives: the two GS static-recovery ZIPs, `db.zip`, `jianxia2-1099760.zip`, and `xinWuLin-b6af484.zip`. It does not extract or parse their contents for this query. `evidence/known-input-query.json` records counts and deterministic metadata fingerprints rather than copying unrelated filenames or program data.

No filenames identifying `libc.so*`, `libc-*`, `ld-linux*`, `glibc*`, RPM or DEB packages were found in those nine scopes. **This is limited filename-pattern evidence.** It does not exclude renamed, embedded or nested libraries, identify the original deployment machine, or claim an exhaustive host-filesystem search. No credential/auth/browser-state directory or actual locale environment was read. The cloud machine's libc was not queried or executed as a substitute.

## Independent GNU reference and the precise gap

An official [GNU project source discussion from 2006](https://sourceware.org/legacy-ml/libc-hacker/2006-11/msg00001.html) shows the reference atoi shape `(int) strtol(..., 10)`. The [GNU libc integer-parsing manual](https://sourceware.org/glibc/manual/2.30/html_node/Parsing-of-Integers.html) documents initial numeric-prefix parsing, locale-related behavior, long-range overflow handling for strtol, and the lack of reliable overflow detection in atoi. These references are not a located copy of the original runtime. Neither supplies the missing old deployed library identity or its exact generated machine-code conversion path.

The prior template-field work exposed two different boundaries:

- Pack row 6, columns 3 and 4: bytes `34 3d 48 e1 61`. The current NEW conservative ASCII-only getter refuses the high-byte suffix, even though an ASCII `=` occurs after the initial digit. That rejection is our supported-domain boundary, not proof of original GS failure
- Loose row 4948, column 5: exact ASCII `50000000000`. It exceeds the current signed32 parser domain. The GS caller does not range-check atoi's result, but the imported body's result is still not established. This report assigns no HP value, clamp or wrap policy

A separately named NEW/reference-compatible domain may be considered for an already terminated ASCII numeric prefix. That is a future design decision and needs its own tests. It must preserve the old strict getter and distinguish compatibility adaptation from original-libc equivalence. Wider integers remain a separate unresolved conversion boundary.

## Reproduce without original execution

The only dependency is the published static ELF reader, exact hash in `evidence/dependency.json`, based on repository commit `b6a4c200d2c6393c7ba38bce0b3e579b9a4d93eb`.

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
export GS_DEPENDENCY_ROOT=/path/to/repository
python -B tools/gs_atoi_runtime_contract/verify_elf.py --scan-direct-calls
python -B tools/gs_atoi_runtime_contract/check_known_inputs.py --input-root "$GS_RECOVERY_INPUT_ROOT"
python -B tests/GsFoundation.AtoiRuntimeContract/test_static_contract.py
```

The verifier checks original ELF hash, symbol/section/version metadata, PLT relocation targets, exact small code/data spans, decoded caller arguments and result stores. Tests include deliberate width/call/relocation/category/registration mutations. `objdump` only decodes bytes. No original GS, native loader, allocator, Lua, new library download/install or conversion implementation is executed.
