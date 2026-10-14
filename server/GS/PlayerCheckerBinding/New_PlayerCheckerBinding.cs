using System.Buffers.Binary;
using Jianxia2.Server.GS.CacheReset;
using Jianxia2.Server.GS.CheckerComposition;
using Jianxia2.Server.GS.CheckerDrain;
using Jianxia2.Server.GS.CheckerRouting;
using Jianxia2.Server.GS.PlayerCheckerTail;
using Jianxia2.Server.GS.PlayerCallbackBinding;
using Jianxia2.Server.GS.PlayerPreCheckerSegments;
using Jianxia2.Server.GS.RelationVectorBinding;
using Jianxia2.Server.GS.Slot7RelationCaller;

namespace Jianxia2.Server.GS.PlayerCheckerBinding;

/// <summary>
/// NEW single-lifetime address/storage binding. Maps exactly P+5cf0 through
/// P+5eb0 to the same borrowed 448 bytes used by the unchanged checker composition.
/// Supply this object as the external store of New_PlayerSegmentMemory and as
/// New_PlayerLifetime's checker-call boundary. Construction only attaches the
/// already constructed data view and leaves this binding unqualified. The caller
/// must supply the reached 4dafa4 owner-reset event separately. No source scheduler,
/// source Player registration, inferred selection event or Host send occurs.
/// </summary>
/// <remarks>
/// The caller supplies an already qualified, initialized checker data view and
/// authoritative outside storage. This adapter creates no known-zero bytes and
/// does not turn the native method table into executable managed pointers. The
/// existing composition supplies its recovered default dispatch. Its exact
/// state/readability, stable normal-domain and no-alias-mutation preconditions
/// still apply. Source addresses are opaque labels; never derive them from a
/// character GUID or peer ID. Identity, overflow, cross-range and retirement
/// guards below are NEW managed policy, not native early-return behavior.
/// </remarks>
public sealed class New_PlayerCheckerBinding : IExternal_PlayerSegmentStorage,
    IExternal_PlayerBindingMemory, IRecovered_PlayerCheckerRawMemory, IExternal_PlayerCheckerCall
{
    public const int CheckerBytesLength = 448;
    private readonly Memory<byte> bytes;
    private readonly IExternal_PlayerSegmentStorage outside;
    private readonly IExternal_PlayerBindingMemory outside64;
    private readonly Recovered_CheckerComposition checker;
    private readonly ulong end;
    private bool running, retired, ownerResetApplied;

    public object PlayerLifetime { get; }
    public ulong PlayerAddress { get; }
    public ulong CheckerAddress { get; }
    public ulong CheckerGeneration { get; }
    public bool IsRetired => retired;
    public bool HasAppliedOwnerReset => ownerResetApplied;
    // Observes only the last normal return. It is not an ACK or current success flag.
    public CheckerTickOutcome? LastNormalOutcome { get; private set; }

    public New_PlayerCheckerBinding(object playerLifetime, ulong playerAddress,
        Memory<byte> qualifiedChecker448, ulong checkerGeneration,
        IExternal_PlayerSegmentStorage authoritativeOutsideStorage,
        New_RelationArena arena, IExternal_CheckerRoutingBoundaries routing,
        Recovered_RecordStore records, Recovered_RelationState relation,
        ReportCheckerExcessPending diagnostic, INew_Slot7Observer? observer = null)
    {
        ArgumentNullException.ThrowIfNull(playerLifetime);
        ArgumentNullException.ThrowIfNull(authoritativeOutsideStorage);
        if (playerAddress == 0) throw new ArgumentOutOfRangeException(nameof(playerAddress));
        if (qualifiedChecker448.Length != CheckerBytesLength)
            throw new ArgumentException("NEW binding requires the exact existing 448-byte view.", nameof(qualifiedChecker448));
        PlayerLifetime = playerLifetime;
        PlayerAddress = playerAddress;
        CheckerAddress = checked(playerAddress + Recovered_PlayerCheckerTail.CheckerOffset);
        end = checked(CheckerAddress + CheckerBytesLength);
        bytes = qualifiedChecker448;
        outside = authoritativeOutsideStorage;
        outside64 = authoritativeOutsideStorage as IExternal_PlayerBindingMemory
            ?? throw new ArgumentException("NEW same authoritative store must supply the existing Write64 interface.", nameof(authoritativeOutsideStorage));
        CheckerGeneration = checkerGeneration;
        ulong existingOwner = BinaryPrimitives.ReadUInt64LittleEndian(bytes.Span[0x1a0..]);
        if (existingOwner != 0 && existingOwner != PlayerAddress)
            throw new InvalidOperationException("NEW constructed/reused checker belongs to a different Player address.");
        checker = new(bytes, checkerGeneration, arena, this, routing, records,
            relation, diagnostic, observer);
    }

    /// <summary>Explicit reached call site 4dafa4 in 4dacd6: reset(C=P+5cf0,P).
    /// Reuses the existing complete recovered DATA reset on the same bytes:
    /// owner=P, slot=0, caches/count reset, active relation prefix emptied.
    /// This is not the whole Player initialization and is never inferred from
    /// login, selection, allocation or constructor completion. One application
    /// per NEW binding lifetime; reinitialization requires retirement/rebinding.</summary>
    public void ApplyReachedOwnerResetAt4dafa4()
    {
        RequireWritable();
        if (ownerResetApplied) throw new InvalidOperationException("NEW owner-reset event already consumed by this binding.");
        Recovered_CheckerDataReset.Recovered_ResetDataState(bytes.Span, PlayerAddress);
        ownerResetApplied = true;
    }

    /// <summary>Only the reached source call's exact member address is admitted.
    /// Source negative-link/missing-NPC exits and all slot/drain behavior stay inside
    /// the unchanged composition. This method cannot qualify the preceding Player path.</summary>
    public void CallChecker52f74e(ulong checkerAddress)
    {
        RequireLive();
        if (running) throw new InvalidOperationException("NEW checker reentry is forbidden.");
        if (checkerAddress != CheckerAddress)
            throw new InvalidOperationException("NEW reached checker address belongs to a different Player/member.");
        if (!ownerResetApplied)
            throw new InvalidOperationException("NEW reached Player owner-reset event is required before checker calls.");
        RequireBoundOwner();
        running = true;
        try { LastNormalOutcome = checker.RunOnce(); }
        finally { running = false; } // Releases only the NEW call guard; no source state cleanup.
    }

    /// <summary>Revoke this managed binding before the owner's pool/address is reused.
    /// Idempotent; does not clear, reset or dispose native/checker/relation bytes.
    /// A replacement lifetime must receive a new binding, even at the same address.</summary>
    public void Retire()
    {
        if (running) throw new InvalidOperationException("NEW cannot retire during an active checker call.");
        retired = true;
    }

    public byte Read8(ulong address)
        => Offset(address, 1) is int at ? bytes.Span[at] : outside.Read8(address);
    public ushort Read16(ulong address)
        => Offset(address, 2) is int at ? BinaryPrimitives.ReadUInt16LittleEndian(bytes.Span[at..]) : outside.Read16(address);
    public uint Read32(ulong address)
        => Offset(address, 4) is int at ? BinaryPrimitives.ReadUInt32LittleEndian(bytes.Span[at..]) : outside.Read32(address);
    public ulong Read64(ulong address)
        => Offset(address, 8) is int at ? BinaryPrimitives.ReadUInt64LittleEndian(bytes.Span[at..]) : outside.Read64(address);
    public void Write8(ulong address, byte value)
    {
        RequireWritable();
        if (Offset(address, 1) is int at) bytes.Span[at] = value;
        else outside.Write8(address, value);
    }
    public void Write32(ulong address, uint value)
    {
        RequireWritable();
        if (Offset(address, 4) is int at) BinaryPrimitives.WriteUInt32LittleEndian(bytes.Span[at..], value);
        else outside.Write32(address, value);
    }
    public void Write64(ulong address, ulong value)
    {
        RequireWritable();
        if (Offset(address, 8) is int at) BinaryPrimitives.WriteUInt64LittleEndian(bytes.Span[at..], value);
        else outside64.Write64(address, value);
    }
    private int? Offset(ulong address, int width)
    {
        RequireLive();
        ulong accessEnd = checked(address + (ulong)width);
        if (address >= CheckerAddress && accessEnd <= end) return checked((int)(address - CheckerAddress));
        if (address < end && CheckerAddress < accessEnd)
            throw new InvalidOperationException("NEW access crosses the canonical checker range.");
        return null;
    }
    private void RequireBoundOwner()
    {
        if (BinaryPrimitives.ReadUInt64LittleEndian(bytes.Span[0x1a0..]) != PlayerAddress)
            throw new InvalidOperationException("NEW checker owner word must identify this exact bound Player.");
    }
    private void RequireLive()
    {
        if (retired) throw new InvalidOperationException("NEW checker binding is retired.");
    }
    private void RequireWritable()
    {
        RequireLive();
        if (running) throw new InvalidOperationException("NEW raw alias writes during a checker call are forbidden.");
    }
}
