# Reached previous-skill deadline window

## Corrected interpretation

The prior5bea98 writer stores a signed32 deadline13A4, not an established conventional cooldown-ready time. Its identified direct consumer rejects when current signed frame is GREATER than deadline. Equality continues. Do not invert this comparison or subtract with a rollover correction to fit a cooldown label. The d23154743 writer arithmetic is unchanged.

A bounded static scan of the entire fixed ELF's objdump instructions found two direct13A4 stores (initialization and the restored writer) and one direct getter6b14de. Searching direct calls/jumps to that getter found6a1c55. This is not exhaustive indirect-call/dataflow proof. Original code was never executed. The earlier NPC-only scan missed this getter because it lies outside that range; its absence was not treated as whole-program absence.

The complete caller FDE is6a0776..6a2803. At6a1c37 or6a1c63 the source sets eax=0 and jumps to6a27f9, which only restores stack/registers and returns. Passing this slice continues6a1c6d, NOT caller success. Later checks can still fail and the caller has a separate final1 return. Nearest-export objdump names do not identify this function's gameplay purpose.

## Exact reached behavior

The caller has already selected the actual definition/level (including its alternate-owner branch) and executed earlier conditions. This API does not recreate or bypass them. From6a1ba6:

- Read definition+4C as signed32. If<=0, continue immediately with no previous-skill or frame read.
- Otherwise reread4C, capture it, and read owner13A2 as signed16 through6b14c8. Nonpositive previous value rejects.
- Read definition+08. If not equal to previous value, compare the three10-bit fields of captured4C in order. No match rejects without reading time.
- Capture current frame, then read current13A4 via6b14de. Signed frame>deadline rejects; otherwise continue.

Both4C reads and callback ordering remain observable. In particular the second read may differ, and frame is captured before deadline getter effects. The managed bool is NEW branch-result representation: true only means continue6a1c6d. It grants no runtime authority. Definition field labels beyond offsets and proven bit tests are intentionally not invented.

## Verification and boundaries

1012 checks pass under the unchanged shared runtime lock and120s/1024MiB group/768MiB process guard. Cases include all three packed slots, direct+08 match, signed16 boundary, disabled gate, short-circuit read order, changing second4C, deadline read after frame, equality/just-beyond, int32 extrema, and actual BlueCastDeadline→BlueCastWindow composition on the SAME synthetic owner. This does not claim a live owner or complete skills path.

Fixed ELF SHA is verified, and exact caller/slice/getter/return byte ranges are pinned. Published snapshot duplicate scan examined314 nonquarantined heads/2095 unique relevant C# blobs and found no address hits; later/unpublished/renamed equivalents are outside this scan. No isolated branch, denied source or source script was imported. No Host/Client/VM run, no movement-unit conversion and no NEW chase change. Disk remains2.4GiB free.

This batch is held locally pending publication authorization; no push was attempted. Follow-up should establish the actual selected definition+4C producer and all earlier caller gates before attaching this reached window to a runtime path.
