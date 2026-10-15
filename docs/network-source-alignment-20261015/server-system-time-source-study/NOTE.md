# S2C5 source boundary

Fixed jian2Code GameSessionHandler357–363 reads I32 timezone seconds then I64 server-start seconds; AppTime63–82 negates timezone for display and calculates day boundary with signed remainder. Shared MobileClockCodec already encodes this layout. This is distinct from opcode4 wall-clock milliseconds and opcode6 MoveProver monotonic anchor.

Current BusinessServer owns an injected TimeProvider, but no immutable startup timestamp/timezone snapshot. StartAsync starts the listener; current opcode3 reply4 reads current UTC milliseconds. No server opcode5 producer was added.

GS startup4b04ee calls time for srand and helperf628b4; its proven target is a separate DWORD seed. This does not establish the mobile server-start field. Core frame0x60 and raw time counter24 likewise must not substitute for that field. No source-equivalent GS login sender/timezone source has yet been established. A proposed NEW process-start interpretation is explicitly deferred, not established as original network semantics.

## Bounded login/Ready sender audit

Direct ELF inspection: DB-stage0 callers51eeaa→6492ec and51eecb→648bae. The former writes PC0x22 from map arguments and sends through global+130b20; the latter's exact body648bae..64921b builds PC0x23. Its direct calls do not invoke time/localtime/tz conversion. This does not establish absence in every transitive helper.

Ready6745d6..674c45 has its existing world/object/receiver attach and later mandatory service/event calls. Its tail674b76→6528ce emits PC0x9d: source global+1a2fe9 copied with strncpy32, byte32 nulled, followed by signed DWORD global+0/+4; send length0x29 to P+2fc. Those two DWORDs are already source-bound to servercfg.ini Server.RealmType and IsMatchRealm by the separate realm study. They must not be reinterpreted as timezone/start time. This sender is a concrete additional login-information contract, but no corresponding mobile message has been established here.

Specific remaining boundary: the Ready service/event transitive chain and any later-version mobile5 producer are unclosed. No blanket claim that GS has no time synchronization is made. The next bounded useful source target is the actual PC0x9d realm-information consumer/mapping, rather than fabricating a time packet from its similarly shaped fields. No DTO/Host changes, SDK run, or original GS execution occurred.
