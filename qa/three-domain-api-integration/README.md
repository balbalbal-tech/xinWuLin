# Three-domain API integration checkpoint

Compile-only evidence, 14 November 2026. No production changes in this record.

| Domain | Fixed base | Complete production files | Compiler outcome |
|---|---|---:|---|
| Legacy skill UI | `7e435230` | 15 | Exit 0; 2 outer-facade warnings |
| Ordinary bag UI | `6d0c5ec0` | 22 plus exact leaf declarations | Rounds 1/2 failed for missing dependencies; round 3 exit 0, 6 outer-facade warnings |
| NPC task UI | `c9bb27c9` | 29 plus exact scroll/depth classes | Round 1 omitted actual continuation interface; round 2 exit 0, no diagnostics |

These checks compile the real domain partials together, closing earlier single-method or isolated-mount type-check gaps. They still use explicit exterior facades. They do **not** establish a complete Client build, native layout/Tab/Enter/Escape/focus behavior, resource loading, startup, networking, or server transactions. No API output was loaded or Main/Auth/Store run.

The independent review rehashed all listed production-source blobs and final input manifests: skill 18 C# source/fixture hashes, bag 193 compilation inputs, NPC 199 inputs. These counts have different scopes and are not test counts. Compiler results and diagnostic logs were inspected, not rerun by the reviewer. Bag/NPC results record reaped leaders and empty process groups; the skill runner records exit and UTC times, not a process-group census.

`evidence.json` records repository-relative source identities, toolchain, every round's outcome, log hashes and facade boundaries. Earlier failed logs remain retained, not rewritten as success. Raw logs, source copies and fixtures are deliberately not duplicated here. This is a compact evidence index, **not** a standalone or portable reproduction recipe. Compare fixed blobs before applying these results to later commits.

Remaining acceptance work: full-client integration as appropriate, native resource/layout/input checks, and real server/transaction verification. Do not equate these compiler exits with functional acceptance.
