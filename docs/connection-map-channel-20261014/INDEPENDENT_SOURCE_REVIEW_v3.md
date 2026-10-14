# Source-only follow-up: connection/map channel v3

Status: C1 CLOSED IN SOURCE; no remaining source-review blocker in this stable snapshot. This is not a final candidate PASS. Final restored dual-configuration tests, mutations, artifact/input evidence and seal remain pending.

Verified stable MANIFEST SHA2562e1bb3411e764494338792f88592082d85b99a2cb378b88d31b684bae305ff31, all four file sizes/hashes, and exact v2→v3 diffs. GameConnection.cs and the test project remain unchanged. Facade source SHA2562b6215af9b99bd1704c0f8b3ec1a59877681bd0302ebdbe8cb74a01dc0599c02; regression Program SHA256a924e3aa720eeba421febb80056af3b1fd31c8e9f78ae27bc4e2348478d24994.

## C1 correction

Pump's matched-exception catch now compares pumpGeneration with the current facade ConnectionGeneration before calling Fail. A replacement owner causes the old invocation to return without Fail/Disconnect or another dequeue. Errors on the same generation retain their prior Fail mapping. This closes the previously identified path where a callback establishes a replacement then throws before HandleWorld's post-Apply identity checks.

The change deliberately treats an error from an already-retired packet as belonging to that old owner. It preserves the old committed write prefix and leaves the replacement untouched; it does not broaden the catch filter, retry, invent successful Apply completion or consume the new owner's queue. The existing narrow transport gate and lock-free callback dispatch remain unchanged.

## Regression source review

The actual-socket replacement sequence now runs normal return, InvalidOperationException and InvalidDataException variants. Each captures raw75 before retirement, connects the replacement, sends an unknown frame on its real socket, and waits until that frame is queued before optionally throwing. Assertions require replacement phase/transport still connected, old generation advanced, new queue still one and opcode65000 not observed, old owner retired and new presentation empty. A separate next Pump must reject the unknown frame. AppliedMessages is correctly1 for normal return and0 for throwing callbacks.

Two same-owner exception cases ensure the guard cannot become unconditional exception suppression: raw75 prefix is observed, AppliedMessages remains0, the facade becomes Failed with the original error message, transport closes and old attributes retire. EOF/invalid-header/truncated-body/Loading retirement tests and normal idle behavior remain in the stable source.

These are independently inspected test assertions, not claims that this reviewer ran or observed the final suite. No SDK/runtime execution, mutation-tree reads or candidate edits occurred. Final publication must bind this reviewed production and test snapshot to the final restored build evidence.
