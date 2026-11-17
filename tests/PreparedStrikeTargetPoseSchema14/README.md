# Schema 14 prepared strike target-pose regression

This test uses the current `Jianxia2.BusinessHost` project and creates fresh
schema 14 stores under a caller-provided temporary directory. It does not use
the historical scratch clone, fixed DLL/PDB inputs, or edit any earlier source
locks.

The test covers two invariants:

- A request with a stale global pose revision is still rejected at admission.
  After admission, pose commits for another monster do not cancel the prepared
  target, and the pending preparation continues to block ordinary attacks.
- A prepared target pose change invalidates the captured watch permanently;
  changing the target back before advancing still cancels with
  `Cancelled:target_pose`.

The fixture explicitly opts into the existing v1 owner for its local test
session. It does not add a route, change defaults, run a game, or exercise the
full Host/TCP path.

From the repository root, with the .NET 8 SDK available:

```bash
DOTNET_ROOT=/workspace/.dotnet DOTNET_CLI_HOME=/workspace/.dotnet-home \
XDG_RUNTIME_DIR=/workspace/.dotnet-runtime NUGET_PACKAGES=/workspace/.nuget \
/workspace/.dotnet/dotnet restore tests/PreparedStrikeTargetPoseSchema14/PreparedStrikeTargetPoseSchema14.csproj --disable-parallel

DOTNET_ROOT=/workspace/.dotnet DOTNET_CLI_HOME=/workspace/.dotnet-home \
XDG_RUNTIME_DIR=/workspace/.dotnet-runtime NUGET_PACKAGES=/workspace/.nuget \
/workspace/.dotnet/dotnet build --no-restore tests/PreparedStrikeTargetPoseSchema14/PreparedStrikeTargetPoseSchema14.csproj -c Debug -m:1 --nologo

fixture=$(mktemp -d /tmp/prepared-strike-schema14.XXXXXX)
DOTNET_ROOT=/workspace/.dotnet DOTNET_CLI_HOME=/workspace/.dotnet-home \
XDG_RUNTIME_DIR=/workspace/.dotnet-runtime NUGET_PACKAGES=/workspace/.nuget \
/workspace/.dotnet/dotnet tests/PreparedStrikeTargetPoseSchema14/bin/Debug/net8.0/PreparedStrikeTargetPoseSchema14.dll "$fixture"
rm -rf "$fixture"
```
