using Jianxia2.Server.GS.CheckerRouting;
using Jianxia2.Server.GS.InplaceAttributeCallers;

namespace Jianxia2.Server.GS.Aoi34Fanout;

/// <summary>NEW managed normal-domain rejection. It is not a native GS return or rollback.</summary>
public sealed class New_Aoi34DomainException : InvalidOperationException
{
    public string Code { get; }
    public New_Aoi34DomainException(string code) : base(code) => Code = code;
}

/// <summary>
/// Source-derived 0x64844a / 0x6d1478 fanout, specialized to a constructed KNpc,
/// opcode 0x34 and constructor-owned default-null modifier binding. Native pointers
/// are opaque identities; only exact-width raw reads and a synchronous sender occur.
/// </summary>
/// <remarks>
/// NEW prerequisite: the caller attests that declaredGlobalFunctionIdentity owns the
/// table initialized by 0x6483e4. This read-only kernel cannot prove construction history.
/// The raw provider exposes its current bytes; each reached slot34 is read again.
/// Normal domain is stable readable source objects, serialized execution, no reentry,
/// alias/concurrent writes, and no sender mutation or retention of borrowed storage.
/// Nonzero methods, changed global-function identity and other opcodes are rejected;
/// already-issued synchronous sends remain issued. No arbitrary code pointer executes.
/// Source pool-null dereferences are NOT converted to skips: raw-read faults propagate.
/// </remarks>
public sealed class Recovered_Aoi34Fanout
{
    public const ulong GlobalVariableGot = 0x1e8e4c8;
    public const ulong GlobalFunctionGot = 0x1e8c9e8;
    public const ulong SubWorldSetGot = 0x1e8df68;
    public const ulong ConstructedNpcKindTarget = 0x5d74e8;
    public const ulong ModifierTableOffset = 0x2950;
    public const ulong Modifier34MethodOffset = ModifierTableOffset + 0x340;
    private readonly IRecovered_CheckerRawMemory memory;
    private readonly IExternal_CheckerRoutingBoundaries sender;
    private readonly ulong declaredGlobalFunctionIdentity;

    public Recovered_Aoi34Fanout(IRecovered_CheckerRawMemory memory,
        IExternal_CheckerRoutingBoundaries sender, ulong declaredGlobalFunctionIdentity)
    {
        this.memory = memory ?? throw new ArgumentNullException(nameof(memory));
        this.sender = sender ?? throw new ArgumentNullException(nameof(sender));
        if (declaredGlobalFunctionIdentity == 0)
            throw new New_Aoi34DomainException("NEW_CONSTRUCTOR_OWNER_REQUIRED");
        this.declaredGlobalFunctionIdentity = declaredGlobalFunctionIdentity;
    }

    // Nullable-array entrance preserves distinct source-null and packet-null checks.
    // A present zero-byte array is NOT treated as native NULL.
    public void Recovered_FanoutConstructedNpc64844a(ulong unusedNetCommandIdentity,
        ulong sourceNpc, byte[]? packet, int length, int budget)
    {
        if (sourceNpc == 0) return;                       // 0x648466
        if (packet is null) return;                     // 0x648471
        Recovered_FanoutConstructedNpc64844a(unusedNetCommandIdentity, sourceNpc,
            packet.AsSpan(), length, budget);
    }

    // Span entrance is a non-null borrowed buffer, intended for the routing boundary.
    // The native this argument is saved but unused; it does not select the modifier.
    public void Recovered_FanoutConstructedNpc64844a(ulong unusedNetCommandIdentity,
        ulong sourceNpc, Span<byte> packet, int length, int budget)
    {
        if (sourceNpc == 0) return;
        if (packet.IsEmpty) throw new New_Aoi34DomainException("NEW_EMPTY_PRESENT_PACKET");
        New_Require34(packet);

        // Native virtual int (*)(sourceObject), loaded through vptr+0x10 at 0x648499.
        // Only the proven constructed-KNpc target 0x5d74e8 is recovered (returns 1).
        // No generic sourceObject vptr+8 / player->NPC resolution branch is claimed.
        ulong vptr = memory.Read64(sourceNpc);
        ulong kindTarget = memory.Read64(New_Address(vptr, 0x10));
        if (kindTarget != ConstructedNpcKindTarget)
            throw new New_Aoi34DomainException("NEW_UNSUPPORTED_SOURCE_VIRTUAL_TARGET");
        int world = unchecked((int)memory.Read32(New_Address(sourceNpc, 0x74)));
        int regionIndex = unchecked((int)memory.Read32(New_Address(sourceNpc, 0x7c)));
        if (regionIndex < 0) return;

        ulong subWorldSet = memory.Read64(SubWorldSetGot);
        ulong subWorldArray = memory.Read64(subWorldSet);
        ulong subWorld = New_IndexedAddress(subWorldArray, world, 0xc70);
        int remaining = budget;
        ulong regions = memory.Read64(New_Address(subWorld, 0x18));
        Recovered_Region6d1478(New_IndexedAddress(regions, regionIndex, 0x1f88),
            sourceNpc, packet, length, ref remaining);

        for (int k = 0; k < 8; ++k)
        {
            // 0x648593: always reload region array, even when remaining <= 0.
            ulong firstRegions = memory.Read64(New_Address(subWorld, 0x18));
            ulong current = New_IndexedAddress(firstRegions, regionIndex, 0x1f88);
            ulong neighborOffset = checked(0x128UL + (ulong)k * 4);
            int neighbor = unchecked((int)memory.Read32(New_Address(current, neighborOffset)));
            if (neighbor < 0) continue;
            // Source reloads region array twice and neighbor once before target arithmetic.
            ulong targetRegions = memory.Read64(New_Address(subWorld, 0x18));
            ulong rereadRegions = memory.Read64(New_Address(subWorld, 0x18));
            ulong rereadCurrent = New_IndexedAddress(rereadRegions, regionIndex, 0x1f88);
            int rereadNeighbor = unchecked((int)memory.Read32(New_Address(rereadCurrent, neighborOffset)));
            Recovered_Region6d1478(New_IndexedAddress(targetRegions, rereadNeighbor, 0x1f88),
                sourceNpc, packet, length, ref remaining);
        }
    }

    private void Recovered_Region6d1478(ulong region, ulong sourceNpc,
        Span<byte> packet, int length, ref int remaining)
    {
        ulong node = Recovered_Next4f230c(New_Address(region, 0xc8)); // Head4f23a8
        while (node != 0 && remaining > 0)
        {
            int index = unchecked((int)memory.Read32(New_Address(node, 0x18)));
            ulong global = memory.Read64(GlobalVariableGot);
            ulong playerPool = memory.Read64(New_Address(global, 0x12a9e0));
            ulong player = Recovered_PoolLeaf(playerPool, index);
            int npcIndex = unchecked((int)memory.Read32(New_Address(player, 0x178)));
            global = memory.Read64(GlobalVariableGot);
            ulong npcPool = memory.Read64(New_Address(global, 0x12a9e8));
            ulong receiverNpc = Recovered_PoolLeaf(npcPool, npcIndex);
            int link = unchecked((int)memory.Read32(New_Address(player, 0x2fc)));
            bool eligible = link >= 0 && (memory.Read32(New_Address(player, 0x8720c)) & 4) == 0;
            if (eligible || receiverNpc == sourceNpc)
            {
                New_Require34(packet); // source rereads BYTE[packet] for every eligible player
                ulong globalFunction = memory.Read64(GlobalFunctionGot);
                if (globalFunction != declaredGlobalFunctionIdentity)
                    throw new New_Aoi34DomainException("NEW_CONSTRUCTOR_OWNER_CHANGED");
                // 0x6503aa: only FIRST QWORD; zero returns without reading adjustment.
                ulong method = memory.Read64(New_Address(globalFunction, Modifier34MethodOffset));
                if (method != 0) throw new New_Aoi34DomainException("NEW_NON_NULL_MODIFIER34");
                global = memory.Read64(GlobalVariableGot);
                ulong capturedSender = memory.Read64(New_Address(global, 0x130b20));
                int sendLink = unchecked((int)memory.Read32(New_Address(player, 0x2fc)));
                _ = sender.DirectSender130b20(capturedSender, sendLink, packet, length);
            }
            --remaining;
            node = Recovered_Next4f230c(node); // reached even when decrement exhausted budget
        }

        node = Recovered_Next4f230c(New_Address(region, 0xf8)); // always obtain second head
        while (node != 0 && remaining > 0)
        {
            int index = unchecked((int)memory.Read32(New_Address(node, 0x18)));
            ulong global = memory.Read64(GlobalVariableGot);
            ulong pool = memory.Read64(New_Address(global, 0x1307a8));
            ulong recipient = Recovered_PoolLeaf(pool, index);
            int link = unchecked((int)memory.Read32(New_Address(recipient, 0x150)));
            if (link >= 0 && memory.Read32(New_Address(recipient, 0x198)) != 0)
            {
                global = memory.Read64(GlobalVariableGot);
                ulong capturedSender = memory.Read64(New_Address(global, 0x130b20));
                int sendLink = unchecked((int)memory.Read32(New_Address(recipient, 0x150)));
                _ = sender.DirectSender130b20(capturedSender, sendLink, packet, length);
            }
            --remaining;
            node = Recovered_Next4f230c(node);
        }
    }

    private ulong Recovered_Next4f230c(ulong node)
    {
        if (memory.Read64(New_Address(node, 8)) == 0) return 0;
        ulong next = memory.Read64(New_Address(node, 8));
        if (memory.Read64(New_Address(next, 8)) == 0) return 0;
        return memory.Read64(New_Address(node, 8));
    }

    // 0x4d4f3c / 0x4bb42e / 0x4d53e0 have the same signed-index leaf body.
    private ulong Recovered_PoolLeaf(ulong pool, int index)
    {
        if (index < 0) return 0;
        int count = unchecked((int)memory.Read32(New_Address(pool, 8)));
        if (index >= count) return 0;
        ulong array = memory.Read64(pool);
        return memory.Read64(New_IndexedAddress(array, index, 8));
    }

    private static void New_Require34(ReadOnlySpan<byte> packet)
    {
        if (packet[0] != 0x34) throw new New_Aoi34DomainException("NEW_UNSUPPORTED_OPCODE");
    }
    private static ulong New_Address(ulong identity, ulong offset) => checked(identity + offset);
    private static ulong New_IndexedAddress(ulong identity, int index, ulong stride)
        => index < 0 ? checked(identity - checked((ulong)(-(long)index) * stride))
                     : checked(identity + checked((ulong)index * stride));
}

/// <summary>
/// NEW composition adapter: narrows the existing whole-AOI external boundary to this
/// isolated fanout kernel while forwarding direct sends to the same external provider.
/// No Host wiring, socket implementation or GS-to-client protocol bridge is supplied.
/// </summary>
public sealed class New_Aoi34RoutingAdapter : IExternal_CheckerRoutingBoundaries
{
    private readonly IExternal_CheckerRoutingBoundaries external;
    private readonly Recovered_Aoi34Fanout fanout;
    public New_Aoi34RoutingAdapter(IRecovered_CheckerRawMemory memory,
        IExternal_CheckerRoutingBoundaries external, ulong declaredGlobalFunctionIdentity)
    {
        this.external = external ?? throw new ArgumentNullException(nameof(external));
        fanout = new Recovered_Aoi34Fanout(memory, external, declaredGlobalFunctionIdentity);
    }
    public int DirectSender130b20(ulong capturedSenderIdentity, int signedLink,
        ReadOnlySpan<byte> packet, int length)
        => external.DirectSender130b20(capturedSenderIdentity, signedLink, packet, length);
    public void Aoi64844a(ulong netCommandIdentity, ulong npcIdentity,
        Span<byte> packet, int length, int budget)
        => fanout.Recovered_FanoutConstructedNpc64844a(netCommandIdentity, npcIdentity, packet, length, budget);
}
