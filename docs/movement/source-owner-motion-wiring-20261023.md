# Source owner movement v1 development candidate

Based on a28e1027d6c81b3d7e3638355e54e48a4cfb3baa. Production call sites are now wired, but this restored cloud environment has no available C# compiler. Nothing here has been compiled, launched, or accepted in game. The user owns game acceptance; no claim of a complete no-rollback fix is made.

## Enable deliberately

Set SOURCE_OWNER_MOTION_V1=1 in BOTH Host and Godot client process environments, using the existing source-display profile. Default off leaves legacy 47/49 behavior unchanged. New auth request/result fields have default zero and are omitted from JSON at default. A new client falls back to legacy when the current Host does not accept v1. Existing binaries do not implement these new fields; update both ends before enabling.

Client-only SOURCE_OWNER_MOTION_SEGMENT_METRES is optional, default 2. Valid range 0.25 to 4 metres. Host rejects a submitted segment longer than 4.02 metres; the small excess accommodates stock float32 target quantization. Original distance/domain/navigation authority remains in force, with no client-coordinate teleport.

NEW temporary input policy: finish the current bounded segment, then execute only the latest clicked destination. Long legal straight routes are split into bounded segments; each next segment waits for a matching durable terminal. Explicit stop alone emits a tagged 49. Prediction reaching the segment end does not send 49. If a natural terminal reports a different endpoint or no progress, do not automatically restart an unknown forced stop. This differs from immediate original AutoWay replacement, and may feel slower under a slow Host.

## Code and safety boundaries

- Complete 64-bit Hero/Instance Raw values; server-generated selection Lease tied to exact Peer, MobileSelection and runtime handle.
- Per-version 2973 scope, 2974 command, 2975 terminal. Checked all 177 SHA-verified shared C# files in a28, plus 1456 readable existing Host/client/reference files: no conflicts. The latter include older snapshot files and are not a claim of a complete current repository scan.
- Stock 47/49 payloads remain unchanged inside a bounded envelope. Host validates the stock shape/speed/domain before ledger admission, then checks current authoritative navigation and binds the real newly admitted FIFO token.
- Ready sends scope after hero creation, before speed settings. Client only enables the controller after negotiated acceptance and exact current hero/instance checks.
- Terminal occurs only after SaveMobileMetric returns. It requires the exact current stored record, bit-identical saved coordinates/facing, matching runtime snapshot, matching current FIFO token and IsMetricSpatialTransferReady.
- Saved-record and runtime revisions are independent. No ACK is emitted if saving throws.
- New outgoing frames retain the existing actor-bound ticket and selection-stamp checks; a private exact-frame permit only admits scope/terminal opcodes, not arbitrary packets.
- Every selection retirement revokes its ledger. Up to 16 actual retired scopes per connection are remembered to discard late tagged commands without executing them. Existing writer cancellation and client state retirement remain in use.
- The existing outer receive queue still applies 60 packets/second. No new bypass reader, native thread or broad outbound allowlist was added.

## Narrow checks prepared, not run

The small tests/SourceOwnerMotion console project covers envelope bounds, immutable payloads, double terminal coordinates, duplicate/altered/late stop handling, retired scope isolation, latest-target coalescing, bounded segments and no-progress termination. These are pure component checks; they do not verify native FIFO or persistence failure behavior. Those production call sites were source-inspected, not run.

Compile command when a .NET 8 SDK is available:

dotnet run --project tests/SourceOwnerMotion/SourceOwnerMotion.Tests.csproj

BusinessServer.cs also receives an unrelated skill-catalog constructor insertion from the skills lane. Integrate this lane's semantic diff without replacing that insertion. All other owner-motion modifications are isolated to this candidate.
