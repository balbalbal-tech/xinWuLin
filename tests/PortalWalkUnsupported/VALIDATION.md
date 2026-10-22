# Unsupported portal-walk presentation

This single production change reports Unsupported and disables start when the current session has not negotiated multi-corner walking. It does not enable that capability, send a new packet, alter the server, or change diagnostic controls. Existing unavailable conditions, current-route ownership, cancellation, retry and arrival semantics retain their priority. The parent is `396c837a5926f49cb82ed77743f273ebe89916b5`; its Portal control leaf is Git blob `dfe3de465b1b6ffe8c61d1a52ccfd76279cbe9ea` (SHA256 `67863b8c43ae62911781ddf11ef950dfe03440c5d9f60b3e0486aa2e81d09b04`). Candidate SHA256 is `86d84a98d00699cdd730301ba253d484c0b4f97b49dab435558f6bc805776130`.

The original isolated test ran baseline 4 checks, reproducing the misleading enabled state, and candidate 31 checks, with both builds at zero warnings/errors. Program.cs, FacadeTestDouble.cs and NuGet.Config here are those exact executed bytes; the project now links the repository production path and the new wrapper uses fresh separate copies instead of archived duplicate production snapshots. Those layout adaptations require a new run and do not inherit the old execution result.

From this directory, using .NET SDK 8.0.426 and Python 3:

```sh
python3 run.py --dotnet "$DOTNET" --baseline-root "$PARENT_CHECKOUT" --work-dir "$NEW_PRIVATE_WORK"
```

PARENT_CHECKOUT must provide the exact parent leaf above. NEW_PRIVATE_WORK must not exist and must be outside both checkouts. The candidate source is taken directly from this checkpoint's client path. The wrapper verifies before/after production identities, builds both variants with the unchanged actual tests and an explicit facade test double, records each result, and leaves both input roots unchanged. It needs no original assets, account, server, saved game, network port, or Godot.

This is production-linked control/UI-state logic testing, not native GUI interaction, real network negotiation, navigation geometry or a full Client build. The baseline's four checks demonstrate a bug; they are not four additional candidate acceptance checks. No capability or gameplay is activated by these tests.

## Independent execution of this portable wrapper

The new wrapper passed all five steps. Baseline 4 and candidate 31 checks ran again, and both builds had zero warnings/errors (MSBuild 2.61 and 2.82 seconds). All nine independently frozen input files matched before and after; the source, tests, project and runner in this checkpoint are the executed bytes. Only this validation document was updated afterward. Results remain facade-double control-layer tests, not a native GUI or protocol run. Capability remains disabled when unnegotiated.

The source-identity guard requires byte-exact checkouts. Disable checkout newline conversion when obtaining these inputs; do not silently normalize a failed hash to make the test pass. The validation fixture reused the identical parent Portal blob from the b761 source cache; no other baseline project input is used, and the same blob is preserved by the 396c parent commit.

Private evidence fingerprints: runner result SHA256 `11a1312608618c90bc61535fe447402841f2bc233a19b8e95c33aaedab7a3252`; baseline test log `966cdfc774ec9f1a3935100d72a4f2cdcf53e7e3dfa0357341d4af694ac2f3b3`; candidate test log `3b224e0833ef6153901a6eaa403c098d093b43bb9709253f4d0593cc7e0bf6a6`. No private logs or generated files are included in this checkpoint.
