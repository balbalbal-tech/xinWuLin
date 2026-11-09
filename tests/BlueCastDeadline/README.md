# Narrow component fixture

This project links only BlueCastDeadline.cs and does not reference Host or Client. Follow the existing sibling component limit and shared runtime lock unchanged:

    source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
    flock /workspace/scratch/82170c2f696a/recovery-2350/runtime.lock python tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log docs/blue-cast-deadline-execution-20261108/test.log -- dotnet run --project tests/BlueCastDeadline/BlueCastDeadline.csproj -c Release -p:UseSharedCompilation=false -p:BuildInParallel=false

Retain at least2GiB free; no full Client/Host or enlarged closure is authorized by this fixture.
