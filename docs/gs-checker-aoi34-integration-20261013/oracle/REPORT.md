# Checker → real AOI34 source-first integration oracle

Result: READY FOR INDEPENDENT INTEGRATION EXECUTION, not a production PASS.

Minimal integration needs no new production algorithm. Existing New_Aoi34RoutingAdapter fits the existing Recovered_CheckerComposition boundary and invokes Recovered_Aoi34Fanout. Only a real composition test harness/dependency wiring and identity verification are needed unless that execution reveals a concrete defect. The worker implementing that harness has been told not to execute before the final freeze gate.

27 small, purpose-driven cases are physically split:15 stable normal,3 read-port instrumentation and9 NEW-boundary probes. They contain124 single-slot ticks,14011 source raw-read events,31 real-adapter entrance observations,23 normal AOI returns,319 AOI sender calls (including one configured throwing call),68 self34 sends and12 direct88 calls (including one configured throwing call). These are specification-derived observations, not network delivery or production execution counts.

Important manual source checks: old slot0 → advanced1 AOI, every other oldslot1..9 uses self for existing pending, packet lengths13/17/21/25/29, same448B and persistent shared arenas through reset/multiple checker histories, immediate88 prefix before advance, current+eight ordered regions with dual linked lists, shared100 body budget,96 sends when four bodies filter, all subsequent head reads after budget0, resolved NPC identity/self exception, secondary gates, fresh sender followed by link reread, ignored AOI command argument versus fresh global-function selection, modifier34null read and unsupported nonnull prefix rejection, vptr scope, and fault prefixes with pending retained.

Source-only crosschecks PASS:
-12 previously frozen AOI source cases,3552 raw/send events match the new independent AOI spec exactly.
-15 normal integrated scenarios, with AOI internals removed and read indices renumbered, match the unchanged prior independent ten-slot composition source model in full states, bytes, reads and relation events.
-Small hand-specified scope goldens and10 synthetic comparator rejection controls pass; synthetic healthy control passes. These are not actual/mutant production results.

Static source identity is pinned at287 dependencies.180 original asm files,11434 instruction-byte rows and44743 bytes were checked against the pinned original ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. The ELF was only read as static data, never copied, executed or CPU-emulated. Existing reviewed C# source was read for compatible API planning and pinned identity only; it does not supply oracle expected bytes.

The portable source-root contains17 unchanged independent source/contract files totaling655014 bytes. `python3 verify_oracle.py --portable` rederives expected without the historical workspace or SDK. `--root /path/to/full/workspace` additionally validates the full287 static/API dependencies. Exact actual comparison uses separate --actual-source and --actual-instrumentation arguments. Fixtures-only comparison remains available, but does not regenerate source expected. Every local file except post-freeze verification logs is authenticated by FREEZE.json; each gzip is below1MiB.

Freeze-stage source review corrected two read-tape positions BEFORE any new actual was available: slot0 already reads the global-function GOT before builder dispatch, so the command probe must override its second occurrence, and second-recipient owner-change rejection its fourth occurrence. Hand-specified checks now demand one already-successful send for the owner-change prefix. The unsupported false-kind case is named false_kind, rather than treating that source leaf alone as proof of an entire player-object identity. No candidate/actual-driven oracle repair occurred.

Remaining boundaries: sender transport/socket/client, original mutable global/table construction lifetime, arbitrary nonnull modifier dispatch, native generic player virtual dispatch, upstream cadence, Host/NEW32/36 and GS-to-client translation. No fairness/retry is invented. No SDK, Git, Library or source project write occurred in this work. Any integration implementation PASS must come from the independent worker after this freeze and must retain exact source/API assembly identity and semantic negative checks.

Deliverables: CONTRACT.md, FORMAT.md, integration_spec.py, separate input/expected gzip pairs, CASE_INDEX.json, SOURCE_IDENTITY.json, SOURCE_CROSSCHECK.json, SCOPE_GOLDENS.json, COMPARATOR_SELFTEST.json, PORTABLE_SOURCES.json, source-root, and fail-closed verify_oracle.py. Root owns the review/implementation run gate and subsequent results.
