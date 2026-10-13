# Independent fixture interface

- `oracle.jsonl.gz`: UTF-8 JSONL in gzip, mtime=0, one independent fixture per line.
- Input fields: `id`, `initialHex` (exactly 448 raw bytes), `calls` array of `{helper,selector,valueHex}`. Helper is hexadecimal function address without `0x`; selector is signed32 decimal; valueHex is raw64 hexadecimal (scalar values always fit uint32).
- Each fixture starts from its own initialHex. Calls within a fixture operate on the SAME mutable 448-byte backing array without cache/pair/count copyback.
- Every case is in the normal count 0..5 domain. All calls return normally. `expected` and `kind` must not influence the actual implementation execution. No expected exceptions are present.
- Expected each call: `returned` (int0/1), `afterHex` (entire 448 bytes), `stores` (original source logical commit specification, not an observed trace).
- Actual file: `actual.jsonl.gz`, one `{id,steps:[{returned,afterHex}]}` per fixture; complete exact IDs and exact step count required. Produce actual values exclusively from actual method results/backing bytes. Duplicate, missing or unexpected rows fail closed.
- No mutable observer was authorized. Normal helpers have no external callback boundary. Thus actual final-state dynamic evidence and actual assembly IL/source write-order static evidence are reported separately. Do not label expected store lists as actual trace.
- Raw and compressed fixture SHA256 are pinned in ORACLE_STATS and FREEZE.json. Decompress and verify raw hash before execution. Decompression is deterministic but re-gzipped identity may differ across gzip implementations; compare the specified gzip input as bytes.

Scope: independent mathematical oracle transcribed from frozen original ELF source evidence. It does not execute or emulate the original GS, validate network integration, or assert JIT instruction order, atomicity or concurrent visibility.
