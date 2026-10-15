# Same-Player local event producer

Original4e7024..4e709e uses N=P+5fa0 and local listP+5f70.4e703d tests the node's two links. If linked,4e704f readsP+5fc4; zero returns unchanged. Nonzero calls4f2344 to unlink before4e706f writes payload0. Detached nodes skip the unknown payload read and also reach that write.4e7094 appends the same node to the local list. The already published Recovered_PlayerPreCheckerCallbacks.Run4e7024 is reused unchanged.

This finite binding borrows the actual persistent list and node constructed for the exact owned Player. The original write makesP+5fc4 known only when reached; P+5fc0/+5fc8 stay unknown. Repeated linked-zero invocation neither duplicates the node nor changes its payload. Reached reads and writes enforce the live owner. Retirement reuses existing actual unlink/disposal and new allocation identity checks.

This is an explicit isolated source operation, not an automatic special/offline exit, logout or WorkA schedule. Original callers' earlier flags/qualification and later notifications remain separate. Consuming tag0 requires the real4cbb50 removal boundary after unlink; that callback remains unavailable, so this batch does not drain the resulting nonempty queue or claim Player removal. No queue clearing or fake successful callback is supplied.

Validation: driver33057 exited0, Debug0 warnings/errors;15 actual owned-node checks passed. Tests cover initially unknown payload, detached insertion, linked-zero idempotence, linked-nonzero unlink/reappend, unknown neighboring fields, retirement and reused-address fresh identity. No native build or gameplay callback was executed.
