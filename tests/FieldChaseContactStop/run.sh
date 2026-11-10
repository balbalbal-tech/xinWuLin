set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/FieldChaseContactStop/tmp"
mkdir -p "$TMPDIR"
python tests/FieldChaseContactStop/verify_inputs.py
for variant in baseline candidate; do
flag=false; if [ "$variant" = candidate ]; then flag=true; fi
dotnet build tests/FieldChaseContactStop/FieldChaseContactStop.csproj -c Release -m:1 -p:UseSharedCompilation=false -p:Candidate=$flag -p:BaseIntermediateOutputPath=obj/$variant/ -p:OutputPath=bin/$variant/ --configfile tests/FieldChaseContactStop/NuGet.Config -v:q
dotnet tests/FieldChaseContactStop/bin/$variant/Jianxia2.BusinessHost.Tests.dll
done
python tests/FieldChaseContactStop/verify_inputs.py
