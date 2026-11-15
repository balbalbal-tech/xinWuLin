global using System;
global using System.IO;
global using System.Linq;
global using System.Collections.Generic;
// Exact source excerpt of AdventurePosition, not the player/root model.
using System.Text.Json.Serialization;
namespace Jianxia2.BusinessHost.Adventure
{

// NEW signed Q16.16 is the sole normal-player position authority. Actor integer
// coordinates are checked derived views, never a second independently writable position.
internal readonly record struct AdventurePosition(
    [property: JsonRequired] int Map, [property: JsonRequired] long XQ16, [property: JsonRequired] long YQ16)
{
    internal const long Scale = 65536;
    [JsonIgnore] public int ScriptX => ScriptCoordinate(XQ16);
    [JsonIgnore] public int ScriptY => ScriptCoordinate(YQ16);
    internal static int ScriptCoordinate(long value)
    {
        long result = value / Scale;
        if (value < 0 && value % Scale != 0) result--;
        return checked((int)result);
    }
}

}

namespace Jianxia2.BusinessHost.ActiveSkills
{
    // Only the unchanged legacy ledger policy identifier; no legacy policy emulator.
    internal static class OrdinaryGasRecoveryPolicy
    { internal const string Id="new-ordinary-post35-training-gas-recovery-v1"; }
}
