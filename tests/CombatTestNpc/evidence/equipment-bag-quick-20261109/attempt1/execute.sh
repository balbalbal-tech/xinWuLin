set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR=/workspace/scratch/82170c2f696a/equipment-bag-quick-validation-20261109/tmp
dotnet restore /workspace/scratch/82170c2f696a/equipment-bag-quick-validation-20261109/Quick.csproj --configfile /workspace/scratch/82170c2f696a/equipment-bag-quick-validation-20261109/NuGet.Config --disable-parallel
dotnet build /workspace/scratch/82170c2f696a/equipment-bag-quick-validation-20261109/Quick.csproj --no-restore -o /workspace/scratch/82170c2f696a/equipment-bag-quick-validation-20261109/out -p:UseSharedCompilation=false -p:BuildInParallel=false -m:1
dotnet /workspace/scratch/82170c2f696a/equipment-bag-quick-validation-20261109/out/Jianxia2.BusinessHost.Tests.dll /workspace/scratch/82170c2f696a/equipment-bag-quick-validation-20261109/report.json /workspace/scratch/82170c2f696a/equipment-bag-persistence-20261108 quick
