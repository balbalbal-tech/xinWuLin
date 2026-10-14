using System.Buffers.Binary;
using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.PlayerTaskSetter;

namespace Jianxia2.Server.GS.WorldSetFrameNotifier;

/// Complete native 64e55c..64e5bb helper, not a scheduler or mobile adapter.
/// Mandatory synchronous reads and sender; unknown reads/targets throw.
/// Packet is borrowed only for Invoke. No retry, rollback or delivery result.
/// Checked opaque address arithmetic and constructor guards are NEW limits.
public sealed class Recovered_WorldSetFrameNotifier
{
    private readonly IExternal_PlayerCallbackMemory memory;
    private readonly IExternal_PlayerTaskNativeSender sender;

    public Recovered_WorldSetFrameNotifier(IExternal_PlayerCallbackMemory memory,
        IExternal_PlayerTaskNativeSender sender)
    {
        this.memory = memory ?? throw new ArgumentNullException(nameof(memory));
        this.sender = sender ?? throw new ArgumentNullException(nameof(sender));
    }

    private ulong ReadSender() => memory.Read64(checked(
        memory.Read64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot) + 0x130b20));

    /// Source saves this and caller frame, then never reads either saved value.
    /// Caller must still perform its own reached argument preparation in order.
    public void Notify64e55c(ulong sourceThis, int capturedLink, uint unusedCallerFrame)
    {
        Span<byte> packet = stackalloc byte[5];
        packet[0] = 0x60;
        ulong frameGlobal = memory.Read64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot);
        uint frame = memory.Read32(checked(frameGlobal + 0x1c));
        BinaryPrimitives.WriteUInt32LittleEndian(packet[1..5], frame);
        if (ReadSender() == 0) return;
        ulong capturedSender = ReadSender(); // fresh GOT and pointer; no second guard
        sender.Invoke(capturedSender, capturedLink, packet);
    }
}
