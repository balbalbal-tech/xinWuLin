# Single-source common gate fixture

Links BlueCastStyleGate.cs only. No other reached helpers or frozen projects are called. Retain at least2GiB free and use unchanged component guard:

    source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
    flock /workspace/scratch/82170c2f696a/recovery-2350/runtime.lock python tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log docs/blue-cast-style-gate-execution-20261108/test.txt -- dotnet run --project tests/BlueCastStyleGate/BlueCastStyleGate.csproj -c Release -p:UseSharedCompilation=false -p:BuildInParallel=false
