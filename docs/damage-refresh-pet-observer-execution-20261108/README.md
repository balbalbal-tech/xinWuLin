# Refresh event and pet observer reached execution

This component restores three complete original bodies, freshly compared against the fixed original ELF (623 bytes; SOURCE_PINS.json), without changing any frozen entry or installing a Host subscription.

- b101da rereads the low DWORD vector size before every iteration, reads the current handler and invokes it before incrementing the index. Appended handlers may execute during the same dispatch; removing entries may skip later handlers. No snapshot, deduplication or swallowed callback failure is introduced.
- b36710 checks owner-key existence before cursor range, scans exactly four eight-byte slots, reads a positive index twice, and advances the caller cursor. It does not read the stored NPC UID or count. Missing keys do not create rows in the component's explicit existing-owner view. Native operator[] allocation/race behavior remains outside this valid observed-owner domain.
- b2e9fe resolves the player once, rereads its UID for every enumeration and for each candidate identity comparison, resolves each NPC separately, and refreshes only kind 7 / matching EC. A changed player UID selects a different row without resetting the four-slot cursor. Missing NPCs and mismatches continue iteration.

The test executes 60a824 on the same explicitly observed pet attribute owner rather than replacing refresh with a counter. It also checks mutable vector length, cursor boundaries, skipped slots, missing players/NPCs, kind and owner mismatches, UID mutation between iterations, and the repeated slot read.

Validation: 14 checks, 3.01 seconds, exit 0, no warnings/errors or resource-guard trigger. Original timeout/RSS limits and shared runtime lock were retained.

The held player, rows and NPCs in tests are explicit managed observations, not recovered live pool objects. Native subscriber installation, map allocation, object lifetime, all other event types and recursive event termination remain unproven. Refresh callbacks are real dependencies: this component neither silently makes event 1 empty nor claims recursion is universally safe. Network delivery and full 695 damage execution are not established.
