# Narrow window fixture

Only BlueCastWindow.cs and BlueCastDeadline.cs are linked. Preserve the sibling component guard and shared lock, at least2GiB free, no enlarged Host/Client closure:

    source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
    flock /workspace/scratch/82170c2f696a/recovery-2350/runtime.lock python tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log docs/blue-cast-window-execution-20261108/test.txt -- dotnet run --project tests/BlueCastWindow/BlueCastWindow.csproj -c Release -p:UseSharedCompilation=false -p:BuildInParallel=false
