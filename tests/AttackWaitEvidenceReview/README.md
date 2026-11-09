# Pure attack wait evidence review

Compiles the exact AttackWaitEvidence.cs used by NormalCareer3TaskWire against
an explicitly supplied matching Shared DLL. It does not open a Store, start
Host/TCP/Godot, create a character, or retry the bounded career3 run.

Synthetic DTOs exercise hit, miss, lethal/nonfixed damage, incomplete/mixed
pages, stale scope/version/checkpoint, wrong target and full snapshot hashing.
They prove only the test-side evidence predicate, not live task completion.

Build with /p:VerifiedSharedAssembly=<verified-formal-output>/Jianxia2.Shared.dll,
then run bin/Release/net8.0/AttackWaitEvidenceReview.dll under the existing
120s/1024MiB-total/768MiB-process guard, after coordinating the test window.
