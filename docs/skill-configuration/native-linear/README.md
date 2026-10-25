# Native LinearValue: finite numeric contract and existing learning levels

## Evidence chain (no original execution)

`receipt.json` pins original GS repository/commit/blob/SHA-256, the data-only unpacked ELF SHA-256, GameScriptFuns registration pair, exact FDE function boundaries and each code-range SHA-256. The local original and derived files were hash verified. No original ELF, GS, Lua function or gameplay entry point was executed. Disassembly names are analytical labels, not claims of exported helper symbols; misleading nearest-symbol labels were removed.

Registration index98 pairs the NUL-terminated string `LinearValue` at0x154be33 with0xe5657e, at VA0x1e98f20/file offset0x1898f20. FDE bounds are0xe5657e..0xe5699e. Exported `luaO_typenames` at0x1c1dc60 gives tags0..5 as userdata,nil,number,string,table,function. Stack helpers confirm tag1 is pushed for nil, tag2 for a double number; tag4 is required for tables.

## Exact traced native behavior

- Requires exactly four stack arguments. Wrong arity or non-table fourth argument pushes nil and returns one result (0xe56592..0xe565e2).
- Arguments are `(query, selectedColumn, pointCount, table)`. Query converts from the numeric helper's double to binary32. Column/count use x86 `cvttsd2si`, truncating representable finite doubles toward zero. This is not an argument-type validation gate.
- Allocates `pointCount * 8` bytes. For keys1..count, gets `table[i]`; a non-table row pushes nil and cleans up. Each row supplies X from column1 (literal1.0 at0x1551048) and Y from the selected column. Both convert to binary32 before storage. The table helper uses ordinary VM lookup, not a proven raw-table accessor; metamethod behavior is excluded from our pure subset.
- ToNumber's actual numeric-tag path loads the double directly. A missing value returns numeric0. Non-number values call a conversion helper and return0 on failed conversion; string-conversion details are not claimed by this subset. There is no per-cell number validation in LinearValue itself.
- Scans adjacent pairs in original order, `i < pointCount-1`. First tests left equality, then right equality via paired ordered `>=` comparisons. Exact endpoints return the stored binary32 Y widened to Lua double. Consequently zero/one-point inputs return nil even when query equals the single point. Duplicate/descending X values are not rejected or sorted; first matching pair/endpoint wins.
- Strict interior condition is `query > left.X && right.X > query`. Arithmetic order is binary32 `(right.Y-left.Y) / (right.X-left.X)`, then binary32 `(query-left.X) * slope`, then binary32 `+left.Y` (0xe568e6..0xe56940). No integer flooring, nearest-integer rounding, double interpolation or fused multiply-add is performed. Result widens to double.
- No qualifying pair pushes nil (0xe56973); there is **no clamping or extrapolation**. All successful/error-nil exits free the allocated array and return one stack result. Negative/huge counts, allocation failure, non-finite conversions and VM exceptions are not a safe recovery contract and are not emulated.

## Implemented bounded subset

`NativeLinearValue.Evaluate` accepts a finite double query, finite binary32 points, at most32 points, and returns nullable binary32 (`null` represents native nil). Query narrowing must remain finite. No sorting or monotonicity requirement is introduced in the primitive. Invalid finite-budget input raises a clearly NEW `InvalidDataException`; this is a safe parser boundary, not a claim that native throws that exception. Intermediate float overflow follows binary32 arithmetic; callers must constrain their domain. The existing pinned integer teacher curves are tiny and exact, with no such overflow.

The primitive deliberately does not emulate Lua coercion, sparse/non-table rows, arbitrary selected-column conversion, tag methods, allocation failures or non-finite queries. Runtime source parsing already supplies dense validated numeric tables. Original floating-environment changes are not claimed; scalar .NET float arithmetic is checked under the current IEEE round-to-nearest environment.

## Existing data consumers only

The already-pinned `SourceLearningExperienceParameters` reader now retains the first/second columns of the same parsed teacher keypoints. No second parser, raw teacher copy, deployment dependency or project-resource line is added. Existing helper SHA `e00f08664e7e00b68f30326e767edbf6db5038b469599fc05ca36317847db361` proves `canlearnskill` calls `LinearValue(currentLevel+1,2,levelless[1],SKILLS[id])` with no floor before comparing player level.

- Luohan35 teacher SHA `38a0a045df27eb274cf6e57a939667959aec76609efb0f99cbfe0cea857228d3`: `(1,12),(2,15),(7,30)` gives12,15,18,21,24,27,30 for next levels1..7.
- Existing1228 teacher SHA `dade0a4b34c7c095f5888fd2120bf0a4fb9add8a911ed1c5a8f6fe48fd3863e7`: `(1,40),(2,41),(3,43),(8,53)` gives40,41,43,45,47,49,51,53 for next levels1..8.

These15 outputs equal the former runtime array/switch. `RequiredPlayerLevel` refuses missing/fractional/out-of-domain results rather than inventing a floor/ceiling. Both consumers retain current maximum/argument guards; experience arithmetic, costs, admission/prerequisites, save/receipt identities and transactions are unchanged. Luohan level requirements remain lazy so unrelated casts do not eagerly read teachers. Maximum-level quote literals and all other unresolved rules are untouched.

## Verification

`tools/native-linear-integrity` links the actual primitive and teacher parser.56 pure checks cover15 learning-level equivalences,15 experience regressions, invalid level boundaries, exact/interior/outside endpoints, nil for0/1points, duplicates, descending pairs, negative numbers,1/3 binary32 bits, double-to-float input narrowing and bounded-input rejection. No native execution is used as an oracle. These are disassembly-derived scalar/fixture checks, not gameplay tests.

The prior learning-experience integrity project explicitly links the new primitive so its source-linked parser remains compilable. Parent coordinates cumulative integration/publication; local integration compilation uses an isolated previously built Host dependency tree without rebuilding dependencies.
