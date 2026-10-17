using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.Actors;
namespace Jianxia2.Server.GS.WalkStep;

public sealed record SourcePlayerKind5Inspection(object NpcLifetime,object PlayerLifetime,object FifoLifetime,
    uint NpcUid,uint PlayerUid,int NpcIndex,int PlayerIndex,int PairedNpcIndex,ulong PairedNpcAddress,ulong OwnedNpcAddress,
    int NativeKind,uint NativeFlags,bool CampIsKnownNull,bool SameFifo,bool SameNpcPool,bool SamePlayerPool,bool Published);

public sealed partial class NewMobileRuntimeRegistry
{
    /// <summary>Independent unpublished creation projection. The private owned registry
    /// and handle are never exported, so existing business APIs cannot consume this object.
    /// Position/resources remain NEW finite inputs; original AddPlayer is not fully restored.</summary>
    public static SourcePlayerKind5Projection NewCreateUnpublishedSourcePlayerKind5(MetricNavigation navigation,
        NewMobileAdmissionInput input,MetricPoint position,MetricFacing facing,NewMobileResourceState resources)
    {
        ArgumentNullException.ThrowIfNull(navigation);ArgumentNullException.ThrowIfNull(input);ArgumentNullException.ThrowIfNull(resources);
        if(!uint.TryParse(input.CharacterId,System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out var character) ||
            character==0 || character.ToString(System.Globalization.CultureInfo.InvariantCulture)!=input.CharacterId ||
            !MetricProjection.TryBusinessMirror(position,navigation.Map,out var mirror) || mirror.XQ16<65536 || mirror.YQ16<65536 ||
            mirror.XQ16>100000L*65536 || mirror.YQ16>100000L*65536 || mirror.XQ16!=input.XQ16 || mirror.YQ16!=input.YQ16 ||
            resources.Hp!=input.Hp || resources.MaxHp!=input.MaxHp)
            throw new ArgumentException("Source-kind5 construction requires canonical bounded existing metric inputs.");
        var registry=new NewMobileRuntimeRegistry(navigation,NewMobileAdmissionMode.MetricV1);
        try
        {
            var handle=registry.PrepareCore(input,position,facing,resources,1,sourceKind5:true);
            return new(registry,handle);
        }
        catch{registry.Dispose();throw;}
    }
    public sealed class SourcePlayerKind5Projection : IDisposable
    {
        private readonly NewMobileRuntimeRegistry registry;
        private readonly NewMobileRuntimeHandle handle;
        private bool ended;
        internal SourcePlayerKind5Projection(NewMobileRuntimeRegistry registry,NewMobileRuntimeHandle handle)
        {this.registry=registry;this.handle=handle;}
        private Entry Exact()
        {
            if(ended)throw new ObjectDisposedException(nameof(SourcePlayerKind5Projection));
            var e=registry.Resolve(handle,false);
            if(!e.SourceKind5 || e.Published || !e.Root.NewHasSourceKind5Player(e.Player) || e.Player.ConnectionRegistration is not null ||
                e.Player.Read(8,4)!=e.Root.CurrentIdentityAt08 || e.Player.Read(0x178,4)!=(uint)e.NpcPoolIndex || e.Player.Read(0x180,8)!=e.Topology)
                throw new InvalidOperationException("Exact unpublished source-kind5 Player/NPC pair required.");
            return e;
        }
        public SourcePlayerKind5Inspection Inspect()
        {
            lock(registry.gate)
            {
                var e=Exact();var r=e.Authority.NewReadNativeKindAndCamp();
                if(r.Kind!=5)throw new InvalidOperationException("Source-created kind5 changed.");
                return new(e.Root,e.Player,e.FifoIdentityToken,e.Root.CurrentIdentityAt08,checked((uint)e.Player.Read(8,4)),
                    e.NpcPoolIndex,e.PlayerPoolIndex,checked((int)e.Player.Read(0x178,4)),e.Player.Read(0x180,8),e.Topology,
                    r.Kind.Value,e.Root.ReadKnownDword(0x138),r.CampIsNull==true,e.Authority.NewOwnsMobileFifo(e.Root,e.Root.NewMobileQueueIdentity),
                    ReferenceEquals(registry.playerPoolState!.AvatarNpcs.Resolve(e.NpcPoolIndex),e.Root),ReferenceEquals(registry.players[e.PlayerPoolIndex],e.Player),e.Published);
            }
        }
        public NativeNullCampRelationResult ReadRelationFromOriginalTable5(NewOrdinaryNpcRuntime source)
        {
            ArgumentNullException.ThrowIfNull(source);
            // Source runtime gate -> this private target registry gate. No inverse path
            // exists: the target projection exports neither registry nor handle.
            return source.NewReadTable5RelationTo(s=>
            {
                lock(registry.gate){var e=Exact();return Recovered_NullCampTable5ToPlayer.Read(s,e.Authority.NewReadNativeKindAndCamp());}
            });
        }
        public void Dispose()
        {lock(registry.gate){if(ended)return;registry.Dispose();ended=true;}}
    }
}
