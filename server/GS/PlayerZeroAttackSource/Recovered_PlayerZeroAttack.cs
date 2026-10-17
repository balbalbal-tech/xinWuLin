using GsFoundation.PlayerBaseAttributes;
using GsFoundation.EquipmentAttackSource;
using WeaponSource=GsFoundation.EquipmentAttackSource.EquipmentAttackSource;

namespace GsFoundation.PlayerZeroAttackSource;

/// <summary>Explicit, checked narrow source domain. Unknown is never assumed zero.</summary>
public sealed class ExplicitZeroAttackDomain
{
    // Original owner BYTE offsets, not attribute keys. Last three are sampler
    // keys B6/DB/D8 times4; 7A0 is old pet key1E8 times4.
    private static readonly int[] required=[0x88,0x8c,0x90,0x94,0x98,0x9c,0xa0,0xa4,
        0xdc,0xe0,0xe4,0xe8,0x148,0x154,0x198,0x224,0x28c,0x290,0x2ac,
        0x720,0x724,0x750,0x754,0x7a0,0x2d8,0x36c,0x360];
    public static ReadOnlySpan<int> RequiredOwnerByteOffsets=>required;
    private ExplicitZeroAttackDomain(){}
    public static ExplicitZeroAttackDomain Require(IReadOnlyDictionary<int,int> knownOwnerByteOffsets,
        bool slot12KnownEmpty)
    {
        ArgumentNullException.ThrowIfNull(knownOwnerByteOffsets);
        if(!slot12KnownEmpty)throw new InvalidDataException("original_zero_attack_pet_slot_unknown_or_present");
        foreach(int offset in required)
        {
            if(!knownOwnerByteOffsets.TryGetValue(offset,out int value))
                throw new InvalidDataException($"original_zero_attack_unknown_offset_{offset:x}");
            if(value!=0)throw new InvalidDataException($"original_zero_attack_nonzero_offset_{offset:x}");
        }
        return new();
    }
}

public readonly record struct OriginalPlayerAttackInput(int NpcKind15c,int NpcRouteD2,
    ProjectedFiveAttributes Attributes,EquippedWeapon Slot2,int WeaponSeries70);
public readonly record struct ZeroModifierDualSample(DualAttackSample Values,int ProbabilityLcgDraws);

/// <summary>Immutable output and exact slot2 snapshot; live owners must still reject stale snapshots.</summary>
public sealed class ProjectedPlayerAttack
{
    public AttackPair Physical {get;}
    public AttackPair Magic {get;}
    public int Series270 {get;}
    public int PhysicalBase {get;}
    public int MagicBase {get;}
    internal EquippedWeapon Slot2 {get;}
    internal ProjectedPlayerAttack(AttackPair physical,AttackPair magic,int series,
        int physicalBase,int magicBase,EquippedWeapon item)
    {Physical=physical;Magic=magic;Series270=series;PhysicalBase=physicalBase;MagicBase=magicBase;Slot2=item;}
}

/// <summary>Only original kind5/explicit-zero-modifiers/no-pet60877c domain, not full actor recomputation.</summary>
public static class PlayerZeroAttackSource
{
    // Original33 signed bytes at ELF VA1362060, read by4cd8f8.
    private static readonly sbyte[] routeProperty=[0,0,1,3,3,0,2,0,3,2,0,1,2,0,3,2,0,1,1,0,2,3,0,3,0,1,1,2,0,2,2,1,3];
    public static int ReadRouteProperty(int route)
    {
        if(route<0||route>=routeProperty.Length)throw new ArgumentOutOfRangeException(nameof(route),"original_loaded_route_domain");
        return routeProperty[route];
    }
    public static ProjectedPlayerAttack Project(OriginalPlayerAttackInput input,ExplicitZeroAttackDomain domain)
    {
        ArgumentNullException.ThrowIfNull(domain);
        if(input.NpcKind15c!=5)throw new InvalidDataException("original_player_kind5_required");
        int property=ReadRouteProperty(input.NpcRouteD2);
        var a=input.Attributes;
        // NEW bounded admission for this recovered zero-modifier slice, not a
        // claim about every arbitrary native-memory input. Source cap<=10000,
        // pinned loaded faction growth<=50; actual source prefix is upstream.
        foreach(int value in new[]{a.Strength18,a.Dexterity19,a.Energy20,a.Vitalty21,a.Observe22})
            if(value is <0 or >10050)throw new ArgumentOutOfRangeException(nameof(input),"projected_attribute_outside_zero_attack_domain");
        var item=input.Slot2;
        if(!item.PlayerResolved||item.EquipSlot2ItemIndex<0||
            (item.EquipSlot2ItemIndex==0&&item.ItemResolved)||
            (item.EquipSlot2ItemIndex>0&&!item.ItemResolved))
            throw new InvalidDataException("original_zero_attack_slot2_unknown_or_inconsistent");
        if(item.ItemResolved&&(item.Detail<0||item.Detail>255))
            throw new ArgumentOutOfRangeException(nameof(input),"original_item_detail_byte_required");
        WeaponContribution weapon=WeaponSource.ProjectWeaponContribution(item,default);
        int physicalBase=unchecked(a.Strength18*100)/100;
        // Source detail is consulted even if durability/active made contribution zero.
        if(item.ItemResolved&&item.Detail is 1 or 4)
            physicalBase=unchecked(physicalBase+a.Dexterity19)/2;
        if(property==0)physicalBase>>=1;
        int magicBase=unchecked(a.Energy20*100)/100;
        AttackPair Finish(AttackPair contribution,int baseValue)
        {
            int minimum=Math.Max(unchecked(unchecked(contribution.Minimum+baseValue)*100)/100,1);
            int maximum=Math.Max(unchecked(unchecked(contribution.Maximum+baseValue)*100)/100,1);
            return new(Math.Min(minimum,maximum),maximum);
        }
        return new(Finish(weapon.Physical,physicalBase),Finish(weapon.Magic,magicBase),
            weapon.Eligible?input.WeaponSeries70:0,physicalBase,magicBase,item);
    }
    /// <summary>
    /// Two original RNG domains: libc-rand-shaped nonnegative values versus
    /// bounded original-LCG results. Even zero probabilities consume two LCG(100)
    /// calls in mode0; they occur between actor and raw-weapon sampling.
    /// The caller owns/persists its streams; no global native seed is created here.
    /// </summary>
    public static ZeroModifierDualSample Sample(ProjectedPlayerAttack projected,ExplicitZeroAttackDomain domain,
        int damageType,int mode,Func<int> nextExternalRand,Func<uint,uint> nextProbabilityLcg)
    {
        ArgumentNullException.ThrowIfNull(projected);ArgumentNullException.ThrowIfNull(domain);
        ArgumentNullException.ThrowIfNull(nextProbabilityLcg);
        int draws=0;
        ResolvedAttackOverride ResolveZeroProbabilities()
        {
            for(int i=0;i<2;i++)
            {
                uint result=nextProbabilityLcg(100);
                if(result>=100)throw new InvalidDataException("original_probability_lcg_result_out_of_range");
                draws++;
            }
            return ResolvedAttackOverride.None;
        }
        var sample=WeaponSource.SampleAttackAndWeaponResolving(projected.Physical,projected.Magic,
            damageType,mode,ResolveZeroProbabilities,projected.Slot2,nextExternalRand);
        return new(sample,draws);
    }
}
