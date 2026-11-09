set -e
[ "$(df -B1 --output=avail . | tail -1)" -ge 2415919104 ]
dotnet build tests/WindupPresentationIntegration/WindupPresentationIntegration.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/WindupPresentationIntegration/NuGet.Config -v:q
dotnet tests/WindupPresentationIntegration/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll enrage-config
