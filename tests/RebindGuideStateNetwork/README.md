# Optional task-state snapshot for retained task UI

Parent: 54bcebc90f810cc52b446d2c51afeddee53f1c23 (schema18 task network v5).

Version6 adds the explicit InspectTasks request and TaskState reply. It runs on the same authenticated, selected, entered task stream with the same nonce, request watermark and exact root CAS. The response contains exactly the original1267–1269 IDs, source SHA-256s, original titles, actual NotStarted/Active/Ready/Completed phases, progress, instance IDs and durable receipt IDs. NotStarted is only an absence fact, never an acceptance permission. The wire does not include inferred XP, new action capabilities or client-supplied eligibility.

The server reads the last committed business transaction from its actual same-owner Store under the map gate. Owner bindings cannot rewrite task phases or reward receipts. Successful reads neither attach a Core nor write the root, change contact/page state, issue proofs or consume reward capabilities. Stale reads return rejection without a state array. Existing unsafe/unknown outcome retirement remains unchanged.

The strict codec allows the array only on TaskState, in exact order, with phase-specific instance/progress/receipt shapes. Completed requires a real receipt. Old protocol versions are rejected and no default Host route is registered.

The actual TLS fixture exercises fresh, contacted, Active, Ready and Completed states for the three real tasks, comparing every response with the actual Store and exact committed bytes. Reads during contact must not break original page acknowledgments. It also checks malformed state replies, stale CAS, original payouts, replay retirement and cold recovery. Actual service/route/protocol and Store/Core sources are compiled; other formal DLLs are hash-verified. Real1207/manual upgrades/timed movement are server-side preparation, not wire movement claims.

This is a network prerequisite for original TaskForm presentation. It does not install a UI, expose reconnect/restore, grant equipment authority, migrate profiles or change default registration. A future client must bind these facts to its live selected owner/root and must not turn phases into execution permission.
