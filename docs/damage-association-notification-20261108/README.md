# Bound association notification and capacity continuation

The same registration attempt now resumes at 94f5b7: call the explicit 64a1ae dependency with the retained new NPC and -1, then reread and debit player68E0 using DWORD wrapping. The debit is not cached across the callback. The 94fa1a branch resolves the player's NPC, requires byteD2 exactly20, reads maximum68E4 before current68E0, converts each signed integer to float32 and divides by float32 100 before widening for the original `%.1f/%.1f` text.

The recovered text is encoded as the existing 64e25a-style 51 packet: DWORD text-length+7, WORD50, text and NUL, actual length text-length+8. No packet is emitted for absent NPC or a different D2. A sixteen-byte original sprintf scratch buffer is a NEW safe bound here: oversized text rejects after preserving the already-applied debit. Formatting is the explicit invariant/C-locale, default-rounding finite domain, not a claim to implement all native locale/fenv printf behavior.

Original instructions and the exact format and float divisor bytes are freshly compared with the derived ELF. Callback failure before debit preserves capacity; failure after debit retains it and poisons the attempt. This continues the actual earlier append/binding owner rather than constructing a second synthetic registration.

Boundaries: 64a1ae contains further position/attribute/visibility dependencies and remains an explicit callback, not a no-op or a delivery claim. Send callback acceptance does not establish transport delivery. The endpoint is before 4e03b2 at94f60e, not full successful NPC creation. The original full classification-record loader, live player/NPC pool binding and frozen Host registration are not altered. Tests use finite explicit capacity/identity owners.

Validation: 70 checks passed in 3.01 seconds, original guard120s /1024MiB /768MiB unchanged, exit0 and no guard trigger.
