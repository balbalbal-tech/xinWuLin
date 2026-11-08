# Single-source alternate lookup fixture

The fixture links BlueAlternateDefinition.cs only. Keep at least2GiB free; reuse the established component guard without enlarging the closure:

    source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
    flock /workspace/scratch/82170c2f696a/recovery-2350/runtime.lock python tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log docs/blue-alternate-definition-execution-20261108/test.txt -- dotnet run --project tests/BlueAlternateDefinition/BlueAlternateDefinition.csproj -c Release -p:UseSharedCompilation=false -p:BuildInParallel=false
