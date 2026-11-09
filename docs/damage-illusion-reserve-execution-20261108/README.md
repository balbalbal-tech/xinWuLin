# Illusion reserve production feeding the receiver's169 consumption

728ad2/728b3c SET168/16A on mode0 and SET0 on other modes, without changing the active169/16B reserves.728ba6 saves oldC1: only initial mode0 with oldbit2 clear copies168→169 and16A→16B. Repeated activation does not replenish a169 already consumed by the receiver. Nonzero mode clears169/16B only when oldbit2 was set, but always clearsC1 bits2/4 and calls64a1ae(-1). Both branches then require60a824.

The implementation uses the SAME attribute dependency as the receiver normalization, so tests produce169, consume it through5c89f0, prove repeated activation cannot refill it, then withdraw and reapply to refill. Raw input is explicitly reached synthetic2000, not an assertion that LuaZ has passed preceding record mutation. Full receiver-to-HP/Host is not connected.

Activation sends a9-byte29 message but the original function initializes only byte0 and the identity DWORD. This NEW safe domain requires explicit observed tail4 bytes; it does not zero-fill or expose unspecified native memory. The component itself performs no network transmission. Identity, notification, transport call and60a824 refresh remain explicit required dependencies; tests record their call order but do not claim real delivery or completed refresh semantics. The latter actually computes attributes and must not be replaced by a no-op in a live integration. Partial failure poisons transition replay while preserving earlier writes.

No frozen entry, real NPC pool or original binary execution is used.

Validation:628 checks passed in3.01 seconds, unchanged120s/1024MiB/768MiB guard and shared lock, no guard trigger. One test-only nullable warning remains (CS8602); full Host/Client/online combat not run.
