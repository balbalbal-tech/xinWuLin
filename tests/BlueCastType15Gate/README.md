# Single-source type branch fixture

Links only BlueCastType15Gate.cs and pinned source-row observations. Keep at least2GiB free and retain the established guard:

    source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
    flock /workspace/scratch/82170c2f696a/recovery-2350/runtime.lock python tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log docs/blue-cast-type15-gate-execution-20261108/test.txt -- dotnet run --project tests/BlueCastType15Gate/BlueCastType15Gate.csproj -c Release -p:UseSharedCompilation=false -p:BuildInParallel=false
