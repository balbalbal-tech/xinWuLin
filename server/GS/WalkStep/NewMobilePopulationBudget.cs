namespace Jianxia2.Server.GS.WalkStep;

/// <summary>
/// NEW finite shared-pool admission accounting, not an original GS allocator or a
/// source-population activation capability. Source counts are creation-attempt
/// ceilings, not promised successful/live NPC counts. No extra spare slots exist.
/// </summary>
public sealed class NewMobilePopulationBudget
{
    public const int LegacyOrdinaryNpcLimit=33;
    public const int MaximumPlayers=2;
    public const int InvalidNpcSlots=1;
    public const int InvalidPlayerSlots=1;
    public const long LegacyMemoryBudgetBytes=64L*1024*1024;
    public const long MaximumMemoryBudgetBytes=512L*1024*1024;

    // Explicit NEW engineering allowances, NOT measured object sizes or an RSS cap.
    // NPC allowance includes the compact current/history payload, constructor
    // children, membership and finite authority; Player allowance is additional
    // to its avatar and includes its 0x92e90 byte/knownness backing and script menu.
    // Runtime/JIT/GC, map resources, network buffers and transient frame allocations
    // are outside this pool admission account and need separate deployment tests.
    public const long NpcAdmissionAllowanceBytes=1024L*1024;
    public const long PlayerAdmissionAllowanceBytes=2L*1024*1024;
    public const long PoolMetadataAllowanceBytes=4096;
    private const int ReferenceAllowanceBytes=8;

    public int SourceSpawnAttemptCapacity {get;}
    public int FixedNpcCapacity {get;}
    public int OrdinaryNpcCapacity {get;}
    public int PlayerCapacity {get;}
    public int AvatarNpcCapacity {get;}
    public int NpcSlotArrayLength {get;}
    public int PlayerSlotArrayLength {get;}
    public long MemoryBudgetBytes {get;}
    public long RequiredAdmissionBytes {get;}

    private NewMobilePopulationBudget(int sourceSpawnAttemptCapacity,int fixedNpcCapacity,int playerCapacity,long memoryBudgetBytes)
    {
        if(sourceSpawnAttemptCapacity<0)throw new ArgumentOutOfRangeException(nameof(sourceSpawnAttemptCapacity));
        if(fixedNpcCapacity<0)throw new ArgumentOutOfRangeException(nameof(fixedNpcCapacity));
        if(playerCapacity is <1 or >MaximumPlayers)throw new ArgumentOutOfRangeException(nameof(playerCapacity));
        if(memoryBudgetBytes is <1 or >MaximumMemoryBudgetBytes)throw new ArgumentOutOfRangeException(nameof(memoryBudgetBytes));
        // Validate every count and byte sum before any backing/reservation arrays
        // are allocated. A huge count cannot wrap into a small accepted budget.
        checked
        {
            OrdinaryNpcCapacity=sourceSpawnAttemptCapacity+fixedNpcCapacity;
            AvatarNpcCapacity=OrdinaryNpcCapacity+playerCapacity;
            NpcSlotArrayLength=AvatarNpcCapacity+InvalidNpcSlots;
            PlayerSlotArrayLength=playerCapacity+InvalidPlayerSlots;
            long referenceSlots=(long)NpcSlotArrayLength+3L*PlayerSlotArrayLength;
            RequiredAdmissionBytes=AvatarNpcCapacity*NpcAdmissionAllowanceBytes+
                playerCapacity*PlayerAdmissionAllowanceBytes+
                referenceSlots*ReferenceAllowanceBytes+PoolMetadataAllowanceBytes;
        }
        if(RequiredAdmissionBytes>memoryBudgetBytes)
            throw new ArgumentException("Population exceeds the explicit NEW pool admission memory budget.",nameof(memoryBudgetBytes));
        SourceSpawnAttemptCapacity=sourceSpawnAttemptCapacity;FixedNpcCapacity=fixedNpcCapacity;
        PlayerCapacity=playerCapacity;MemoryBudgetBytes=memoryBudgetBytes;
    }

    /// <summary>Opt-in capacity only. Does not load a catalog, create NPCs, or enable a map/profile.</summary>
    public static NewMobilePopulationBudget CreateExplicit(int sourceSpawnAttemptCapacity,int fixedNpcCapacity,
        int playerCapacity,long memoryBudgetBytes)=>new(sourceSpawnAttemptCapacity,fixedNpcCapacity,playerCapacity,memoryBudgetBytes);

    /// <summary>Preserves the existing public integer constructor's exact finite domain.</summary>
    public static NewMobilePopulationBudget Legacy(int playerCapacity=2,int ordinaryNpcCapacity=0)
    {
        // Preserve the legacy argument validation order and parameter names.
        if(playerCapacity is <1 or >MaximumPlayers)throw new ArgumentOutOfRangeException(nameof(playerCapacity));
        if(ordinaryNpcCapacity is <0 or >LegacyOrdinaryNpcLimit)throw new ArgumentOutOfRangeException(nameof(ordinaryNpcCapacity));
        return new(0,ordinaryNpcCapacity,playerCapacity,LegacyMemoryBudgetBytes);
    }
}
