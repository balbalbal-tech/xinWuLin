# Timing object field predicate — new 2026-10-29 cold source

Five complete native FDEs total239B, source-pinned to recovered ELF ecc28850...:74CF50(24),74CF86(24),74CFBE(24),74D2A2(80),74D2F2(87). All direct callees included; no virtual, float, clock or allocator within this chain. No original GS execution/emulation; no full Timing or production adapter.

74CF50 and74CF86 read unsigned BYTE at receiver+62C/+62D, returning int0..255.74CFBE reads unsignedWORD+62E, int0..65535.74D2A2 reads first==2, then only if true reads second==20, returns0/1.74D2F2 preserves predicate XOR1/AL gate then only if true reads WORD and checks signed int0..99. Its negative check is present in original source, but cannot be reached through the complete unsigned getter; no invented unknown negative callback. Address arithmetic wraps64. Fields are observed in original order, no snapshots/revalidation.

Object type meaning, allocation/lifetime, address resolution, canonical instance identity and current live object state are NOT established by these offsets. No GS-to-Unity hardjoin. Caller must bind the identical backing; tests use explicit synthetic byte storage and fail on missing bytes, not unknown->success. We intentionally use neutral field names rather than infer an equipment/item type from nearby symbol labels.

15 authored scenario groups (NOT actual PASS yet): full getter byte/WORD domains, full discriminator bytes, all65536 threshold WORDs, exact byte-byte-word read order, short-circuit missing fields, missing required first/second/WORD, mutation before later reads, no reread of prior captured fields, wrap64 and two-address isolation on one backing. Package-relative two-source test project; ancestor imports disabled and package sources empty.

Full Timing6AA83C arithmetic/context remains required. Literal18f not18Hz; no original casting/skill initialization/productionAI claim. This package is independently new, not an old lost frozen payload.

Static command from package: `python3 verify_source.py --elf ../../toolchain/original-gs/derived.data`. Source verifier verifies original ELF hash, complete FDEs and exact disassembly, all direct callees. It does not build/run C#.
