# Oracle provenance and implementation acceptance

This corpus is manually derived from local static x86-64 evidence. It is not output captured from GS and does not execute or emulate GS instructions. `source_model.py` is research-only Python, not production or a source of fake relations for Host.

- Caller source: 0x53159a..0x5317c6; vector helpers 0x5392b6..0x539395 and 0x539552..0x53957c.
- Name lookup/pool: 0x96322a..0x9632d1; 0x9693c0..0x969476; find/lower_bound/comparator ranges enumerated in ../EVIDENCE.json.
- Evaluator: 0x96a358..0x96a490; key builder 0x96a6e6..0x96a73f; +0x0c and +0x78 getters; override lookup/erase ranges in ../EVIDENCE.json.
- Hash: 0xf566e9..0xf5676f.

The deterministic corpus tests logical containers with valid structures, stable byte strings, opaque pointer-equivalent identities and normal sender returns. Tree allocation/rotation/address equality is not being modeled; identity is explicitly carried by opaque handles. Negative pool indices and valid-name misses are real normal return branches, unlike invalid raw pointers or malformed containers.

Significant trace events preserve source sequencing, conditional reads, cache commit before hash/send, expiry erasure before fallback, gate reads and sender/owner/link rereads. The trace is intentionally not one event per assembly instruction, iterator dereference or strcmp byte. The map lookup's exact tree comparison path is not a caller-side observable in the declared stable-memory domain.

Expected gzip has mtime=0 and both compressed/uncompressed SHA256 recorded. `verify_oracle.py` regenerates source-model output, independently recomputes name hash/pair-key/final outcomes, and checks operation sequences. These checks do not magically prove that two handwritten models are the original binary; exact original-byte evidence and review of the derivation remain essential.

Required future implementation tests also include:
1. Evaluator unit null-left/null-right returns zero, even though slot7 avoids invoking it on either null.
2. Sender throwing before normal return must not be wrapped in invented rollback/finally; no claim of full GS exception equivalence.
3. Gate read spies proving owner-null skips link/sender, negative-link skips sender, absent-sender skips begin/lookup.
4. Register only valid NUL-terminated <=63-byte names in the normal API; explicitly document NEW rejection as boundary protection rather than original behavior.
5. Optional adapter read-spies for send-time owner/link/sender rereads without authorizing callback mutation or dangling identities.

No relation value should be supplied as a precomputed canned result in the implementation acceptance path. Values must be derived from the name index, pool, real record snapshot fields and mutable override state under this contract.
