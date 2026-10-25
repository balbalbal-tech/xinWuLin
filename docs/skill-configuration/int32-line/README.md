# Signed-Int32 Line inputs; historical million-v1 remains reproducible

## Actual source need

All2420 preserved scripts exactly cover the pinned source index. The syntax-preserving AST contains2418 valid scripts:68366 tokens within±1,000,000 and828 larger integer tokens across263scripts, all fitting signedInt32. There are zero beyond-Int32 tokens in this corpus. Two scripts have duplicate keys and remain unsupported; lexical counting including those two adds44 ordinary tokens (68410 within the old bound). No malformed integer lexemes were found; duplicate keys are not classified as valid numeric source.

This is a data-reader expansion, not permission to cast or learn any skill. Packed-looking values stay uninterpreted integers: no native bitfield/gameplay meanings are invented.

## Arithmetic and formatting proof

The helper remains pinned to SHA256 `1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818`. Its `Line` is `(y2-y1)*(x-x1)/(x2-x1)+y1`, except equal Y returns Y directly. GetSkillLevelData floors the result and Param2String concatenates it with the attribute name. This is Lua binary64 Line, NOT native binary32 LinearValue. Segment selection, default/explicit Line, extrapolation, floor and output integer/finite checks are unchanged. Conic remains unsupported.

The old C# `(double)(b.Y-a.Y)` could overflow *before* conversion if the input fence were simply raised. It is now `((double)b.Y-a.Y)` before multiplication/division/addition. X and requested levels retain1..1000, so X differences cannot overflow; Y inputs fitInt32, their differences fit exact binary64, and the largest pre-division product is below2^43. No algebraic simplification, ratio-first evaluation, decimal arithmetic, native float or FMA replaces the helper order. Old±1m differences are exactly representable both before/after this change. The existing result fence still rejects non-finite/outsideInt32 results; extrapolation does NOT clamp or wrap.

The hash-verified GS ELF number-to-string routine0xf92225..0xf92297 formats numeric tag2 doubles with `sprintf("%.16g", value)` at0xf92266, then writes a string tag3. The adjacent concatenation routine0xf93172..0xf933de invokes it on non-string operands. FDE/code/hash evidence is in `format-receipt.json` and the two disassemblies. SignedInt32 nonzero integral values require at most10decimal digits; %.16g uses fixed decimal without discarded digits for their exponents0..9. This supports invariant decimal output for the new source cohort. Existing zero/negative-zero handling is not broadened or reinterpreted. No original ELF/Lua was executed.

## Version boundary

`ReadLevel` now accepts signedInt32 integer tokens. Larger/unparseable tokens retain `integer_domain`; source byte/node/depth/table budgets, X range, helpers, syntax, shape and result gates are unchanged. The corpus has no beyondInt32 values, but explicit positive/negative overflow fixtures remain rejected.

`ReadLevelMillionV1` explicitly preserves the historical input fence. Existing canonical batch/inventory authoring paths call it, so v1 snapshots and their historical unsupported statuses are not silently rewritten. The opaque AST keeps its original million-fence labels as historical lexical classifications, not a current numeric capability verdict. The existing literal-configuration test now checks1000001 as supported and2147483648 as rejected.

`literal-levels.int32-pilot.v1.json` is a separate versioned data-only cohort for existing source IDs23 and2361 (10+1levels). It references the original inventory04 and master/helper/index pins, preserves source row identities, and marks its parser as signed-int32-v2. It does not overwrite v1 data or alter embedded coverage/playable registration. No raw sources or runtime resource dependencies are added. Other newly supported rows require separate explicitly selected shards; this pilot is not a global coverage claim.

## Bounded validation

- All2420 source bodies checked against original index Git blobs, SHA256 and indexed maximum levels.
-21776 previously accepted unique-script levels have identical category/index/value strings.
-2256 newly readable unique-script levels across261scripts; independent pinned-AST binary64 Line oracle matches all11473 new records (plus decimal %.16g comparison).
-178levels still unsupported: curve-point-count1, curve-point/function29, record-shape40, magic-shape68, duplicate-key40. These counts are unique-script/max-level checks, not master-row aliases.
-11 fixtures cover Int32 endpoints, opposite-extreme subtraction (midpoint floors to-1), large constant/extrapolation, input overflow, result overflow, unchanged X gate and Conic rejection.
- Historical inventory04 is reproduced byte-for-byte, SHA256 `8e1d196e42c23015256acc34498b0f07081d61cc5bb737ca6ca0fe1a0979a168`, including its old11 unsupported levels.

## Reproduction

Build `tools/skill-int32-integrity/SkillInt32Integrity.csproj`. `prepare_inputs.py <repo-root> <audit-input.json> <existing source bundle paths...>` verifies original index/source identities and prepares temporary data. Run the tool with `<helper.lua> <audit-input.json> <new-records-output.json> <source-script-index-v1.json> [<baseline-levels.json> <selected-cohort-output.json>]`. Optional cohort authoring selects only baseline rows rejected wholly by integer_domain and fully covered by new results. No original execution, Lua interpreter or gameplay is involved.
