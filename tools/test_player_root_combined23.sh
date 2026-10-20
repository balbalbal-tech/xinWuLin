#!/usr/bin/env bash
set -euo pipefail
if [[ $# -ne 4 ]]; then
  echo "Usage: $0 CHECKOUT MEIHUA_PRIOR_GENERATED_SAVE YANGYAN_PRIOR_GENERATED_SAVE FRESH_EVIDENCE_DIR" >&2
  exit 2
fi
root="$(realpath "$1")"
meihua="$(realpath "$2")"
yangyan="$(realpath "$3")"
output="$(realpath -m "$4")"
[[ ! -e "$output" ]] || { echo "Fresh evidence directory required" >&2; exit 2; }
mkdir -p "$output"
dotnet="${DOTNET:-dotnet}"
host="$root/server-business/Online/bin/Debug/net8.0"
[[ -f "$host/Jianxia2.BusinessHost.dll" ]] || { echo "Build the production Host first" >&2; exit 2; }
sha256sum "$host/Jianxia2.BusinessHost.dll" "$host/Jianxia2.Shared.dll" > "$output/binaries-before.sha256"
sha256sum "$meihua" "$yangyan" > "$output/inputs-before.sha256"
for project in PlayerRootCombinedCatalog MeihuaRootPolicy AggregatedQiWholeStore AggregatedQiContract; do
  "$dotnet" build "$root/tests/$project/$project.csproj" -m:1 \
    -p:UseSharedCompilation=false -p:BuildProjectReferences=false \
    > "$output/$project-build.log" 2>&1
done
"$dotnet" "$root/tests/PlayerRootCombinedCatalog/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" \
  > "$output/combined-catalog.log" 2>&1
"$dotnet" "$root/tests/MeihuaRootPolicy/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$meihua" \
  > "$output/meihua-policy.log" 2>&1
"$dotnet" "$root/tests/AggregatedQiWholeStore/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" \
  "$root" "$yangyan" "$output/private-store-fixtures" > "$output/qi-store.log" 2>&1
"$dotnet" "$root/tests/AggregatedQiContract/bin/Debug/net8.0/AggregatedQiContract.dll" \
  > "$output/qi-contract.log" 2>&1
sha256sum -c "$output/binaries-before.sha256"
sha256sum -c "$output/inputs-before.sha256"
echo "Combined narrow checks complete. Keep generated private-store-fixtures out of deliverables."
