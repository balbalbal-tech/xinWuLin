set -e
[ "$(df -B1 --output=avail . | tail -1)" -ge 2415919104 ]
dotnet build tests/ActorViewThinBaseline/ActorViewThinBaseline.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/ActorViewThinBaseline/NuGet.Config -v:q
export XDG_DATA_HOME="$PWD/tests/ActorViewThinBaseline/user-data" XDG_CONFIG_HOME="$PWD/tests/ActorViewThinBaseline/user-config" XDG_CACHE_HOME="$PWD/tests/ActorViewThinBaseline/user-cache"
"$GODOT_MONO" --headless --path tests/ActorViewThinBaseline --quit-after 120
