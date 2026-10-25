# Lossless authoring-only literal syntax

This optional authoring mode preserves source-present decimal lexemes and literal table structure without enlarging the runtime reader's integer bound or inventing packed-scalar semantics. It adds no runtime registration, admission, target selection, effect execution, cost policy, or level projection. Existing computed-level files and unsupported counts remain unchanged.

## Reproduce

Build the existing `tools/skill-literal-levels/SkillLiteralLevels.csproj` (its default compile items include the new files), then run:

```sh
dotnet tools/skill-literal-levels/bin/Debug/net8.0/SkillLiteralLevels.dll --write-opaque-inventory . config/skill-configuration/literal-sources.inventory-10.v1.json 19145815bb0cc64870e50c8016619d9e359c52c46e1ccd7246fc47d2a704ae36 NEW-OUTPUT.json
```

The example uses inventory 10's exact source-bundle digest. For another inventory, supply its separately recorded SHA-256; mismatches reject. Both source inventory path and expected digest are explicit inputs, not discovered from the output. Use `--verify-opaque-inventory` with the same arguments and an existing output for byte-exact canonical regeneration verification.

## Independent provenance and immutable computation

The CLI invokes the unchanged generic compiler's original-index/master/helper/source validation gate. That call DOES perform the existing bounded level calculations; the new AST does not numerically evaluate its preserved tokens. The output embeds the computed-level output SHA-256 and its unchanged coverage, rather than relabeling unsupported levels as computed support. `opaqueTokenNumericEvaluationPerformed: false` refers specifically to the syntax-preservation layer.

The fixed GS commit is `5988037fa7f800370581c30c23d3b12a37655a9c`; the original index, master table, helper and each body retain the generic compiler's independent pins. Re-reading an inventory after validation requires the same bundle digest and matching per-body validated SHA/size. An invented body cannot gain admission by recomputing its own digest or Git blob.

## Exact syntax, not numeric equivalence

`SourceLiteralSyntax` uses a Latin1 one-byte view of the original bytes, never a UTF16 offset into decoded GB18030 text. Every span is a zero-based original byte offset and byte length. Every integer lexeme is compared to its exact original ASCII byte slice before export. GB18030 comments do not disturb offsets. Tokens preserve sign and leading zeros exactly, including `-0`; no `int`, `long`, `double`, `decimal` or BigInteger conversion is used. Table entries preserve original positional order and named keys. AST paths expose category, record position, factor and point position without assigning an execution meaning.

An absolute magnitude lexically outside 1000000 receives `source-present-numeric-opaque-outside-runtime-literal-bound`. This means the bytes and syntax are known, not that the field is decoded, safe to execute or a supported runtime value. Other integer tokens are likewise marked not evaluated. All unrecognized expressions, function calls, identifiers other than the exact `Line` marker, executable statements, trailing code, duplicate keys and unsupported escapes are rejected. Unsupported syntax produces no partial AST and retains a link to the original body in the source inventory.

Only the literal grammar is recognized: exact helper Include, SKILL assignment, tables, named identifier keys, ASCII strings, decimal integer lexemes and the inert Line symbol. This is not a Lua interpreter or a complete Lua parser. Numeric semantics, including semantic point/record shape, stay with the unchanged bounded level reader. A syntactically preserved malformed curve does not become a supported computed curve.

The pinned helper proves that Line returns y2 for equal endpoints and otherwise computes `(y2-y1)*(x-x1)/(x2-x1)+y1`; the later helper uses floor and string construction. This evidence does not establish the original GS build's Lua numeric representation or oversized-value formatting/rounding. Therefore this mode neither computes oversized interpolation nor claims Lua numeric parity, even for a constant. Large values such as 63242241 and 104857625 remain exact source lexemes, with no guessed bit-field decomposition.

Bounds remain strict: 256 KiB per script, depth 12, 8192 syntax nodes, 64 entries per table, 128 bytes per integer lexeme, 256 decoded ASCII bytes per string, a 12 MiB script-record output budget and 16 MiB final output limit. The unchanged generic input/level budgets also apply. Split an inventory if output is too large; do not weaken these limits.

## Integrity evidence

The actual production authoring project compiles with zero warnings/errors; its evaluated Compile list includes both new classes. The separate durable `tools/skill-literal-syntax-integrity/SkillLiteralSyntaxIntegrity.csproj` links the actual parser and checks 17 rejection cases, leading zeros, signs, extreme opaque lexemes and original byte offsets after a multibyte comment.

Original inventories 04, 09, 10 and 12 preserve 322 script ASTs and 12030 integer-token byte slices, including 171 opaque oversized tokens. All slices roundtrip their pinned original bodies. Repeated generation and strict verification match; altered outputs and forged body/bundle pins reject. All four existing computed-level output hashes and coverage counts remain unchanged. These are source/schema/integrity checks, not gameplay tests. No Lua or GS binary was executed; no listener or full Host/client build was run or claimed.
