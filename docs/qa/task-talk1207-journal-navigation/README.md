# Allow accepted source1207 journal navigation

Dependency: task-guide-chain-cold-submission-20261108 atcd5f1d6da.

The normal Main source resolver already supports source1207 and pins verifier
entity100013422/spawn13422/prototype1004 with its exact source hash on map1.
The generic navigation predicate recognizes1207 as Talk but accidentally omitted
it from the Accepted/progress0 whitelist. This disabled the journal action for
an accepted career3 task even though1204 accepted and1207 AwaitingSubmit worked.
The previous predicate is retained in before-predicate.txt.

The production change adds1207 to that existing accepted whitelist and updates
the journal tooltip. It reuses the current normal NPC path; no new target,
capability, opcode, server admission, source row or task reward is introduced.
Navigation still requires an explicit click and fresh read, validates source and
owner/life scope, and stops at the NPC without opening/confirming dialogue or
submitting. Existing unknown-outcome and pending-action Main gates are unchanged.

Verification uses the actual navigation and journal state sources, canonical
source input, and the existing UI source-overlay compiler. It does not rebuild
the full client or execute Godot Main, native movement, Host/TCP, or the previously
protected career3 task flow. Live end-to-end navigation remains unverified.

Actual results:38 state-machine assertions pass (1.25s). Real navigation/journal
state source build3.02s and UI source-overlay build3.51s both report0 warnings and
0 errors. All use unchanged120s/1024MiB-total/768MiB-process guard; no failure or
retry. UI overlay compiles the changed actual view plus its real presentation
and selection helpers against the existing Release dependency assemblies; only
the expected CS0436 source/reference type conflict is suppressed by the existing
project configuration. Both changed production files are compiled, but neither
result is a new whole-client build or native UI runtime pass.
