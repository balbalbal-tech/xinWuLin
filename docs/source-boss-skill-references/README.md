# Boss INI primary skill declarations

`references.ReadBossSkills(configuration, sourceRowId)` resolves existing NPC column47 (BossAISetting) through the authenticated reference reader. `SourceBossSkillReferenceReader.ReadReference` also accepts a verified-content reference; this lexical entry point does not certify caller-created NPC ownership. Results retain the original reference, byte-reversible INI text, every parsed raw entry/duplicate, count field, ordered primary SkillId/SkillLevel declarations and separate declared/stored-ID master joins.

Scope is ONLY `[SpringN] SkillId` and `SkillLevel`, with `[Main] SpringTypeNum`. Other entries remain raw; no additional skill-like key is aliased to these fields. The module does not interpret triggers, probability, targeting, life thresholds, delays, scheduling, level support or AI/cast admission. RuntimeEnabled is always false.

## Original static chain

Fixed GS revision5988037fa7f800370581c30c23d3b12a37655a9c; exact derived ELF hash/ranges/string bytes are attached.

0. NPC table loader0x5f79bc–0x5f7a2d reads one-based column47 into a64-byte path buffer and calls0x934364 using the g_SuperBoss receiver. The call is gated by a template byte and nonempty path; the declaration query does not reproduce that eligibility gate.
1. Function0x934364 opens its argument through native INI open0xf56b28. Main/SpringTypeNum uses integer getter vslot+0x50 with default0 at0x9346de. It formats Spring%d for indices1..count. The signed loop has no iterations for nonpositive counts. Above96 it logs but does NOT clamp before continuing: this projection introduces an explicit96-entry safety fence, not an invented native rejection rule.
2. At0x9348ec SkillId and0x93495b SkillLevel use the same getter, each default0. Each result is narrowed to WORD. Relative to the zeroed payload, ID is +0x10e+0x92*N, level+0x110+0x92*N (N zero-based). Zero-level diagnostic logging is not turned into admission policy.
3. Pair helpers0x93b9fe/0x93ba3c copy the complete0x3798-byte payload to pair+8. Thus consumer offsets+0x116/+0x118 at the same0x92 stride are these exact fields, not names guessed from neighboring data.
4. In0x935066, slice0x93571c–0x93579f zero-extends those WORDs and writes ID to the sixth-argument output pointer and level to the first stack-argument pointer. This occurs inside original eligibility/control flow, which this module does not emulate.
5. NPC caller0x56754c passes local ID rbp−0x40 and level rbp−0x44 outputs. Later0x5676f4–0x567711 passes those integers as ESI/EDX to0x6c0140, receiver from GOT0x1e8d920. ELF relocation identifies that receiver as g_SkillManager. The boss receiver GOT0x1e89dd0 is g_SuperBoss. This establishes reference flow into skill lookup, not that any particular row executes or succeeds.

## INI projection and unknowns

The existing drop INI reader's proven KIniFile slot/default, ASCII key grammar and native-hash duplicate/collision boundaries are reused. Missing keys default0; duplicate/hash-colliding keys have null typed values and no candidate choice. Duplicate sections preserve all entries and suppress joins, not a guessed first/last winner.

Unlike the older ASCII-only drop-file envelope, these boss files contain GBK speech/comments. Latin1 here is a **one-byte reversible carrier**, never a claim that Chinese content is Latin1. The authenticated raw bytes remain authority. Keys/section names stay in the bounded ASCII grammar; arbitrary non-NUL value/comment bytes are retained. Only requested integer fields are parsed. Unknown syntax remains unsupported, not silently normalized.

Native getter0xf57e12 copies at most31 bytes and applies atoi. The existing pure `SourceMonsterSkillReferenceReader.ReadInteger` provides the shared bounded ASCII/no-NUL/int32 parser, including proven whitespace/sign/prefix handling. This supports real IDs with trailing tabs. It rejects non-ASCII numeric operands, overflow and full operands over4096 bytes as new projection fences. Entries≤16384 and original reader file-size budgets remain enforced. Declared and WORD-narrowed IDs have separate joins; no silent alias. Whole-master duplicate IDs remain existing fail-closed loader behavior.

## Pilot and checks

Authenticated 武松.ini SHA256a2a0193c35b2806112e50ee5c1001bbb1958a2b759f055a27a4e7cbe21062e47 declares (711,1),(623,4),(624,2),(622,4); all four map to the authenticated master with row provenance retained. Checks scan all59 indexed boss files, byte-round-trip their original content, validate master candidates and exercise missing/default/duplicate/narrowing/overflow/count fences. All59 files expose1,558 ordered primary declarations:1,262 unique master matches and296 zero/nonpositive IDs; no missing positive master IDs or unsupported files in this pinned corpus.2,952 checks passed. Exact totals are in configuration-check-result.json.

Actual Host and checker compile against existing project dependencies, without stubs. No original executable, gameplay, trigger or item/skill transaction is run. Master existence remains a data reference only.
