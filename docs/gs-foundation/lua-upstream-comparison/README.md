# Official Lua 4.0-family source correspondence

This is a read-only comparison with the fixed GS ELF. The embedded version identifies itself as `Lua 4.0`; nineteen selected function definitions are identical between the official 4.0 and 4.0.1 releases and closely correspond to the audited GS functions below. This supports4.0-family ancestry. It does not identify an exact patch baseline, prove whole-program equivalence, or authorize substituting an upstream runtime.

The official source archives were downloaded as data, checked against the SHA256 and sizes published at [lua.org/ftp](https://www.lua.org/ftp/), and inspected without compiling, loading or executing Lua. The published HTML [4.0 source index](https://www.lua.org/source/4.0/) is labelled 4.0.1; the separate archives remove that ambiguity. GS remains authoritative for machine widths, branches, errors and changed fields.

## Official inputs

- [Lua 4.0 archive](https://www.lua.org/ftp/lua-4.0.tar.gz),157102 bytes, SHA256 `b476abc737bf82781cb215e59a259bf23adbdc82425907b51f37ba29c0e71337`
- [Lua 4.0.1 archive](https://www.lua.org/ftp/lua-4.0.1.tar.gz),158426 bytes, SHA256 `df746e149cf6939e90009d2e540eee918d585b4d1bc6d68b19316a050d484d2a`
- Original ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`
- Embedded version at`0x157fcf9`; original copyright/authors text at`0x157f080`, with an additional version literal at`0x15805a0`

The exact archive member/file/function hashes, extracted licensed definitions, original function bytes and semantic classification are in [upstream-comparison.json](evidence/upstream-comparison.json). Definitions are attributed to TeCGraf/PUC-Rio and their authors; the original archive [COPYRIGHT](evidence/UPSTREAM-COPYRIGHT.txt) is preserved unchanged. No existing API has been renamed. No source packages or runtime binaries are included in this submission.

## Function correspondence

Names below are verified **upstream names**, mapped by the finite call/data/control flow already audited in this ELF. None of these nineteen function names is an exact exported ELF symbol. Keep address-qualified names in code until an exact symbol or fuller provenance supports a rename; use these upstream names as documented semantic aliases.

| GS entry | Upstream name | Exact4.0 file:line | Correspondence / qualification |
|---|---|---|---|
| `0xf85b35` | `lua_pushcclosure` | `src/lapi.c:230` | wrapper correspondence |
| `0xf92498` | `luaV_Cclosure` | `src/lvm.c:100` | normal field order correspondence |
| `0xf923ae` | `luaV_closure` | `src/lvm.c:88` | normal stack and capture correspondence |
| `0xf89ce4` | `luaF_newclosure` | `src/lfunc.c:20` | normal allocation/root/mark/accounting correspondence; ELF widths authoritative |
| `0xf8f6e8` | `luaH_new` | `src/ltable.c:176` | normal header and node producer correspondence |
| `0xf8f587` | `setnodevector` | `src/ltable.c:161` | normal type-only initialization and last-free correspondence |
| `0xf8eacf` | `hash_s` | `src/lstring.c:47` | sequential byte cursor is upstream behavior |
| `0xf8e994` | `luaS_init` | `src/lstring.c:28` | two actual bucket allocations and assignment correspondence |
| `0xf8ed61` | `luaS_newlstr` | `src/lstring.c:91` | normal intern/object identity and ordering correspondence |
| `0xf8f065` | `luaS_new` | `src/lstring.c:145` | strlen then intern correspondence |
| `0xf9d5c4` | `luaX_init` | `src/llex.c:37` | eighteen keywords and marks correspondence |
| `0xf861af` | `lua_newtable` | `src/lapi.c:302` | actual new table then stack correspondence |
| `0xf86477` | `lua_ref` | `src/lapi.c:353` | normal record save/free-list/accounting correspondence |
| `0xf86763` | `lua_unref` | `src/lapi.c:431` | negative guard and free-list stores correspondence |
| `0xf86223` | `lua_setglobal` | `src/lapi.c:315` | capture top/intern/set/pop wrapper correspondence |
| `0xf8f2c6` | `luaH_getstr` | `src/ltable.c:96` | interned string identity lookup correspondence |
| `0xf8f9bc` | `luaH_set` | `src/ltable.c:240` | source algorithm correspondence; complete implementation not claimed |
| `0xf900d8` | `luaT_tag` | `src/ltm.c:119` | tag dispatch correspondence |
| `0xf92c3d` | `luaV_setglobal` | `src/lvm.c:197` | CUSTOMIZED: context-aware lookup and selected-context table, then analogous tag path |

## Established matches and corrections

The18 reserved words, their order and marked values3..20 match `luaX_init`, `token2string` and `RESERVEDMARK` in the official sources. `true`, `false` and `in` are absent from that reserved-word prefix. The published type values nil1/table4/function5 and `_ERRORMESSAGE` also match the official header. These are supporting evidence, not the sole version test.

A useful correction: `hash_s` already uses `step=(length>>5)|1`, subtracts that step from the remaining length, but advances the character pointer by **one** on each iteration. It casts each byte unsigned. This is present verbatim in both official releases; it is not a Kingsoft modification. A later Lua stride algorithm would be the wrong implementation. The GS64-bit arithmetic remains governed by its own instructions.

The official object declarations explain the observed LP64 layouts: `TObject`16 bytes; `Node`40 bytes with key/value/next at0/16/32; `Hash`40 bytes with node/htag/size/firstfree/next/mark at0/8/12/16/24/32. `Closure` has function/next/mark at0/8/16, short isC/nupvalues at24/26, and upvalues starting at32. Its declaration includes one placeholder TValue, so LP64 `sizeof(Closure)` is48, while the zero-upvalue allocation formula yields32. Calling that formula a32-byte whole C struct would be inaccurate. These sizes are arithmetic comparisons to observed ELF widths, not a compiled ABI experiment.

Normal `luaF_newclosure` and `luaH_new` source ordering matches the recovered root publication, self-mark and accounting. Node initialization writes only the two type tags and next-null; the payload/padding bytes remain unwritten. Closure function/isC writes occur only after the stack helper returns normally. This reinforces the existing unknownness/error-prefix treatment.

## Concrete fork differences and limits

1. Upstream `lua_State` has one `Hash *gt`; its startup `f_luaopen` allocates `luaH_new(L,10)`, giving16 nodes. GS has a5120-slot,24-byte context array with initial globals `FreshTable(16)`, giving32 nodes; count/current/capacity/array/auxiliary-context fields occur at+d4/+d8/+dc/+e0/+e8. Its `f929ba/f9287c` multi-context lookup has no corresponding function in the inspected vanilla implementation. This is a real structural/behavioral customization, not a pointer-width explanation.
2. Removing the vanilla single `gt` member shifts later fields: vanilla LP64 has gt+88,TMtable+90,nblocks+b8; GS has TMtable+88,nblocks+b0. Its exported `lua_settraphook` at`f8713e` is absent from every C/header file in both official archives. GS also initializes an additional hook field. Do not copy the vanilla full receiver structure into the implementation.
3. GS `f92c3d` resembles `luaV_setglobal` after lookup, but it checks which context supplied the value and inserts into the selected context. The upstream `L->gt` expression is insufficient here.
4. GS protected entry additionally saves/sets/restores the auxiliary context field+e8. Its unprotected error path has a previously audited diagnostic/return behavior; upstream error assumptions must not overwrite the actual instruction contract.
5. The selected nineteen function definitions are identical in4.0 and 4.0.1. Among inspected complete files the patch differs in version text, zero-size userdata handling and line-hook base offset. Those changed branches were not used here to classify this binary's patch ancestry. `Lua 4.0` text plus identical common functions cannot establish an unmodified4.0 build.

The actual ELF exports `luaO_nilobject`, `luaO_typenames`, `luaT_eventname`, `lua_setcallhook`, `lua_setlinehook` and `lua_settraphook`. Nearby disassembler labels such as `lua_dostring+offset` are not names for the internal entry at that offset. There is no full-source provenance or compiler-equivalence claim.

## Next implementation boundary

See [GLOBAL-PLAN.md](GLOBAL-PLAN.md). It records the actual protected-frame/callback order, source-produced tag-null requirement, real slot0 global identity, key interning, first-slot6 insertion and final captured-top pop. The first useful new executable component can manipulate actual held table nodes without pretending protected initialization has completed. The surrounding `_setjmp`/fixed-startup invocation and error-unwind policy remain separate explicit prerequisites.

## Reproduce the read-only check

Use the two pinned official archives as external source inputs and the already verified original ELF:

    python3 -B docs/gs-foundation/lua-upstream-comparison/tools/verify-comparison.py --elf <input>/SO2GameSvrD.decoder-verified.elf --upstream-dir <input>/official-lua --output <repo>/runtime/lua-upstream-comparison.json

The script reads tar members as bytes; it does not extract or invoke C/Lua code. It hashes the full inputs, re-derives the frozen exact source/ELF evidence, checks keywords and type/layout arithmetic, direct call targets, protected branch ordering and actual exported-name limits. It is a static witness verifier plus source correspondence review, not a formal proof that compiling the upstream code recreates this ELF. No .NET build is needed because this slice contains no production implementation. Official inputs are retained only in the worker's ignored runtime directory for parent acceptance.
