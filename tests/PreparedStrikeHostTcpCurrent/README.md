# Current-source prepared-strike Host/TCP regression

This standalone loopback test builds the current `Jianxia2.BusinessHost` and
uses its real character-directory lobby, selected gameplay session, TCP frame
codec, roster acknowledgements, ordinary combat retaliation, and
prepared-strike route. It creates only fresh test roots under a caller-supplied
directory. The feature is explicitly enabled only on the test Host; normal
launch defaults are unchanged.

It checks that the server-off gate rejects `Open`, then checks on the enabled
test Host that a real map-3 prototype-1183 monster, given retaliation by an
actual TCP hit, moves during a pending preparation on a different target and
leaves that preparation in `Preparing`, while a real target prototype-1183
pose update cancels with `Cancelled:target_pose`. The
unrelated-movement check sends an explicit cancel before settlement, so it
does not execute a prepared attack. The target-movement check relies on the
server-produced retaliation chase and does not edit saved poses.

Run from the repository root with .NET 8:

```sh
DOTNET_ROOT=/workspace/.dotnet DOTNET_CLI_HOME=/workspace/.dotnet-home \
XDG_RUNTIME_DIR=/workspace/.dotnet-runtime NUGET_PACKAGES=/workspace/.nuget \
/workspace/.dotnet/dotnet restore tests/PreparedStrikeHostTcpCurrent/PreparedStrikeHostTcpCurrent.csproj --disable-parallel

DOTNET_ROOT=/workspace/.dotnet DOTNET_CLI_HOME=/workspace/.dotnet-home \
XDG_RUNTIME_DIR=/workspace/.dotnet-runtime NUGET_PACKAGES=/workspace/.nuget \
/workspace/.dotnet/dotnet build --no-restore tests/PreparedStrikeHostTcpCurrent/PreparedStrikeHostTcpCurrent.csproj -c Debug -m:1 --nologo

fixture=$(mktemp -d /tmp/prepared-strike-host-tcp.XXXXXX)
rmdir "$fixture"
DOTNET_ROOT=/workspace/.dotnet DOTNET_CLI_HOME=/workspace/.dotnet-home \
XDG_RUNTIME_DIR=/workspace/.dotnet-runtime NUGET_PACKAGES=/workspace/.nuget \
/workspace/.dotnet/dotnet tests/PreparedStrikeHostTcpCurrent/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll "$fixture"
```

This is a bounded Host/TCP regression, not native-client or in-game acceptance,
and not evidence that the feature is ready for ordinary users.
