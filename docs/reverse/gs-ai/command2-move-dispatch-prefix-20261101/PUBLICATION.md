# Publication and execution boundary

The frozen source README describes the earlier pre-run state. Subsequent isolated execution passed **25 scenarios / 155 checks** (build 3.26 s, run 0.75 s). The unchanged previously compiled command-2 gate regression passed **37 scenarios / 387 checks** in a separate 0.25 s run; it was not rebuilt or substituted.

This module implements only the fixed command-2 dispatcher prefix and the initial backlog rejection: clear byte +0x158, sequentially snapshot three QWORDs, select command 2, read the original signed-byte queue count after the original two command observations, return 0 when count > 1, and apply the original conditional sequential restore. Count <= 1 stops at `MovePrepareContinuationRequired` at 0x5B643F. The original consumer, enqueue and gate remain unchanged. Queue Pop, raw snapshots and any reached writes survive rejection/Required/fault; this is not rollback, actual movement, skill execution, packet delivery, original GS execution or ordinary-game integration.

The first b795 source draft was corrected during static preflight by adding one missing namespace import. It was **never compiled or run**; do not invent a failed runtime receipt for it. Final executed manifest is `8bcd12b7958dc3cbfb66a3741cc79d207a03ede6eeb31edd04a481a204343a17`. All six new packet files and 54 existing linked inputs were independently compared byte-for-byte with the actual checkpoint; all 25 trace digests were recomputed.

## Repository isolation and reproduction

The independent test project disables default Compile items and explicitly lists its 54 Compile inputs. Its 54 pre-existing linked inputs also include data/configuration files; those existing repository files are pinned, not resubmitted. The six new files reside only under this docs packet, outside the ordinary Client/Host project roots. No ordinary project includes this packet, and no full game rebuild is claimed for it. Existing source pins use exact historical repository evidence at `8ab189de44e613318319b0f7b3ad645b7fd3cff1`; no private binary or new extraction is included. Paths in source-manifest and linked-inputs retain the original `repo/` packaging prefix; the packet is located at that repository-relative docs path after removing that prefix. Evidence source-pins are relative to `docs/reverse/gs-ai/`.

## Actual raw-result digests

- `gs-move-dispatch-checkpoint01-build.log`: 495 bytes, SHA256 `e571bde639915530a66a563d7b40c3cecd523636eb8c727837a2393148bf5c6c`.
- `gs-move-dispatch-checkpoint01-run.log`: 15620 bytes, SHA256 `e5ebbb90fe3514180ae6ad4120c0e42aaa332eba2ff64e4759699097bec8f28d`.
- `gs-move-dispatch-command2-regression01-run.log`: 23846 bytes, SHA256 `1b6aad619237b17caf3c5e4b0cf1905cfabf824bf16569d5c4f9d17f0d533687`.

Build/run limits were 90 s / 30 s and 6 GiB group / 4 GiB process. Safe results retain observed elapsed times/RSS separately. Local execution is not a claim that repository CI ran or passed.
