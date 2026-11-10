# State2 recovered component publication, not production owner integration

Minimal code landing: docs/reverse/gs-ai/escape-disengage-controls/DisengageState2.cs
(new, bytes identical to tested candidate). This is a durable recovered component
next to state1, NOT a server production gameplay implementation. No existing
production file is modified and no default Host integration is proposed.
Do not call this a production behavior release. Its existing namespace and
IActorImage contract belong to the static-recovery component family.

No change to old EscapeDisengageControl.cs or historical project/tests. The old
state1 project's explicit compile list will NOT include this new file. Consumers
must explicitly link the three-source closure: new component, existing
compiled-active-attack2/src/NativeBoundaries.cs and RecoveredAiCategoryLeaves.cs.
No duplication of stable arithmetic leaf. No new production project adapter.

Evidence: one actual isolated managed run, 5644 scripted callback assertions and
19 strict identity assertions, build 0 warnings/errors,3.01s. Exact five compiled
sources and two generated docs were validated against loaded PE/PDB. Candidate
component SHA256 05e43c188ec4803beadcf8abab1618d695cb8892fe5bcd57d7f445ea8d0b5b00.
Fixture test is not native binary execution or a player scenario. The frozen
local test target retains full logs/manifests/PEs; publish neither bin/obj/cache
nor private data. This note is the only proposed small textual evidence file.
