# NEW opt-in task notification client bridge

User explicitly approved this cross-version extension on 2026-10-16. This batch adds the shared codec/auth capability schema and actual client ingress/cache. It does not implement or enable the GS setter, skip mission/event callbacks, add UI, or claim a full task snapshot.

## Allocation and source contract

NEW S2C opcode2800, mobile frame U16LE length12/U16LE opcode, payload U32LE key/I32LE original requested. Key range0..65535. Exact8-byte payload; no trailing/truncated acceptance. Original PC0x50 is not reused: mobile80 is mail. No acknowledgement, coalescing, retry, value normalization or synthetic defaults.

Official32d85aa976a21093556b75415128076b17a26f71 directory OIDs were checked: all49 root shared C# files and24 mobile subdirectory C# files match the inspected dependency bytes. Two absent Markdown files are reported separately. Inventory finds198 current ushort extension constants; original fixed jian2Code28a9d045 cache has342 distinct handler assignments and291 distinct literal NetPacket.New codes. Additional full-cache2800 search found only unrelated UI/error/render constants; original direct constructor literals and variable RPC sends were inspected (RPC responses39/40, movement proof parameters), no2800 protocol consumer.65535 remains fragment sentinel. Current Host/client network source2800 occurrences are only unrelated NPC coordinate values. This is a NEW allocation in this project, not an original reserved number or claim about every possible client version.

Original7E6212 sender contract is documented in player-task-setter-study and precision addendum: access validation→committed requested store→complete ordered mission callbacks→conditional complete task-change event→fresh owner/link/needSync gates→sender/final recipient fresh reads→original requested notification. Same-value stores can send. Nested callbacks can produce an inner notification before an outer original-requested notification. Cache therefore means last received notification, not final authoritative task-array value. These source execution details require the separate real server adapter validation; the client test uses a declared synthetic TCP peer.

## Capability and ownership

AuthRequest/ResumeRequest optional bool TaskValueNotifications and AuthResult bool TaskValueNotificationsAccepted defaultfalse and omit default JSON, retaining old request/reply schema. Version remains1. Client constructor enableTaskValueNotifications defaultsfalse. Enabled facade injects requesttrue on every Auth/Resume and requires successful reply acceptance. Disabled facade rejects unrequested acceptance. Resume must renegotiate; ticket possession does not imply support.

Server integration must accept only server-optin + actual peer request + successful authentication. Existing old server Strict rejects unknown fields, so enabled new client/old server is unsupported rather than automatic fallback. Old clients omit the field and must never receive2800. No arbitrary capability bag or second negotiation opcode is added.

Client acceptance is exact connection/auth generation. Cache receives only current selected character in Selecting/Loading/AwaitingEnter/InMap/AwaitingLoad; no Ready gate. Missing key is unknown, including after reconnect. Equal and repeated notifications overwrite in actual receive order. RetireScope clears cache; RetireMapScope retains it, preserving same-lease map travel. Logout, disconnect, failed lifecycle and session replacement retire acceptance/cache; local Leaving drops fully decoded in-flight old role notifications. No durable cache or cross-socket replay.

## Verification

Driver45185 natural exit0; Debug0 warnings/0errors;53checks. Exact original-width vectors, malformed frames, default DTO omission, real TCP auth/resume capability requests, missing acceptance failure, Selecting/Loading notifications, same-lease44 transition retention, ordered values, role retirement/in-flight notification discard, reconnect empty cache and renewed capability, logout clear, and unsolicited packet refusal on disabled facade. No reflection injects receive queues or ownership, no Host/GS execution in this test.

BUILD_INPUTS records every actual source dependency. Shared DTO preimage is official32d85 exact. Main MobileBootstrapClient.cs preimage includes the already-tested pending mobile75 receiver hook; this batch preserves it and depends on that batch's serial publication. Other dependency trees are copied from native-clock-resume-next/source with their historical/pending tested inputs; the full test tree is not asserted to be a clean main checkout. Client task partial is independent of later75 metadata display changes. Sole writer must check exact official preimages before publication.
