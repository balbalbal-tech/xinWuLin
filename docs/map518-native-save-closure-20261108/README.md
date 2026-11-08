# Actual native persistence and travel source closure

Depends on `7a4796399cac796422793367842651ec1e469519` and the prior explicit-source startup chain. No default availability changes or map activation.

The focused component now compiles the actual production `New_ConfiguredWorldCatalog.cs`, `New_ConfiguredWorldSave.cs`, and `New_ConfiguredWorldTravel.cs` in the same assembly. Their constructors and parameters therefore use the same catalog type, rather than passing a lookalike type to the old Host binary. The unchanged production implementations are not copied or rewritten for the test.

A fresh owned temporary store on ready map1 exercises actual credential generation/authorization, wrong credential rejection, native commit, cold reload with the explicit-source identity and preserved credential, and legacy catalog identity rejection without rewriting marker/state/token files. No generated credential or save data is printed or committed. All temporary files are removed after the probe; no user account or existing player save is touched.

The actual store rejects a commit into disabled518 and preserves state bytes. The actual travel constructor and proposal validator reject a clearly test-only portal to518. That synthetic portal is a negative control, not recovered original entry data. Availability stays disabled; no original travel eligibility is inferred.

The existing real loopback identity-gate checks remain in the test. They still deliberately deny network entry and do not authenticate over TCP. The new authentication checks call the actual native store in-process, not a substitute permissive backend. Full Host authentication/session startup, client Main mounting, complete binary rebuild, and visual acceptance remain pending. This proves one necessary genuine source closure, not the whole runtime.

Result: 60 total checks (13 added native store/travel checks) passed, build 0 warnings / 0 errors. Unchanged guard: 4.77 seconds, group 396256 KiB / single 286016 KiB, no trigger. The fresh temporary store was disposed and deleted; no credentials or save contents are included in evidence.
