# Continued effect construction on the same record

The new factory covers reached70f453 item copying into the original160-byte zeroed item payload. Count is compared UNSIGNED against20, so a negative int is capped to20, not treated as0. It copies8*count bytes, stores count lowbyte and skill18. Selected constructor defaults are now represented:30/31=0,32=20,33=8,DC=0. This is not the native allocator, vtable, node base constructor or earlier target/special eligibility gates.

After the existing source capture, the same record resumes70f511: a non-null source with D2 exactly12 queries6166da then6c3cc8 and setsDC only if the result is nonzero. Skill interpreted unsigned<=9999 is resolved via6c0140(skill,1,0,-1). A non-null skill object supplies vslot10 selectors18h,19h,6,7 in that order, each truncating to its byte field. Missing skill leaves defaults, not invented zeros. Finally writes raw time2C, level1C, lowbyte35 and field20, stopping at70f662 before routing or time conversion.

Actual source/pool and skill cache interfaces remain explicit dependencies. The exact pool's4bb42e is just index bounds plus pointer slot; UID comparison belongs to the existing60dbae binding. No frozen constructor/cache/registry path was edited or instantiated as a workaround. The managed source clone and explicit callbacks are not liveNPC orHost access.

Tests exercise count extremes, constructor defaults, sourceD2 gate, unsigned skill domain, metadata absence/truncation/order, earlier writes surviving later failure, and consumption of the constructed fields by the held activation component. The final handoff test supplies an explicitly observed time value; it does NOT claim to execute the missing70f662 deadline/routing continuation. No duration units or successful registration are inferred.

NEW safety: short source buffers reject before copy; construction requires successful source-capture completion and an unpublished record, disallows replay, and poisons the record on callback failure to prevent append. These are managed safety limits, not original exception semantics. No full build or network delivery is claimed.

Validation: new construction, source-capture and held-activation regressions each passed in2.76s under unchanged120s/1024MiB/768MiB guards; no trigger. Exact counts are in logs.
