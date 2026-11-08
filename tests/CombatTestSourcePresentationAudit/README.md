# Offline original equipment-presentation audit

This independent audit verifies the current C# presentation tables against the
repository's pinned original GS 5988037 sources. It neither runs original game
code nor claims runtime/UI coverage.

    python3 tests/CombatTestSourcePresentationAudit/verify.py . --output /tmp/inventory-audit.json
    python3 tests/CombatTestSourcePresentationAudit/test_audit.py

On 2026-11-08, the audit passed all 5 original-file byte counts, SHA256 and Git
blob identities, all 24 equipment base-attribute rows, and all 20 weapon
explanation rows. Each row checks the literal name, source tuple and exact
1-based source line. Weapon values derive from columns 9/10; armor values from
column 8; absent ring values remain absent rather than invented zeroes. Weapon
explanations are checked verbatim against column 20. The verifier also checks
slot mapping, source pins and duplicate tuples. `result.json` records the
individual rows and their pinned public source links.

Five verifier-control tests passed: pristine inputs plus deliberate changed
attribute, changed explanation, changed source bytes and removed-row fixtures.
The four corrupt fixtures must fail; they are temporary copies, never edits to
repository sources. The audit fails if the expected 24/20-row parsing coverage
changes, so a changed C# table syntax requires explicit verifier maintenance.

This is static provenance evidence, not C# compilation, Godot display, item
eligibility, combat calculation, save persistence or full-scene acceptance. No
runtime behavior or production file is changed. Existing resource-protection
limits remain untouched; no .NET/Godot process is launched by either script.
