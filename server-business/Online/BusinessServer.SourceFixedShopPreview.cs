using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;
using LegacyPacket=Jianxia2.Shared.Packet;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private sealed class FixedShopPreviewGrant(MobileSelection selection,SourceFixedShopPreviewCatalog catalog,
        SourceFixedShopPreviewScope scope,IEnumerable<string> origins,long sequence)
    {
        internal readonly MobileSelection Selection=selection;
        internal readonly SourceFixedShopPreviewCatalog Catalog=catalog;
        internal readonly SourceFixedShopPreviewScope Scope=scope;
        internal readonly HashSet<string> Origins=new(origins,StringComparer.Ordinal);
        internal long LastSequence=sequence;
        internal FixedShopPreviewMenu? Menu;
    }
    private sealed record FixedShopPreviewProof(MobilePlayerSenderLease Player,MobileSelection Selection,
        SourceFixedReceipt Receipt,object Creation,object Root,SourceFixedShopPreviewTarget Target);
    private sealed record FixedShopPreviewMenu(string Token,FixedShopPreviewProof Proof);
    private bool TryFixedShopScope(Peer peer,SourceFixedShopPreviewScope requested,out MobileSelection? scope)
    {
        scope=peer.MobileWorld;
        return scope is{Ready:true,SpeedReady:true,Runtime:{} runtime,PlayerConnection:{} lease,SourceRoster:{Committed:true}}&&
            _sourceWorldPopulation is{} population&&SourceScopeCurrent(peer,scope,scope.SourceRoster.Scope)&&!peer.IsClosing&&MobileAuthority(peer)&&
            TryValidateMobilePlayerSender(lease,out var sender)&&ReferenceEquals(sender,peer)&&scope.Registry.IsLive(runtime)&&
            peer.SourceFixedAccepted==population.Startup.FixedPublicContract?.Identity&&peer.SourceFixedAccepted is not null&&
            requested==new SourceFixedShopPreviewScope(population.WorldEpoch,peer.WholeSelectionEpoch,scope.Instance.Raw);
    }
    private FixedShopPreviewProof ResolveFixedShopTarget(Peer peer,FixedShopPreviewGrant grant,SourceFixedShopPreviewTarget target)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("fixed_shop_host_gate");
        if(!TryFixedShopScope(peer,grant.Scope,out var scope)||!ReferenceEquals(scope,grant.Selection)||
            !ReferenceEquals(_sourceWorldStartup?.ShopPreview,grant.Catalog)||!grant.Origins.Contains(target.OriginIdentitySha256))
            throw new InvalidOperationException("fixed_shop_scope");
        var entry=_mobileOrdinaryMaps?.FindSource(target.RuntimeUid)??throw new InvalidOperationException("fixed_shop_target");
        var receipt=_sourceWorldPopulation!.FindFixed(entry)??throw new InvalidOperationException("fixed_shop_membership");
        var admission=entry.Creature.SourceFixed??throw new InvalidOperationException("fixed_shop_origin");
        var state=entry.Creature.Capture();var root=entry.Creature.InspectFixedRuntime();var loc=root.PrivateShimLocation;
        if(admission.Plan.OriginIdentitySha256!=target.OriginIdentitySha256||entry.Creature.SourceGeneration!=target.Generation||
            receipt.Generation!=target.Generation||receipt.Instance!=scope!.Instance||receipt.WorldEpoch!=grant.Scope.WorldEpoch||
            !ReferenceEquals(receipt.Entry,entry)||!ReferenceEquals(receipt.Admission,admission)||
            !ReferenceEquals(receipt.Root,root.RootLifetime)||!ReferenceEquals(receipt.Fifo,root.FifoLifetime)||
            !ReferenceEquals(receipt.Creation,entry.CreationIdentity)||!ReferenceEquals(state.CreationIdentity,entry.CreationIdentity)||
            !ReferenceEquals(receipt.WorldOwner,entry.LoadedWorld)||entry.LoadedWorld is not{IsRetired:false} world||
            !ReferenceEquals(entry.PlayerRegistry,scope.Registry)||
            !scope.OrdinaryEntries.Contains(entry)||!scope.Knows(target.RuntimeUid,entry.CreationIdentity)||
            !root.PoolResolvesSame||!root.SameFifo||!root.AttributeOwnerIsSelf||root.PoolIndex!=receipt.PoolIndex||
            root.RuntimeUid!=target.RuntimeUid||state.Guid!=ObjGuid.Create(target.RuntimeUid,10)||state.Instance!=scope.Instance||
            !state.Live||state.IsDead||root.Hp<=0||state.Move.IsMoving||
            checked(loc.BaseX+(loc.OffsetX>>10))!=admission.Plan.Native.X||checked(loc.BaseY+(loc.OffsetY>>10))!=admission.Plan.Native.Y||
            loc.Direction!=0||world.Descriptor.MapId!=admission.Plan.Template.Map.SourceGsMapId||
            !world.Navigation.Contains(new(admission.Display.X,admission.Display.Z)))throw new InvalidOperationException("fixed_shop_target_changed");
        _sourceWorldPopulation.RequireFixedInteractionMembership(entry,receipt);
        var player=scope.Registry.CaptureMetric(scope.Runtime!);
        double dx=player.State.Position.X-state.Position.X,dz=player.State.Position.Z-state.Position.Z;
        if(player.Resources.Hp<=0||!scope.Registry.IsMetricSpatialTransferReady(scope.Runtime!)||
            !double.IsFinite(dx)||!double.IsFinite(dz)||dx*dx+dz*dz>4)throw new InvalidOperationException("fixed_shop_contact");
        return new(scope.PlayerConnection!,scope,receipt,entry.CreationIdentity,root.RootLifetime,target);
    }
    private static bool SameFixedShopOwner(FixedShopPreviewProof a,FixedShopPreviewProof b)=>
        ReferenceEquals(a.Player,b.Player)&&ReferenceEquals(a.Selection,b.Selection)&&ReferenceEquals(a.Receipt,b.Receipt)&&
        ReferenceEquals(a.Creation,b.Creation)&&ReferenceEquals(a.Root,b.Root)&&a.Target==b.Target;
    private bool HandleFixedShopPreview(Peer peer,LegacyPacket packet)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("fixed_shop_host_gate");
        try
        {
            if(packet.Opcode==SourceFixedShopPreviewWire.CapabilitiesRequest)
            {
                var r=SourceFixedShopPreviewWire.Decode<SourceFixedShopPreviewCapabilitiesRequest>(packet.Payload);
                SourceFixedShopPreviewCapability[] caps=[];string reason="unavailable";FixedShopPreviewGrant? candidate=null;bool replaceGrant=false;
                if(TryFixedShopScope(peer,r.Scope,out var selection)&&_sourceWorldStartup?.ShopPreview is{} catalog&&catalog.Identity==r.Identity)
                {
                    if(peer.FixedShopPreview is{} old&&ReferenceEquals(old.Selection,selection)&&r.Sequence<=old.LastSequence)reason="stale_request";
                    else
                    {
                        caps=catalog.PublicContract.Capabilities.Where(c=>selection!.OrdinaryEntries.Any(e=>
                            e.Creature.SourceFixed?.Plan.OriginIdentitySha256==c.OriginIdentitySha256&&_sourceWorldPopulation!.FindFixed(e) is not null)).ToArray();
                        reason=caps.Length==0?"no_capabilities":"";
                        candidate=caps.Length==0?null:new(selection!,catalog,r.Scope,caps.Select(c=>c.OriginIdentitySha256),r.Sequence);replaceGrant=true;
                    }
                }
                if(ReplyFixedShop(peer,SourceFixedShopPreviewWire.CapabilitiesResult,new SourceFixedShopPreviewCapabilitiesResult(r.Identity,r.Scope,r.Sequence,reason.Length==0,reason,caps))&&replaceGrant)
                    peer.FixedShopPreview=candidate; // Commit negotiation only after the reply is admitted to the existing outbound queue.
                return true;
            }
            if(packet.Opcode==SourceFixedShopPreviewWire.OpenOrPage)
            {
                var r=SourceFixedShopPreviewWire.Decode<SourceFixedShopPreviewRequest>(packet.Payload);
                HandleFixedShopPage(peer,r);return true;
            }
            if(packet.Opcode==SourceFixedShopPreviewWire.Close)
            {
                var r=SourceFixedShopPreviewWire.Decode<SourceFixedShopPreviewClose>(packet.Payload);
                HandleFixedShopClose(peer,r);return true;
            }
            return false;
        }
        catch(Exception error)when(error is InvalidDataException or InvalidOperationException or ArgumentException or OverflowException)
        {
            // Malformed requests have no trustworthy context to echo. Local announcement,
            // never legacy fixture routing or closing the whole connection.
            SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement("fixed_shop_preview_invalid_request"));return true;
        }
    }
    private bool TryFixedShopGrant(Peer peer,SourceFixedShopPreviewIdentity identity,SourceFixedShopPreviewScope scope,long sequence,out FixedShopPreviewGrant? grant)
    {
        grant=peer.FixedShopPreview;
        if(grant is null||identity!=grant.Catalog.Identity||scope!=grant.Scope||sequence<=grant.LastSequence||
            !TryFixedShopScope(peer,scope,out var selected)||!ReferenceEquals(selected,grant.Selection))return false;
        grant.LastSequence=sequence;return true;
    }
    private void HandleFixedShopPage(Peer peer,SourceFixedShopPreviewRequest r)
    {
        SourceFixedShopPreviewPage Refuse(string reason)=>new(r.Identity,r.Scope,r.Target,r.Sequence,"refused",reason,"",0,0,[]);
        if(!TryFixedShopGrant(peer,r.Identity,r.Scope,r.Sequence,out var grant)){ReplyFixedShop(peer,SourceFixedShopPreviewWire.PageResult,Refuse("not_negotiated_or_stale"));return;}
        try
        {
            var proof=ResolveFixedShopTarget(peer,grant!,r.Target);
            FixedShopPreviewMenu menu;
            if(r.MenuToken.Length==0)menu=new(Guid.NewGuid().ToString("N"),proof);
            else
            {
                menu=grant!.Menu??throw new InvalidOperationException("fixed_shop_menu_missing");
                if(menu.Token!=r.MenuToken||!SameFixedShopOwner(menu.Proof,proof))throw new InvalidOperationException("fixed_shop_menu_changed");
            }
            var all=grant!.Catalog.Offers(r.Target.OriginIdentitySha256);int pages=Math.Max(1,(all.Length+19)/20);
            if(r.PageIndex>=pages)throw new InvalidOperationException("fixed_shop_page_range");
            var reply=new SourceFixedShopPreviewPage(r.Identity,r.Scope,r.Target,r.Sequence,"open","",menu.Token,r.PageIndex,all.Length,all.Skip(r.PageIndex*20).Take(20).ToArray());
            if(ReplyFixedShop(peer,SourceFixedShopPreviewWire.PageResult,reply))grant.Menu=menu;
        }
        catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException)
        {
            // Retire only this exact current menu, never a newer target/menu after a late request.
            if(grant!.Menu is{} current&&current.Token==r.MenuToken&&current.Proof.Target==r.Target)grant.Menu=null;
            ReplyFixedShop(peer,SourceFixedShopPreviewWire.PageResult,Refuse("target_or_contact_unavailable"));
        }
    }
    private void HandleFixedShopClose(Peer peer,SourceFixedShopPreviewClose r)
    {
        bool closed=false;
        if(TryFixedShopGrant(peer,r.Identity,r.Scope,r.Sequence,out var grant))
        {
            try
            {
                var proof=ResolveFixedShopTarget(peer,grant!,r.Target);var menu=grant!.Menu;
                if(menu is not null&&menu.Token==r.MenuToken&&SameFixedShopOwner(menu.Proof,proof)){grant.Menu=null;closed=true;}
            }
            catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException){ }
        }
        ReplyFixedShop(peer,SourceFixedShopPreviewWire.PageResult,new SourceFixedShopPreviewPage(r.Identity,r.Scope,r.Target,r.Sequence,
            closed?"closed":"refused",closed?"":"menu_not_current","",0,0,[]));
    }
    private static bool ReplyFixedShop<T>(Peer peer,ushort opcode,T message)
        =>peer.EnqueueFixedShopPreview(FrameCodec.Encode(opcode,SourceFixedShopPreviewWire.Encode(message)));
    private sealed partial class Peer
    {
        internal FixedShopPreviewGrant? FixedShopPreview;
        private byte[]? fixedShopAuthorizedFrame;
        internal bool EnqueueFixedShopPreview(byte[] frame)
        {
            if(fixedShopAuthorizedFrame is not null)throw new InvalidOperationException("fixed_shop_nested_send");
            fixedShopAuthorizedFrame=frame;
            try{return Enqueue(frame);}finally{fixedShopAuthorizedFrame=null;}
        }
        private bool FixedShopPreviewFrameAuthorized(byte[] frame,ushort opcode)=>ReferenceEquals(frame,fixedShopAuthorizedFrame)&&
            MobileBootstrap&&opcode is SourceFixedShopPreviewWire.CapabilitiesResult or SourceFixedShopPreviewWire.PageResult;
    }
}
