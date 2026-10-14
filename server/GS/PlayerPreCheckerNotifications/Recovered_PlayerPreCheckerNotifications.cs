using System.Buffers.Binary;
using Jianxia2.Server.GS.PlayerLifetime;
using Jianxia2.Server.GS.PlayerLocalQueueConsumer;
using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.PlayerPreCheckerSegments;
using Jianxia2.Server.GS.PlayerTaskSetter;

namespace Jianxia2.Server.GS.PlayerPreCheckerNotifications;

/// Two complete finite native-PC notification bodies. No transport, mobile opcode
/// translation, Player-field business names, scheduler, clock or Host integration.
/// Reads and callbacks are synchronous; packet borrows may not be retained.
/// Missing reads/targets throw. First observed sender zero is a source normal
/// skip; second zero still reaches Invoke and must not become an invented skip.
/// No retry, result bool, rollback or exception suppression. Checked opaque address
/// formation is a NEW managed limit; payload arithmetic is raw32/low8.
public sealed class Recovered_PlayerPreCheckerNotifications
{
    private readonly IExternal_PlayerCallbackMemory memory;
    private readonly IExternal_PlayerTaskNativeSender sender;
    public Recovered_PlayerPreCheckerNotifications(IExternal_PlayerCallbackMemory memory,
        IExternal_PlayerTaskNativeSender sender)
    {
        this.memory = memory ?? throw new ArgumentNullException(nameof(memory));
        this.sender = sender ?? throw new ArgumentNullException(nameof(sender));
    }
    private ulong ReadSender() => memory.Read64(checked(
        memory.Read64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot) + 0x130b20));

    // sourceThis is saved but unused inside the complete source body. Its caller
    // still performs the reached GF GOT/address preparation before this entry.
    public void Notify64f77a(ulong sourceThis, int capturedLink, int subtype, int capturedValue)
    {
        Span<byte> packet = stackalloc byte[6];
        packet[0] = 0x32;
        packet[1] = unchecked((byte)subtype);
        BinaryPrimitives.WriteInt32LittleEndian(packet[2..6], capturedValue);
        if (ReadSender() == 0) return;
        ulong capturedSender = ReadSender(); // fresh GOT and pointer, no second guard
        sender.Invoke(capturedSender, capturedLink, packet);
    }

    public void Status64926e(ulong sourceThis, ulong player)
    {
        Span<byte> packet = stackalloc byte[13];
        packet[0] = 0x8d;
        BinaryPrimitives.WriteUInt32LittleEndian(packet[1..5], memory.Read32(checked(player + 0x6838)));
        BinaryPrimitives.WriteUInt32LittleEndian(packet[5..9], memory.Read32(checked(player + 0x683c)));
        BinaryPrimitives.WriteUInt32LittleEndian(packet[9..13], memory.Read32(checked(player + 0x6840)));
        if (ReadSender() == 0) return; // payload reads have already occurred
        ulong capturedSender = ReadSender();
        int recipient = unchecked((int)memory.Read32(checked(player + 0x2fc))); // AFTER second sender
        sender.Invoke(capturedSender, recipient, packet);
    }
}

/// The three business bodies remain mandatory and synchronous. Normal return is
/// an actual supplied operation, never permission to skip an unknown body.
public interface IExternal_PlayerRemainingSegmentCalls
{
    void Call4e6e18(ulong player, long savedRegionTime);
    void Call4e6ea8(ulong player, long savedRegionTime);
    void Call4e6c82(ulong player);
}

/// NEW thin composition binding. The notification builders, real frozen segments,
/// task setter, queue, leaves and runtime helpers all use this exact memory object.
/// Existing segments still prepare fresh GF arguments and preserve four call sites.
/// The same mandatory native sender is shared by task0x50 and these PC32/8d bodies.
/// Date's three separate calls and all remaining lifecycle providers stay unchanged.
/// This class neither replaces nor relaxes the source runner or Lifetime gates.
public sealed class New_PlayerPreCheckerNotificationComposition
{
    public New_PlayerSegmentMemory Memory { get; }
    public Recovered_PlayerPreCheckerSegments Segments { get; }
    public New_PlayerPreCheckerNotificationComposition(New_PlayerSegmentMemory memory,
        IExternal_PlayerRemainingSegmentCalls remainingCalls, IExternal_PlayerSegmentDate date,
        IExternal_PlayerRemainingLifetime remainingLifetime,
        IExternal_PlayerTaskMissions missions, IExternal_PlayerTaskEvents events,
        IExternal_PlayerTaskDiagnostics diagnostics, IExternal_PlayerTaskNativeSender sender,
        IExternal_PlayerLocalQueueBoundaries queueBoundaries, New_PlayerQueueObjects objects,
        New_PlayerEventPayloads payloads, int newQueueIterationBudget)
    {
        Memory = memory ?? throw new ArgumentNullException(nameof(memory));
        ArgumentNullException.ThrowIfNull(remainingCalls);
        var notifications = new Recovered_PlayerPreCheckerNotifications(memory, sender);
        Segments = new(memory, new BoundCalls(notifications, remainingCalls), date, remainingLifetime,
            missions, events, diagnostics, sender, queueBoundaries, objects, payloads, newQueueIterationBudget);
    }
    private sealed class BoundCalls(Recovered_PlayerPreCheckerNotifications notifications,
        IExternal_PlayerRemainingSegmentCalls remaining) : IExternal_PlayerSegmentCalls
    {
        public void Call64f77a(ulong sourceThis, int link, int subtype, int value)
            => notifications.Notify64f77a(sourceThis, link, subtype, value);
        public void Call64926e(ulong sourceThis, ulong player)
            => notifications.Status64926e(sourceThis, player);
        public void Call4e6e18(ulong player, long savedRegionTime) => remaining.Call4e6e18(player, savedRegionTime);
        public void Call4e6ea8(ulong player, long savedRegionTime) => remaining.Call4e6ea8(player, savedRegionTime);
        public void Call4e6c82(ulong player) => remaining.Call4e6c82(player);
    }
}
