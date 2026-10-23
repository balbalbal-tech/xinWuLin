using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.Server.GS.Actors;

/// <summary>
/// NEW immutable native-only seed. The upstream source contract must validate the
/// complete source row/hash and provenance before constructing it. This scalar
/// carrier is not a catalog, visual descriptor, map admission or combat capability.
/// </summary>
public sealed class SourceStationaryNativeSeed
{
    public uint SourceTemplateLookupHash { get; }
    public ushort NativeTemplateInitialLevel { get; }
    public int InitialHp { get; }
    public int SourceKind { get; }
    public int HpRecoveryGate { get; }

    public SourceStationaryNativeSeed(uint sourceTemplateLookupHash,int nativeTemplateInitialLevel,
        int initialHp,int sourceKind,int hpRecoveryGate)
        :this(sourceTemplateLookupHash,nativeTemplateInitialLevel,initialHp,sourceKind,hpRecoveryGate,false) { }
    private SourceStationaryNativeSeed(uint sourceTemplateLookupHash,int nativeTemplateInitialLevel,
        int initialHp,int sourceKind,int hpRecoveryGate,bool fixedSourceDefaults)
    {
        if(sourceTemplateLookupHash==0)throw new ArgumentOutOfRangeException(nameof(sourceTemplateLookupHash));
        if(nativeTemplateInitialLevel<(fixedSourceDefaults?0:1)||nativeTemplateInitialLevel>ushort.MaxValue)throw new ArgumentOutOfRangeException(nameof(nativeTemplateInitialLevel));
        if(initialHp is <1 or >1_000_000)throw new ArgumentOutOfRangeException(nameof(initialHp));
        if(sourceKind!=0)throw new NotSupportedException("source_stationary_only_kind0");
        SourceTemplateLookupHash=sourceTemplateLookupHash;
        NativeTemplateInitialLevel=checked((ushort)nativeTemplateInitialLevel);
        InitialHp=initialHp;SourceKind=sourceKind;HpRecoveryGate=hpRecoveryGate;
    }
    /// <summary>Only a genuine resolved fixed admission can enter the source-default level0 domain.
    /// This is still stationary engine-kind0, no recovery/AI/combat, not original kind3/6 behavior.</summary>
    public static SourceStationaryNativeSeed FromFixedSourceDefaults(SourceFixedAdmission admission)
    {
        ArgumentNullException.ThrowIfNull(admission);
        var t=admission.Plan.Template;var p=admission.Policy;
        p.RequireResolvedFor(t);
        if(p.SelectedProfile!=NewFixedNoncombatPolicy.SourceDefaultsProfile||t.SourceKind is not (3 or 6)||
            p.ResolvedTemplateIdentitySha256!=t.IdentitySha256||!p.AcceptedSourceKinds.Contains(t.SourceKind.Value)||
            p.InternalKind!=0||p.InternalHpRecoveryGate!=0||
            p.HpSourceRule!=SourceFixedWire.HpDefaultRule(t.SourceHp)||p.LevelSourceRule!=SourceFixedWire.LevelDefaultRule(t.SourceLevel))
            throw new InvalidOperationException("fixed_source_defaults_seed_proof");
        return new(t.LookupHash,p.InternalLevel,p.InternalHp,0,0,true);
    }
}

public sealed partial class Recovered_NpcFreshConstruction
{
    private SourceStationaryNativeSeed? stationaryInitialization;
    // Separate from the old NEW fixture initializer. No display prototype is
    // accepted, and no old +14d0/1183 health or respawn guard is changed.
    internal void NewInitializeUnpublishedSourceStationary(SourceStationaryNativeSeed seed,
        int cellX,int cellY,int offsetX,int offsetY,sbyte direction,int privateWorldSlot,int privateRegionIndex)
    {
        ArgumentNullException.ThrowIfNull(seed);
        lock(NewSerialGate)
        {
            NewAssertUnclaimed();
            if(mobileInitialized || CurrentIdentityAt08==0 || CurrentIndexAt0c<=0 ||
                !ReferenceEquals(CurrentOwnerAt118,this) || CurrentFrameStampAt18e8!=0 || queue.OwnedRawQueue.Count!=0 ||
                privateWorldSlot<0 || privateRegionIndex<0 || cellX is <0 or >=16 || cellY is <0 or >=32 ||
                offsetX is <0 or >=32768 || offsetY is <0 or >=32768 || direction is <0 or >=64)
                throw new InvalidOperationException("source_stationary_requires_unused_bounded_fresh_root");
            foreach(var expected in attributeAfterReset.Recovered_CopyScalarObservations().Where(x=>x.Offset<0x7cc))
            {
                var actual=ReadCurrent(0x1c0+expected.Offset);
                if(!actual.IsKnown || actual.Value!=expected.Value || actual.ReferenceTag is not null)
                    throw new InvalidOperationException("source_stationary_attributes_not_actual_fresh_reset");
            }
            if(!IsKnownNull(0xc50) || ReadKnownDword(0x17b0)!=0 || ReadKnownDword(0x1448)!=0 ||
                ReadKnownDword(0x138)!=0 || ReadKnownDword(0x13c)!=0 || ReadKnownDword(0x140)!=0 || ReadKnownDword(0x15c)!=0)
                throw new InvalidOperationException("source_stationary_fresh_kind0_root_modified");
            currentReferences.EnsureCapacity(currentReferences.Count+1);
            void Scalar(int offset,int width,ulong value)
            {for(int i=0;i<width;i++)WriteCurrent(offset+i,new(offset+i,true,unchecked((byte)(value>>(8*i))),null,null));}
            void D(int offset,int value)=>Scalar(offset,4,unchecked((uint)value));
            Scalar(0x148,8,0x5bc85e);Scalar(0x158,1,0); // Explicit NEW stationary idle selection.
            D(0x18c4,0);D(0x18cc,0);D(0x133c,0);
            D(0x74,privateWorldSlot);D(0x7c,privateRegionIndex);D(0x80,cellX);D(0x84,cellY);
            D(0x8c,offsetX);D(0x90,offsetY);Scalar(0x94,1,(byte)direction);
            foreach(int start in new[]{0x12f0,0x1308,0x1320})for(int i=0;i<6;i++)D(start+4*i,0);
            Scalar(0x1380,4,seed.SourceTemplateLookupHash); // Original5ad46a template key.
            Scalar(0xd6,2,seed.NativeTemplateInitialLevel); // Original5ad5f0 WORD, col40.
            D(0x1808,seed.InitialHp); // Original5ad727 positive HP or 5ad77f nonpositive fallback1.
            D(0x1c4,seed.InitialHp);D(0x1c8,seed.InitialHp);
            D(0x14d0,seed.HpRecoveryGate); // Original5ad59c; col46/default1, NOT a model id.
            // HP writer side-effect attributes retain their actual fresh reset zero
            // values verified above. MP/third/other scalars are not source guesses.
            currentReferences[0xc50]=this;
            for(int i=0;i<8;i++)WriteCurrent(0xc50+i,new(0xc50+i,true,null,"npc",0));
            D(0x1220,2); // Explicit NEW no-drop closure; no death domain is bound.
            mobileInitialized=true;stationaryInitialization=seed;
        }
    }
}
