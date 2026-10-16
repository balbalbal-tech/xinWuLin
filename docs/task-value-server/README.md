# Task requested-value compatibility sender

User-approved NEW cross-version mapping: original GS PC `0x50` has no matching jian2Code receiver. An explicitly negotiated mobile extension carries only the original requested-value notification, not a complete/current task snapshot. Shared wire and client cache are supplied by the paired task-value-notification batch.

## Source path and bounds

The existing `Recovered_PlayerTaskSetter.SetSaveVal7e6212` remains authoritative: configuration/access check; durable Host-backed write; all 36 actual mission mapping slots; changed-and-needSync event; fresh owner/link; requested-value packet and captured sender; fresh final owner/link; synchronous sender. Same-value needSync1 still sends. needSync0 does not send and the existing enabled chat2012 producer remains needSync0. Nested setter invocation ordering remains the unmodified source ordering; this batch does not invent an enabled nested mission producer.

The typed adapter accepts exactly the original nine-byte PC packet (opcode0x50, signed key in0..65535, signed requested value). It forwards the captured sender/recipient without reading the post-callback task value. Logical Host table addresses are explicitly NEW managed bindings, not ELF addresses or recovered pointers.

The Host task2012 test-domain entry uses actual persistent task storage/configuration, an actual Player/paired-NPC connection lease, and its real constructed 36-slot empty mission mapping. Changed writes use the same fully initialized four-VM scope's actual event definition and current native-validated watch count. The original zero-watch branch records statistics and returns before Player script context; positive watch counts remain unsupported. Full login/exit handlers are not enabled by this batch.

## Negotiation and lifetime

Server option and the current successful Auth/Resume request must both opt in. Resume renegotiates; a ticket does not inherit capability. Defaults omit new JSON fields and remain false. An older strict server rejects the new opt-in field rather than silently downgrading.

Loading is a valid selected Player domain: no Ready/AOI filter is applied. Recipient is the actual final link, and the writer retains its existing exact ticket, selection stamp, and authentication generation checks. Missing/stale leases reject. A queued frame cannot move to a replacement selection/session. No replay cache capture is used.

For an operation with a preflight admission gate, lack of negotiation rejects before a write. If the original setter nevertheless reaches the mandatory typed send without capability, it throws a NEW fail-safe error after preserving the original completed write/callback prefix; it neither reports delivery success nor rolls back. Internal fixture entry can separately exercise these boundaries. No new public socket task-setting command exists.

## Dependencies and validation

Requires the paired task wire/DTO/client batch, capability options batch, actual task-count-zero scope consumer, and frozen original Host timechain baseline. No native ABI change in this batch. Validation results are recorded after actual terminal runs; constructing the candidate alone is not a test pass.
