# Global mission owner: constructed domain only

Fixed GS ELF ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf, static inspection only. g_GlobalMissionArray=278ff60, size B30. Constructor chain 6e3f12→6e45e8→6e4b7a→6e52ce writes +10=49 then +8=49, constructs two 50-slot index chains, inserts 49..1 into free, clears 50 pointers at +18 and +1a8. Derived constructor clears +1d0/190 and +360/7d0.

6e4286 appends to the index-chain tail; 4f23c2 returns the first int successor, including sentinel index0. This is not the existing pointer-based KNode IntrusiveLists implementation, which cannot substitute for its two-int layout. The private finite index chain avoids a second generic container library. No Player36-grid or Host ReceiverIndex mapping is used.

6eeb1e reads low32(+8)-low32(+10); actual fresh zero returns0. The bounded owner supports exactly this never-opened state. Original nonzero scheduling traverses active indices and calls7de73e/mission timers; it remains unsupported. No Host registration, WorldSet readiness or assertion that original startup stays empty is made.

OpenGlbMission E6699C reaches E869D4: freeCount decrement, free unlink6e410e, active insertion6e4286, KMission allocation3b80/construction7df3e8 and binding7df4b6 with Array.+1a8 (fresh null, not Array this), followed by mission table/script loading. Mission.+198 receives that pointer; a nonnull binding supplies SubWorld from its +8. Those dependencies are not fake callbacks. RequestOpenUnsupported is an explicit NEW API boundary, not Lua Open semantics: it throws before mutation. A valid unsupported request also latches the limited runner closed so caught errors cannot turn this into a permanently empty substitute. Negative IDs throw as NEW API validation. There is no successful creation/removal API yet.

Only proved constructor bytes are readable; other bytes remain unmodelled. Each owner has independent storage and lists. Caller synchronization is required, as for the original single-threaded service. No allocation-failure, active mission destruction or startup registration graph equivalence is claimed.

Validation: isolated Debug build succeeded with zero warnings/errors; 13 constructor/order/unknown-byte/rejection/independent-owner checks passed. Driver32294 naturally exited0. No original executable was run.
