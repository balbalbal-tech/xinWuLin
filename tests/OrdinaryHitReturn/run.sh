set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/OrdinaryHitReturn/tmp"
mkdir -p "$TMPDIR"
python tests/OrdinaryHitReturn/verify_inputs.py
flavors="baseline candidate"
if [ "${2:-}" = fixed03 ]; then
 export ORDINARY_HIT_RETURN_RUN=fixed03
 flavors="candidate"
fi
for flavor in $flavors; do
 dotnet build tests/OrdinaryHitReturn/Owner.csproj -c Release -m:1 -p:UseSharedCompilation=false -p:Flavor="$flavor" -p:BaseOutputPath="bin/$flavor/" -p:BaseIntermediateOutputPath="obj/$flavor/" --configfile tests/OrdinaryHitReturn/NuGet.Config -v:q
 dotnet "tests/OrdinaryHitReturn/bin/$flavor/Release/net8.0/Jianxia2.BusinessHost.Tests.dll" "$flavor"
done
python tests/OrdinaryHitReturn/verify_inputs.py
