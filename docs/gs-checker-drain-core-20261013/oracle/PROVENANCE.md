# Independent oracle provenance

Generated before this agent read any production CheckerDrain C#.

Inputs were only the matching original ELF, local static objdump evidence and the prior property/helper/reset/transport source reports listed in ../INPUTS.json. The implementation worker supplied its intended boundary signatures and requested signed-byte/NEW exception test coverage; no implementation source was supplied or read for generation. The resulting fixture was not fitted to production output.

The first frozen oracle contains:
- 232 source-control-flow scenarios, including all 10 slots x 6 counts for ordinary, negative-link and missing-NPC paths
- 12 valid-slot reload injections, 12 signed-count/early-return scenarios, 8 ignored-dispatch-result scenarios, 4 ignored-slot-result scenarios
- 2 direct0x88 ordering injections and 6 explicit state-write injections
- 10 separately classified NEW managed-exception and invalid-slot guard cases
- 27 instruction anchors and 10 full source ranges (1,982 B)
- a derived exhaustive branch check over all 256 raw count-byte values with no real append helper

These are an independent static-derived oracle and source-byte checks, not original GS execution, instruction emulation, native runtime differential tests, verified real getters/callers, transport or network interoperability.

The template buffer and injected slot effects are deliberate test inputs. Unknown real getter values, owner mappings, timing and ACK/retry behavior were not fabricated. NEW exceptions and invalid-slot guards have an explicit false GS-equivalence flag and are not mixed into source-normal-return cases.

Read-only reproduction:
`PYTHONDONTWRITEBYTECODE=1 python3 attribute-scheduler-readiness-20261013/oracle/verify_oracle.py --elf gs-sync-static-20261013/SO2GameSvrD.unpacked.elf`

ORACLE_MANIFEST.json freezes the deliverable files and their hashes. Any later implementation review must retain these prior-source fixtures; changes require independent source justification, not merely disagreement with a production result.
