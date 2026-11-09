# Original three-target reset with retained adjustment

`ClearTargets5e20d2` implements the complete original leaf on the same three-slot owner already used by damage-tail insertion, selection and maintenance. It clears index78, score84 and timestamp90 for each slot, including nonpositive indices, while retaining signed adjustment9C. It does not call dependencies or introduce a new scheduler.

This differs from periodic `Maintain5e1db8`, which only clears selected invalid positive-index slots and retains timestamps, and from the broader `5e2022` reset, which also clears adjustment and other owner fields. The latter is deliberately not represented by this API. No production caller integration or complete Host tick is claimed.

Evidence: the complete original leaf disassembly at `docs/reverse/gs-ai/phase2/payload/evidence/5e20d2.asm`, from 0x5e20d2 through ret at 0x5e2134. The stores occur in index/score/timestamp order for each of three slots. The adjacent original `5e2022.asm` independently demonstrates the separate adjustment-clearing operation. Existing provenance pins are retained; no original executable or scripts were executed or imported.

The checked-arithmetic test covers extreme signed indices/scores/timestamps/adjustments, idempotence, empty selection, and feeding the cleared owner into the actual last-empty damage writer and selector to prove retained adjustment reuse.

## Validation

320 checks passed in Release with checked arithmetic enabled. The unchanged shared runtime lock and 120-second / 1024-MiB aggregate / 768-MiB per-process guard were used: exit 0, 3.01 seconds, 298384 KiB aggregate peak and 155208 KiB process peak, with no guard failure. Full command and result are in build.txt.result.json. No full-game execution or caller scheduling was tested.
