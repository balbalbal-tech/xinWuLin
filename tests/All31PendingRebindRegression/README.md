# Actual pending attack state and rebind composition

See ../../docs/all31-pending-rebind-regression-20261109/README.md for scope, synthetic
inputs, dependency pins,304 checks and explicit non-claims. Requires the verified
existing Client/Shared assembly directory and existing fixed registry file.

After coordinator grants the shared test slot, source the existing cloud toolchain
environment and use the unchanged shared runtime.lock +120s/1024MiB/768MiB bounded
runner. Keep the2.25GiB preflight and2GiB reserve, with<1MiB incremental output.

Restore this project's offline NuGet.Config; build with dotnet build --no-restore
-p:UseSharedCompilation=false -p:BuildInParallel=false -m:1. Then invoke dotnet directly
on bin/Debug/net8.0/Regression.dll, passing exactly the verified dependency directory
and real registry path. Do not pass build flags to the program through dotnet run.
No production objects are fabricated with reflection or uninitialized-object APIs.
The source component's own Bind, TryAttack, AcceptResult, AcceptHealth and Reset
validation paths are exercised. Existing source/data/DLLs remain read-only.
