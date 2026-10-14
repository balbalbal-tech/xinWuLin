using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;

namespace Jianxia2.Server.GS.WorldSetTime24;

/// Mandatory synchronous source time(NULL) call at 0x44b9d8.
/// Return the full signed 64-bit time_t, including a normal -1 result.
/// Provider exceptions stop the operation; they are never converted to -1 or a skip.
public interface IExternal_WorldSetTimeNull
{
    long CallTimeNull44b9d8();
}

/// Finite WorldSet block [0x6e8251, 0x6e8280), extracted from 0x6e7f4e.
/// The real WorldSet caller must supply this exact call point and live storage.
/// No scheduling, frame increment, whole WorldSet, localtime or Host integration.
/// Caller serialized; explicit provider effects are observed in source order.
/// Checked opaque address additions and mandatory argument checks are NEW limits.
public static class Recovered_WorldSetTime24
{
    /// Null means only that the captured frame's low four bits were nonzero.
    /// A present result is the original full 64-bit T, returned only after Write32
    /// completed normally. The caller may then continue at 0x6e8280 with that T.
    /// A later continuation failure cannot roll back the already performed store.
    public static long? SampleAt6e8251(
        IExternal_PlayerCallbackMemory memory, IExternal_WorldSetTimeNull time)
    {
        ArgumentNullException.ThrowIfNull(memory);
        ArgumentNullException.ThrowIfNull(time);

        ulong frameGlobal = memory.Read64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot);
        uint frame = memory.Read32(checked(frameGlobal + 0x1c));
        if ((frame & 15u) != 0) return null;

        long sampledTime = time.CallTimeNull44b9d8();
        ulong storeGlobal = memory.Read64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot);
        memory.Write32(checked(storeGlobal + 0x24), unchecked((uint)sampledTime));
        return sampledTime;
    }
}
