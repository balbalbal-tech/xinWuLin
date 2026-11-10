# Source this file from bash to use this isolated cloud toolchain.
CLOUD_TOOLCHAIN_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
export DOTNET_ROOT="$CLOUD_TOOLCHAIN_ROOT/dotnet"
export DOTNET_CLI_HOME="$CLOUD_TOOLCHAIN_ROOT/dotnet-home"
export XDG_CACHE_HOME="$CLOUD_TOOLCHAIN_ROOT/cache"
export GODOT_MONO="$CLOUD_TOOLCHAIN_ROOT/godot/Godot_v4.6.3-stable_mono_linux_x86_64/Godot_v4.6.3-stable_mono_linux.x86_64"
export PATH="$DOTNET_ROOT:$PATH"
# .NET 8.0.32+ needs a writable per-user runtime directory for named mutexes.
export XDG_RUNTIME_DIR="$CLOUD_TOOLCHAIN_ROOT/xdg-runtime"
export NUGET_HTTP_CACHE_PATH="$CLOUD_TOOLCHAIN_ROOT/nuget-http-cache"
export DOTNET_CLI_TELEMETRY_OPTOUT=1
