using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;
using LegacyPacket=Jianxia2.Shared.Packet;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private sealed class FixedTextPreviewGrant(MobileSelection selection,SourceFixedTextPreviewCatalog catalog,
        SourceFixedTextPreviewScope scope,IEnumerable<string> origins,long sequence)
    {
        internal readonly MobileSelection Selection=selection;
        internal readonly SourceFixedTextPreviewCatalog Catalog=catalog;
        internal readonly SourceFixedTextPreviewScope Scope=scope;
        internal readonly HashSet<string> Origins=new(origins,StringComparer.Ordinal);
        internal long LastSequence=sequence;
        internal FixedTextPreviewMenu? Menu;
    }
    private sealed record FixedTextPreviewProof(MobilePlayerSenderLease Player,MobileSelection Selection,
        SourceFixedReceipt Receipt,object Creation,object Root,SourceFixedTextPreviewTarget Target);
    private sealed record FixedTextPreviewMenu(string Token,FixedTextPreviewProof Proof);
    private bool TryFixedTextScope(Peer peer,SourceFixedTextPreviewScope requested,out MobileSelection? scope)
    {
        scope=peer.MobileWorld;
        return scope is{Ready:true,SpeedReady:true,Runtime:{} runtime,PlayerConnection:{} lease,SourceRoster:{Committed:true}}&&
            _sourceWorldPopulation is{} population&&SourceScopeCurrent(peer,scope,scope.SourceRoster.Scope)&&!peer.IsClosing&&MobileAuthority(peer)&&
            TryValidateMobilePlayerSender(lease,out var sender)&&ReferenceEquals(sender,peer)&&scope.Registry.IsLive(runtime)&&
            peer.SourceFixedAccepted==population.Startup.FixedPublicContract?.Identity&&peer.SourceFixedAccepted is not null&&
            requested==new SourceFixedTextPreviewScope(population.WorldEpoch,peer.WholeSelectionEpoch,scope.Instance.Raw);
    }
    private FixedTextPreviewProof ResolveFixedTextTarget(Peer peer,FixedTextPreviewGrant grant,SourceFixedTextPreviewTarget target)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("fixed_text_host_gate");
        if(!TryFixedTextScope(peer,grant.Scope,out var scope)||!ReferenceEquals(scope,grant.Selection)||
            !ReferenceEquals(_sourceWorldStartup?.TextPreview,grant.Catalog)||!grant.Origins.Contains(target.OriginIdentitySha256))
            throw new InvalidOperationException("fixed_text_scope");
        var entry=_mobileOrdinaryMaps?.FindSource(target.RuntimeUid)??throw new InvalidOperationException("fixed_text_target");
        var receipt=_sourceWorldPopulation!.FindFixed(entry)??throw new InvalidOperationException("fixed_text_membership");
        var admission=entry.Creature.SourceFixed??throw new InvalidOperationException("fixed_text_origin");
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
            !world.Navigation.Contains(new(admission.Display.X,admission.Display.Z)))throw new InvalidOperationException("fixed_text_target_changed");
        _sourceWorldPopulation.RequireFixedInteractionMembership(entry,receipt);
        var player=scope.Registry.CaptureMetric(scope.Runtime!);
        double dx=player.State.Position.X-state.Position.X,dz=player.State.Position.Z-state.Position.Z;
        if(player.Resources.Hp<=0||!scope.Registry.IsMetricSpatialTransferReady(scope.Runtime!)||
            !double.IsFinite(dx)||!double.IsFinite(dz)||dx*dx+dz*dz>4)throw new InvalidOperationException("fixed_text_contact");
        return new(scope.PlayerConnection!,scope,receipt,entry.CreationIdentity,root.RootLifetime,target);
    }
    private static bool SameFixedTextOwner(FixedTextPreviewProof a,FixedTextPreviewProof b)=>
        ReferenceEquals(a.Player,b.Player)&&ReferenceEquals(a.Selection,b.Selection)&&ReferenceEquals(a.Receipt,b.Receipt)&&
        ReferenceEquals(a.Creation,b.Creation)&&ReferenceEquals(a.Root,b.Root)&&a.Target==b.Target;
    private bool HandleFixedTextPreview(Peer peer,LegacyPacket packet)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("fixed_text_host_gate");
        try
        {
            if(packet.Opcode==SourceFixedTextPreviewWire.CapabilitiesRequest)
            {
                var r=SourceFixedTextPreviewWire.Decode<SourceFixedTextPreviewCapabilitiesRequest>(packet.Payload);
                SourceFixedTextPreviewCapability[] caps=[];string reason="unavailable";FixedTextPreviewGrant? candidate=null;bool replaceGrant=false;
                if(TryFixedTextScope(peer,r.Scope,out var selection)&&_sourceWorldStartup?.TextPreview is{} catalog&&catalog.Identity==r.Identity)
                {
                    if(peer.FixedTextPreview is{} old&&ReferenceEquals(old.Selection,selection)&&r.Sequence<=old.LastSequence)reason="stale_request";
                    else
                    {
                        caps=catalog.PublicContract.Capabilities.Where(c=>selection!.OrdinaryEntries.Any(e=>
                            e.Creature.SourceFixed?.Plan.OriginIdentitySha256==c.OriginIdentitySha256&&_sourceWorldPopulation!.FindFixed(e) is not null)).ToArray();
                        reason=caps.Length==0?"no_capabilities":"";
                        candidate=caps.Length==0?null:new(selection!,catalog,r.Scope,caps.Select(c=>c.OriginIdentitySha256),r.Sequence);replaceGrant=true;
                    }
                }
                if(ReplyFixedText(peer,SourceFixedTextPreviewWire.CapabilitiesResult,new SourceFixedTextPreviewCapabilitiesResult(r.Identity,r.Scope,r.Sequence,reason.Length==0,reason,caps))&&replaceGrant)
                    peer.FixedTextPreview=candidate; // Commit negotiation only after the reply is admitted to the existing outbound queue.
                return true;
            }
            if(packet.Opcode==SourceFixedTextPreviewWire.Open)
            {
                var r=SourceFixedTextPreviewWire.Decode<SourceFixedTextPreviewRequest>(packet.Payload);
                HandleFixedTextPage(peer,r);return true;
            }
            if(packet.Opcode==SourceFixedTextPreviewWire.Close)
            {
                var r=SourceFixedTextPreviewWire.Decode<SourceFixedTextPreviewClose>(packet.Payload);
                HandleFixedTextClose(peer,r);return true;
            }
            return false;
        }
        catch(Exception error)when(error is InvalidDataException or InvalidOperationException or ArgumentException or OverflowException)
        {
            // Malformed requests have no trustworthy context to echo. Local announcement,
            // never legacy fixture routing or closing the whole connection.
            SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement("fixed_text_preview_invalid_request"));return true;
        }
    }
    private bool TryFixedTextGrant(Peer peer,SourceFixedTextPreviewIdentity identity,SourceFixedTextPreviewScope scope,long sequence,out FixedTextPreviewGrant? grant)
    {
        grant=peer.FixedTextPreview;
        if(grant is null||identity!=grant.Catalog.Identity||scope!=grant.Scope||sequence<=grant.LastSequence||
            !TryFixedTextScope(peer,scope,out var selected)||!ReferenceEquals(selected,grant.Selection))return false;
        grant.LastSequence=sequence;return true;
    }
    private void HandleFixedTextPage(Peer peer,SourceFixedTextPreviewRequest r)
    {
        SourceFixedTextPreviewPage Refuse(string reason)=>new(r.Identity,r.Scope,r.Target,r.Sequence,"refused",reason,"","");
        if(!TryFixedTextGrant(peer,r.Identity,r.Scope,r.Sequence,out var grant)){ReplyFixedText(peer,SourceFixedTextPreviewWire.PageResult,Refuse("not_negotiated_or_stale"));return;}
        try
        {
            var proof=ResolveFixedTextTarget(peer,grant!,r.Target);
            FixedTextPreviewMenu menu;
            if(r.MenuToken.Length==0)menu=new(Guid.NewGuid().ToString("N"),proof);
            else
            {
                menu=grant!.Menu??throw new InvalidOperationException("fixed_text_menu_missing");
                if(menu.Token!=r.MenuToken||!SameFixedTextOwner(menu.Proof,proof))throw new InvalidOperationException("fixed_text_menu_changed");
            }
            string body=grant!.Catalog.Body(r.Target.OriginIdentitySha256);
            var reply=new SourceFixedTextPreviewPage(r.Identity,r.Scope,r.Target,r.Sequence,"open","",menu.Token,body);
            if(ReplyFixedText(peer,SourceFixedTextPreviewWire.PageResult,reply))grant.Menu=menu;
        }
        catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException)
        {
            // Retire only this exact current menu, never a newer target/menu after a late request.
            if(grant!.Menu is{} current&&current.Token==r.MenuToken&&current.Proof.Target==r.Target)grant.Menu=null;
            ReplyFixedText(peer,SourceFixedTextPreviewWire.PageResult,Refuse("target_or_contact_unavailable"));
        }
    }
    private void HandleFixedTextClose(Peer peer,SourceFixedTextPreviewClose r)
    {
        bool closed=false;
        if(TryFixedTextGrant(peer,r.Identity,r.Scope,r.Sequence,out var grant))
        {
            try
            {
                var proof=ResolveFixedTextTarget(peer,grant!,r.Target);var menu=grant!.Menu;
                if(menu is not null&&menu.Token==r.MenuToken&&SameFixedTextOwner(menu.Proof,proof)){grant.Menu=null;closed=true;}
            }
            catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException){ }
        }
        ReplyFixedText(peer,SourceFixedTextPreviewWire.PageResult,new SourceFixedTextPreviewPage(r.Identity,r.Scope,r.Target,r.Sequence,
            closed?"closed":"refused",closed?"":"menu_not_current","",""));
    }
    private static bool ReplyFixedText<T>(Peer peer,ushort opcode,T message)
        =>peer.EnqueueFixedTextPreview(FrameCodec.Encode(opcode,SourceFixedTextPreviewWire.Encode(message)));
    private sealed partial class Peer
    {
        internal FixedTextPreviewGrant? FixedTextPreview;
        private byte[]? fixedTextAuthorizedFrame;
        internal bool EnqueueFixedTextPreview(byte[] frame)
        {
            if(fixedTextAuthorizedFrame is not null)throw new InvalidOperationException("fixed_text_nested_send");
            fixedTextAuthorizedFrame=frame;
            try{return Enqueue(frame);}finally{fixedTextAuthorizedFrame=null;}
        }
        private bool FixedTextPreviewFrameAuthorized(byte[] frame,ushort opcode)=>ReferenceEquals(frame,fixedTextAuthorizedFrame)&&
            MobileBootstrap&&opcode is SourceFixedTextPreviewWire.CapabilitiesResult or SourceFixedTextPreviewWire.PageResult;
    }
}

