# Typed original drop INI data, without drop execution

`referencedContent.ReadDropTable(configuration, sourceRowId)` follows the existing exact column37 reference resolver and produces a typed view. It does not discover files, choose a same-name substitute, grant an item or change admission. Missing/absent references retain their original status and no invented table. The lexical `ReadReference` entry point preserves the supplied reference but does not certify caller-created provenance.

## Default/read branch recovered

Original revision and byte hashes are in `evidence.json`. `KIniFile`'s vtable at 0x1c265c0 has address point+0x10; slot+0x50 resolves to getter `[0xf57e12,0xf57e86)`. Constructor 0xf56c32 installs that vptr using the `_ZTV8KIniFile` GOT relocation at0x1e89738. The original drop loader invokes that slot with section/key, integer default and output address.

Getter calls `[0xf57c12,0xf57d6f)` with a 32-byte output buffer. A found key copies at most31 bytes plus NUL; getter applies imported atoi and returns1. A missing section/key writes the **caller default**, returns0. Drop-loader callsites ignore that return; they consume the written value. Thus empty present values produce0, which is different from missing fields whose default is nonzero.

The original loader's observed defaults are: Count0, RandRange0, MagicRate0, MoneyRate20, MoneyScale50, MinItemLevelScale20, MaxItemLevelScale10, MinItemLevel1, MaxItemLevel10. Numbered sections1..Count have Genre/Detail/Particular/RandRate defaults0. Only Count>0 is an observed loader admission check; no positivity or normalization constraint for RandRange/weights is fabricated.

## Preserve source and ambiguity

The view exposes the original reference/raw bytes, ASCII RawText, every key occurrence with line/section/key/raw value, nine typed Main scalars and numbered typed rows. Each scalar distinguishes NativeDefault, ParsedInteger, Ambiguous and Unsupported. Unknown extra entries stay in Entries/RawText; MagicRate, money and level fields are observed integers only, not recovered evaluators or formulas.

Native lookup hashes bracketed section names and keys with `[0xf5744e,0xf574d0)` and compares hashes. The same hash function is used here to detect distinct-name collisions. The original insertion routine has an existing-hash overwrite branch, but this view intentionally preserves all duplicate occurrences and blocks arithmetic on duplicates/collisions rather than hiding an earlier value. Duplicate section declarations also block arithmetic. That diagnostic restriction is NEW; it is not a claim that native GS rejects duplicates.

A supported key line starts with the exact native ASCII set (letters/digits/$/./_/-) and splits on its first '='. Native-ignored line starts remain in RawText. Section and malformed-key syntax outside the bounded supported subset blocks all typed projection, avoiding false attribution across an unknown section. Missing keys are defaulted only after this syntax gate.

## Explicit safety fences and arithmetic

NEW projection fences: pinned raw file <=128KiB; ASCII/no embedded NUL; bounded section/key syntax; <=16384 entries and <=4096 typed rows; copied numeric text must be empty or complete signed decimal fitting int32. Native accepts some atoi-prefix forms that this view deliberately marks Unsupported, not default0. The first31-byte native read truncation is preserved, and full raw value remains available. These restrictions do not claim general native INI grammar parity or emulate unsafe native allocations/overflow. Unsupported non-ASCII files retain raw bytes through the original reference object.

`CalculateSelection(suppliedState)` delegates to the recovered pure RNG/selector only when the entire bounded view is arithmetic-available. Signed RandRange preserves its uint32 bit pattern for unsigned native modulo; signed/zero weights remain unchanged, with no normalization. A selected tuple is neither an allocated item nor a death reward. RuntimeEnabled remains false regardless of arithmetic availability; eligibility, RNG ownership, transactions and money/magic evaluation stay explicitly unbound.

## Validation

Actual Host sources compiled against restored real dependency reference assemblies with zero warnings/errors and no stubs (`BuildProjectReferences=false`, not a fresh dependency/all-lane build). The check executable used that Host DLL and the real `SourceMonsterReferencedContent.Parse`, including original bundle/byte/Git-blob validation.

The pinned 无赖 drop027 reference produces12 rows, RandRange1000000, total weight625000 and an unchanged zero-weight seventh row. Checks cover native defaults, absent versus present values, duplicate keys/sections, signed values, 31-byte truncation, budget and unsupported syntax, missing references and blocked ambiguous preview. No native executable, Host entry point, actor, listener, gameplay or item issuance ran.

After Release Host build, reproduce from repository root:

`dotnet run --project tools/source-monster-drop-ini-check/SourceMonsterDropIni.Check.csproj -c Release -- config/source-monster-references/referenced-content.v1.json`
