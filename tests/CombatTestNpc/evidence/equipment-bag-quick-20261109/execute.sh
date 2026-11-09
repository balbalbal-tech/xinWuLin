set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR=/workspace/scratch/82170c2f696a/equipment-bag-quick-validation-20261109/tmp
dotnet exec --depsfile /workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0/Jianxia2.BusinessHost.deps.json --runtimeconfig /workspace/scratch/82170c2f696a/equipment-bag-quick-validation-20261109/out/Jianxia2.BusinessHost.Tests.runtimeconfig.json /workspace/scratch/82170c2f696a/equipment-bag-quick-validation-20261109/out/Jianxia2.BusinessHost.Tests.dll /workspace/scratch/82170c2f696a/equipment-bag-quick-validation-20261109/report.json /workspace/scratch/82170c2f696a/equipment-bag-persistence-20261108 quick
