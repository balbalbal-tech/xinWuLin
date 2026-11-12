# MobileFuhuWaitingGameUiView

Exact source for the accepted NEW Fuhu on-demand waiting-feedback component test. Result: [QA](../../docs/qa/mobile-fuhu-waiting-gameui-20261112/README.md).

Actual new Probe plus reused Bootstrap and fixed production Client exercised three groups/twelve checks/one grey click, nine supplied projections/eight visible/one hidden, six public root Window input events/four hover proofs. No production file changes. The existing waiting production change was published at9e6ccd9d.

`project/` keeps the three actual C# sources, source scene and project bytes. `CASES.json` retains its original source-preparation status field; it defines the unchanged test matrix, not the execution result. The actual result is in QA. `oracle.py` and `strict_logs.py` are exact accepted report/complete-log parsers. `verification/` contains the actual raw PE/PDB metadata parsers, not an engine runner.

Read-only saved-record verification, no compiler/engine:

```sh
PYTHONDONTWRITEBYTECODE=1 python3 -B tests/MobileFuhuWaitingGameUiView/verify_recorded.py
```

This checks published bytes, complete logs, business/loaded schema and source identities; it is not a second native test. `RECOVERY.md` and `recovery/` are unexecuted relocation templates, not permission to run or a turnkey reproduction. New builds must obtain new raw identities. The previous failed a2-source native attempt remains recorded.
