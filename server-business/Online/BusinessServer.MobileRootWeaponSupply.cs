using System.Text.Json;
using System.Text;
using System.Buffers.Binary;
using System.Security.Cryptography;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Packet=Jianxia2.Shared.Packet;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // NEW bounded menu. Its source is the actual known canonical 24849 creation;
    // it grants no ordinary NPC script, sect, task261 or combat permission.
    private sealed record RootWeaponSupplyProof(MobilePlayerSenderLease Lease,object Selection,object Creation,object Root,MetricPoint Position,long ActorRevision);
    private sealed record RootWeaponSupplyMenu(RootWeaponSupplyProof Proof,string Token,string Session,long Started,long Expires);
    private readonly Dictionary<long,RootWeaponSupplyMenu> _mobileRootWeaponSupplyContacts=[];
    private bool RootWeaponSupplyPeersCompatible(Peer incoming)=>_peers.Values.Where(p=>!ReferenceEquals(p,incoming)&&p.MobileWorld?.Runtime is not null)
        .All(p=>p.RootWeaponSupplySha256==MobileRootWeaponSupplyContract.Sha256);
    private bool RootWeaponSupplySelectionCompatible(Peer incoming,uint character)
    {
        bool extended=_store.State.MobileTumoWeapons?.GetValueOrDefault(character)?.RootWeaponExtension is not null;
        if(extended&&!RootWeaponSupplyPeersCompatible(incoming))return false;
        return incoming.RootWeaponSupplySha256==MobileRootWeaponSupplyContract.Sha256||!_peers.Values.Any(p=>!ReferenceEquals(p,incoming)&&p.MobileWorld is{Runtime:not null} s&&
            _store.State.MobileTumoWeapons?.GetValueOrDefault(s.Character)?.RootWeaponExtension is not null);
    }
    private void RetireMobileRootWeaponSupply(Peer peer){_mobileRootWeaponSupplyContacts.Remove(peer.Id);_mobileRootWeaponSupplySessions.Remove(peer.Id);}
    private bool ReadyMobileRootWeaponSupply(Peer peer,out MobileSelection scope)
    {scope=peer.MobileWorld!;return peer.RootWeaponSupplySha256==MobileRootWeaponSupplyContract.Sha256&&MobileBladeRootCombatEnabled&&TumoOwner(peer,out scope,true)&&scope.Map.MobileMapId==25;}
    private string? MobileRootWeaponSupplyAdmission(Peer peer,bool idle)
    {
        if(!ReadyMobileRootWeaponSupply(peer,out var scope))return "root_weapon_supply_owner_required";
        if(!AllBusinessSaved)return "root_weapon_supply_save_pending";
        var snapshot=scope.Registry.CaptureMetric(scope.Runtime!);var queue=scope.Registry.InspectMetricQueue(scope.Runtime!);
        if(snapshot.Resources.Hp<=0)return "root_weapon_supply_dead";
        if(idle&&(snapshot.State.Moving||queue.PendingCount!=0||queue.RouteToken is not null))return "root_weapon_supply_player_not_idle";
        if(idle&&RootMedicineBusy(peer,scope))return "root_weapon_supply_busy";
        return null;
    }
    private RootWeaponSupplyProof ResolveMobileRootWeaponSupplyContact(Peer peer)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_root_weapon_supply_gate_required");
        if(MobileRootWeaponSupplyAdmission(peer,true) is {} denial)throw new InvalidOperationException(denial);
        var scope=peer.MobileWorld!;var runtime=scope.Runtime!;var lease=scope.PlayerConnection!;
        var entry=_mobileOrdinaryMaps?.FindSource(MobileRootWeaponSupplyContract.Supplier)??throw new InvalidOperationException("mobile_root_weapon_supply_npc_missing");
        var npc=entry.Creature.Capture();var root=entry.Creature.InspectRuntime();
        if(!npc.Live||npc.IsDead||!root.Live||root.IsDead||!root.PoolResolvesSame||
            entry.LoadedWorld is not{IsRetired:false} world||world.Descriptor.MapId!=100||
            !ReferenceEquals(entry.PlayerRegistry,scope.Registry)||entry.Instance!=scope.Instance||npc.Instance!=scope.Instance||
            npc.Guid!=ObjGuid.Create(MobileRootWeaponSupplyContract.Supplier,10)||!scope.OrdinaryEntries.Contains(entry)||
            !scope.Knows(MobileRootWeaponSupplyContract.Supplier,entry.CreationIdentity)||!ReferenceEquals(npc.CreationIdentity,entry.CreationIdentity))
            throw new InvalidOperationException("mobile_root_weapon_supply_npc_identity");
        var point=scope.Registry.CaptureMetric(runtime).State.Position;
        double dx=point.X-npc.Position.X,dz=point.Z-npc.Position.Z;
        if(!double.IsFinite(dx)||!double.IsFinite(dz)||dx*dx+dz*dz>4)throw new InvalidOperationException("mobile_root_weapon_supply_out_of_range");
        var player=_store.State.AdventurePlayers[scope.Character];var actor=_store.State.Gameplay.Actors[scope.Character];
        var mirror=MobileMetricStorePolicy.Mirror(point,scope.Map);
        if(player.Position!=mirror||actor.Map!=mirror.Map||actor.X!=mirror.ScriptX||actor.Y!=mirror.ScriptY)
            throw new InvalidOperationException("mobile_root_weapon_supply_position_mismatch");
        return new(lease,scope,entry.CreationIdentity,root.RootLifetime,point,actor.Revision);
    }
    private static bool SameRootWeaponSupplyProof(RootWeaponSupplyProof a,RootWeaponSupplyProof b)=>
        ReferenceEquals(a.Lease,b.Lease)&&ReferenceEquals(a.Selection,b.Selection)&&ReferenceEquals(a.Creation,b.Creation)&&
        ReferenceEquals(a.Root,b.Root)&&a.Position==b.Position&&a.ActorRevision==b.ActorRevision;
    private bool RootWeaponSupplyContactCurrent(Peer peer,RootWeaponSupplyMenu menu)
    {
        double age=_time.GetElapsedTime(menu.Started,_time.GetTimestamp()).TotalSeconds;
        if(!double.IsFinite(age)||age<0||age>=60||menu.Session!=TumoSessionFor(peer).Token)return false;
        try{return SameRootWeaponSupplyProof(menu.Proof,ResolveMobileRootWeaponSupplyContact(peer));}
        catch(InvalidOperationException){return false;}
    }
    private Action CaptureMobileRootWeaponSupplyOwner(Peer peer)
    {
        if(!ReadyMobileRootWeaponSupply(peer,out var scope)||scope.Runtime is not {} runtime||scope.PlayerConnection is not {} lease)
            throw new InvalidOperationException("mobile_root_weapon_supply_live_owner");
        var registry=scope.Registry;var player=_store.State.AdventurePlayers[lease.Character];var actor=_store.State.Gameplay.Actors[lease.Character];
        long playerRevision=player.Revision,actorRevision=actor.Revision;
        return ()=>
        {
            if(!Monitor.IsEntered(_gate)||_disposed||_stop.IsCancellationRequested||peer.Stop.IsCancellationRequested||peer.IsClosing||
                peer.RootWeaponSupplySha256!=MobileRootWeaponSupplyContract.Sha256||!HasLiveIdentity(peer)||peer.TravelTerminal||lease.Retired||!ReferenceEquals(lease.Host,this)||
                !_selected.TryGetValue(lease.Character,out var owner)||owner!=peer.Id||
                !_peers.TryGetValue(peer.Id,out var actual)||!ReferenceEquals(actual,peer)||
                !ReferenceEquals(peer.MobileWorld,scope)||peer.WholeSelectionEpoch!=lease.SelectionEpoch||peer.Character!=lease.Character||
                !ReferenceEquals(scope.PlayerConnection,lease)||lease.Link<0||lease.Link>=_mobilePlayerLinks.Length||!ReferenceEquals(_mobilePlayerLinks[lease.Link],lease)||
                !ReferenceEquals(scope.Registry,registry)||!ReferenceEquals(scope.Runtime,runtime)||
                !_store.State.Characters.TryGetValue(lease.Character,out var owned)||owned.Account!=peer.Account||
                !ReferenceEquals(_store.State.AdventurePlayers[lease.Character],player)||player.Revision!=playerRevision||
                !ReferenceEquals(_store.State.Gameplay.Actors[lease.Character],actor)||actor.Revision!=actorRevision||
                player.CharacterGeneration!=lease.CharacterGeneration||!registry.IsPlayerConnectionCurrent(runtime,lease,lease.Link))
                throw new InvalidOperationException("mobile_root_weapon_supply_publication_stale");
            var backing=registry.InspectPlayerBacking(runtime);
            if(!ReferenceEquals(backing.PlayerLifetime,lease.PlayerLifetime)||backing.PlayerAddress!=lease.PlayerAddress||
                backing.SlotGeneration!=runtime.SlotGeneration||registry.CaptureMetric(runtime).Resources.Hp<=0)
                throw new InvalidOperationException("mobile_root_weapon_supply_publication_lifetime");
        };
    }
    private Action CaptureMobileRootWeaponSupplyContact(Peer peer,RootWeaponSupplyMenu menu)
    {
        if(!RootWeaponSupplyContactCurrent(peer,menu))throw new InvalidOperationException("mobile_root_weapon_supply_contact_changed");
        var proof=menu.Proof;var scope=peer.MobileWorld!;var runtime=scope.Runtime!;var registry=scope.Registry;
        var entry=_mobileOrdinaryMaps!.FindSource(MobileRootWeaponSupplyContract.Supplier)!;
        var player=_store.State.AdventurePlayers[scope.Character];var actor=_store.State.Gameplay.Actors[scope.Character];
        return ()=>
        {
            double age=_time.GetElapsedTime(menu.Started,_time.GetTimestamp()).TotalSeconds;
            if(!Monitor.IsEntered(_gate)||!double.IsFinite(age)||age<0||age>=60||
                !ReferenceEquals(_mobileRootWeaponSupplyContacts.GetValueOrDefault(peer.Id),menu)||
                !ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope,proof.Selection)||
                !ReferenceEquals(scope.PlayerConnection,proof.Lease)||proof.Lease.Retired||
                !ReferenceEquals(scope.Runtime,runtime)||!ReferenceEquals(scope.Registry,registry)||!registry.IsLive(runtime)||
                !ReferenceEquals(_mobileOrdinaryMaps?.FindSource(MobileRootWeaponSupplyContract.Supplier),entry)||
                !ReferenceEquals(_store.State.AdventurePlayers[scope.Character],player)||
                !ReferenceEquals(_store.State.Gameplay.Actors[scope.Character],actor)||actor.Revision!=proof.ActorRevision)
                throw new InvalidOperationException("mobile_root_weapon_supply_contact_changed");
            var npc=entry.Creature.Capture();var root=entry.Creature.InspectRuntime();
            if(!npc.Live||npc.IsDead||!root.Live||root.IsDead||!root.PoolResolvesSame||
                !ReferenceEquals(root.RootLifetime,proof.Root)||!ReferenceEquals(entry.CreationIdentity,proof.Creation)||
                !ReferenceEquals(npc.CreationIdentity,proof.Creation)||entry.LoadedWorld is not{IsRetired:false} world||world.Descriptor.MapId!=100||
                !ReferenceEquals(entry.PlayerRegistry,registry)||entry.Instance!=scope.Instance||npc.Instance!=scope.Instance||
                npc.Guid!=ObjGuid.Create(MobileRootWeaponSupplyContract.Supplier,10)||!scope.OrdinaryEntries.Contains(entry)||!scope.Knows(MobileRootWeaponSupplyContract.Supplier,entry.CreationIdentity))
                throw new InvalidOperationException("mobile_root_weapon_supply_contact_changed");
            var metric=registry.CaptureMetric(runtime);var queue=registry.InspectMetricQueue(runtime);var point=metric.State.Position;
            double dx=point.X-npc.Position.X,dz=point.Z-npc.Position.Z;var mirror=MobileMetricStorePolicy.Mirror(point,scope.Map);
            if(metric.State.Moving||queue.PendingCount!=0||queue.RouteToken is not null||metric.Resources.Hp<=0||point!=proof.Position||
                !double.IsFinite(dx)||!double.IsFinite(dz)||dx*dx+dz*dz>4||player.Position!=mirror||actor.Map!=mirror.Map||actor.X!=mirror.ScriptX||actor.Y!=mirror.ScriptY)
                throw new InvalidOperationException("mobile_root_weapon_supply_contact_changed");
        };
    }
    private sealed record RootWeaponPublishedView(long Owner,long Player,long Actor,string Fingerprint,long Started,object Lease,object Runtime);
    private sealed class RootWeaponSupplySession(MobileSelection scope,string token)
    {
        internal readonly MobileSelection Scope=scope;internal readonly string Token=token;internal long Sequence;
        internal readonly Dictionary<string,(string Hash,MobileRootWeaponSupplyReply Reply)> Requests=[];
        internal readonly Dictionary<long,RootWeaponPublishedView> Views=[];
    }
    private readonly Dictionary<long,RootWeaponSupplySession> _mobileRootWeaponSupplySessions=[];
    private RootWeaponSupplySession RootWeaponSupplySessionFor(Peer peer)
    {
        var scope=peer.MobileWorld!;string token=TumoSessionFor(peer).Token;
        if(!_mobileRootWeaponSupplySessions.TryGetValue(peer.Id,out var s)||!ReferenceEquals(s.Scope,scope)||s.Token!=token)
        {_mobileRootWeaponSupplyContacts.Remove(peer.Id);_mobileRootWeaponSupplySessions[peer.Id]=s=new(scope,token);}
        return s;
    }
    private MobileRootWeaponSupplyState RootWeaponSupplyView(Peer peer,bool contact=false)
    {
        if(!ReadyMobileRootWeaponSupply(peer,out var scope))throw new InvalidOperationException("root_weapon_supply_owner_required");
        var session=RootWeaponSupplySessionFor(peer);uint id=scope.Character;var player=_store.State.AdventurePlayers[id];var actor=_store.State.Gameplay.Actors[id];
        var owner=MobileTumoEquipmentPolicy.Find(_store.State,id)!;
        var menu=contact&&_mobileRootWeaponSupplyContacts.TryGetValue(peer.Id,out var held)&&RootWeaponSupplyContactCurrent(peer,held)?held:null;
        bool extension=MobileRootWeaponExtensionPolicy.HasExtension(owner),busy=RootMedicineBusy(peer,scope);
        var items=MobileTumoEquipmentPolicy.Instances(owner).Select(i=>
        {
            int bag=player.Inventory.BagSlots.IndexOf(i.SourceInstanceId);bool equipped=player.Inventory.Equipment.GetValueOrDefault(2)==i.SourceInstanceId;
            if((bag>=0)==equipped)throw new InvalidDataException("root_weapon_supply_item_placement");
            return new MobileRootWeaponSupplyItem(i.SourceInstanceId,i.SourceGeneration,i.Type,i.Guid,i.Serial,equipped?0:1,equipped?10u:(uint)bag);
        }).ToArray();
        var result=new MobileRootWeaponSupplyState{Sequence=checked(++session.Sequence),OwnerRevision=owner.Revision,PlayerRevision=player.Revision,ActorRevision=actor.Revision,
            NpcCreation=menu is null?0:PracticeCreation(menu.Proof.Creation),ContactToken=menu?.Token??"",ContactExpiresMs=menu?.Expires??0,HasExtension=extension,Busy=busy,
            CanGrant=menu is not null&&!busy&&!extension&&player.Inventory.FreeCells>=2&&player.Inventory.MaximumWeight-player.Inventory.CurrentWeight>=70,
            FreeCells=player.Inventory.FreeCells,Weight=player.Inventory.CurrentWeight,MaximumWeight=player.Inventory.MaximumWeight,Items=items};
        if(!MobileRootWeaponSupplyContract.ValidState(result,id))throw new InvalidDataException("root_weapon_supply_state");
        long key=result.Sequence;
        if(!session.Views.ContainsKey(key)&&session.Views.Count>=16)session.Views.Remove(session.Views.Keys.First());
        session.Views[key]=new(owner.Revision,player.Revision,actor.Revision,RootWeaponSemanticFingerprint(_store.State,id),_time.GetTimestamp(),scope.PlayerConnection!,scope.Runtime!);
        return result;
    }
    private static string RootWeaponSemanticFingerprint(OnlineState state,uint id,StoredMobileMetricResources? provenBeforeResources=null)
    {
        // Source idle-heartbeat durability advances these two bookkeeping
        // counters even with identical gameplay. Normalize exactly those two
        // top-level revisions, never arbitrary nested revision/cast/item fields.
        static string WithoutBookkeepingRevision(object value)
        {
            var json=JsonSerializer.SerializeToElement(value,BusinessStore.Json);
            using var stream=new MemoryStream();using(var writer=new Utf8JsonWriter(stream))
            {writer.WriteStartObject();foreach(var property in json.EnumerateObject())if(!property.Name.Equals("revision",StringComparison.OrdinalIgnoreCase))property.WriteTo(writer);writer.WriteEndObject();}
            return Encoding.UTF8.GetString(stream.ToArray());
        }
        return MobileRootWeaponSupplyContract.Digest(WithoutBookkeepingRevision(state.AdventurePlayers[id])+"|"+
            WithoutBookkeepingRevision(provenBeforeResources is null?state.MobileMetricRecords[id]:state.MobileMetricRecords[id] with{Resources=provenBeforeResources})+"|"+JsonSerializer.Serialize(new{Actor=state.Gameplay.Actors[id],
                Weapon=state.MobileTumoWeapons![id],Casts=state.MobileTumoCasts![id],Combat=state.MobileBladeRootCombats![id]},BusinessStore.Json));
    }
    private static MobileRootWeaponSupplyGrant RootWeaponSupplyGrantView(StoredMobileRootWeaponGrant g)=>new(g.OperationId,g.RequestHash,g.AcceptedMs,
        g.OwnerRevisionBefore,g.OwnerRevisionAfter,g.PlayerRevisionBefore,g.PlayerRevisionAfter,g.ActorRevision,
        g.Items.Select(i=>new MobileRootWeaponSupplyItem(i.Instance.SourceInstanceId,i.Instance.SourceGeneration,i.Instance.Type,i.Instance.Guid,i.Instance.Serial,1,(uint)i.InitialBagSlot)).ToArray());
    private MobileRootWeaponSupplyReply RootWeaponSupplyReply(Peer peer,ushort op,MobileRootWeaponSupplyRequest r,bool accepted,string code="",bool replay=false,StoredMobileRootWeaponGrant? grant=null)=>new()
    {
        RequestId=r.RequestId,RequestOpcode=op,Action=r.Action,CharacterId=r.CharacterId,Generation=r.Generation,MovementSession=r.MovementSession,MapId=r.MapId,
        Accepted=accepted,Saved=AllBusinessSaved,WasReplay=replay,Code=code,Grant=grant is null?null:RootWeaponSupplyGrantView(grant),
        State=ReadyMobileRootWeaponSupply(peer,out _)?RootWeaponSupplyView(peer,accepted&&op==MobileRootWeaponSupplyContract.Open&&!replay):null
    };
    private void RequireRootWeaponSupplyContact(Peer peer,RootWeaponSupplyMenu menu)
    {
        double elapsed=_time.GetElapsedTime(menu.Started,_time.GetTimestamp()).TotalSeconds;
        if(!double.IsFinite(elapsed)||elapsed<0||elapsed>=60)throw new InvalidOperationException("root_weapon_supply_menu_expired");
        if(!RootWeaponSupplyContactCurrent(peer,menu))throw new InvalidOperationException("root_weapon_supply_contact_moved_or_recreated");
    }
    private void HandleMobileRootWeaponSupply(Peer peer,Packet packet,string requestId)
    {
        // Reached only by the exact negotiated Root route, before legacy cache
        // and CombatTest parsing. Never try the other schema after an error.
        MobileRootWeaponSupplyRequest? request=null;RootWeaponSupplySession? session=null;string hash="";bool committed=false;
        try
        {
            request=Read<MobileRootWeaponSupplyRequest>(packet);
            if(!MobileRootWeaponSupplyContract.ValidRequest(packet.Opcode,request)||request.RequestId!=requestId)
                throw new InvalidDataException("root_weapon_supply_request_shape");
            if(MobileRootWeaponSupplyAdmission(peer,false) is{} denied)throw new InvalidOperationException(denied);
            var scope=peer.MobileWorld!;var player=_store.State.AdventurePlayers[scope.Character];var actor=_store.State.Gameplay.Actors[scope.Character];
            var owner=MobileTumoEquipmentPolicy.Find(_store.State,scope.Character)!;session=RootWeaponSupplySessionFor(peer);
            if(request.CharacterId!=scope.Character||request.Generation!=player.CharacterGeneration||request.MovementSession!=session.Token||request.MapId!=scope.Map.MobileMapId)
                throw new InvalidOperationException("root_weapon_supply_scope");
            hash=MobileRootWeaponSupplyContract.RequestHash(request);
            if(session.Requests.TryGetValue(requestId,out var cached))
            {
                if(cached.Hash!=hash)throw new InvalidOperationException("root_weapon_supply_request_conflict");
                _mobileRootWeaponSupplyContacts.Remove(peer.Id);
                Send(peer,MobileRootWeaponSupplyContract.Reply,cached.Reply with{WasReplay=true,State=RootWeaponSupplyView(peer),
                    Accepted=cached.Reply.Accepted&&packet.Opcode!=MobileRootWeaponSupplyContract.Open,
                    Code=packet.Opcode==MobileRootWeaponSupplyContract.Open?"root_weapon_supply_reopen_required":cached.Reply.Code});return;
            }
            if(session.Requests.Count>=512)throw new InvalidOperationException("root_weapon_supply_request_limit");
            MobileRootWeaponSupplyReply reply;
            string operation=MobileRootWeaponSupplyContract.OperationId(request);
            if(packet.Opcode==MobileRootWeaponSupplyContract.Grant&&owner.RootWeaponExtension?.Grant is{} old&&old.OperationId==operation)
            {
                if(old.RequestHash!=hash)throw new InvalidOperationException("root_weapon_supply_replay_conflict");
                _mobileRootWeaponSupplyContacts.Remove(peer.Id);reply=RootWeaponSupplyReply(peer,packet.Opcode,request,true,replay:true,grant:old);
            }
            else
            {
                if(packet.Opcode!=MobileRootWeaponSupplyContract.State&&(request.ExpectedOwnerRevision!=owner.Revision||request.ExpectedPlayerRevision>player.Revision||request.ExpectedActorRevision!=actor.Revision||
                    !session.Views.TryGetValue(request.ExpectedStateSequence,out var published)||published.Owner!=request.ExpectedOwnerRevision||published.Player!=request.ExpectedPlayerRevision||published.Actor!=request.ExpectedActorRevision||
                    !ReferenceEquals(published.Lease,scope.PlayerConnection)||!ReferenceEquals(published.Runtime,scope.Runtime)||
                    _time.GetElapsedTime(published.Started,_time.GetTimestamp()).TotalSeconds is <0 or >=60||published.Fingerprint!=RootWeaponSemanticFingerprint(_store.State,scope.Character)))
                    throw new InvalidOperationException("root_weapon_supply_stale_revision");
                if(packet.Opcode==MobileRootWeaponSupplyContract.State)
                {_mobileRootWeaponSupplyContacts.Remove(peer.Id);reply=RootWeaponSupplyReply(peer,packet.Opcode,request,true);}
                else if(packet.Opcode==MobileRootWeaponSupplyContract.Open)
                {
                    _mobileRootWeaponSupplyContacts.Remove(peer.Id);var proof=ResolveMobileRootWeaponSupplyContact(peer);
                    _mobileRootWeaponSupplyContacts[peer.Id]=new(proof,Convert.ToHexString(RandomNumberGenerator.GetBytes(32)),session.Token,_time.GetTimestamp(),checked(Now+60000));
                    reply=RootWeaponSupplyReply(peer,packet.Opcode,request,true);
                }
                else
                {
                    if(MobileRootWeaponSupplyAdmission(peer,true) is{} reject)throw new InvalidOperationException(reject);
                    if(owner.RootWeaponExtension is not null)throw new InvalidOperationException("root_weapon_supply_already_granted");
                    if(!RootWeaponSupplyPeersCompatible(peer))throw new InvalidOperationException("root_weapon_supply_observer_capability_required");
                    if(!_mobileRootWeaponSupplyContacts.TryGetValue(peer.Id,out var menu)||request.ContactToken!=menu.Token)
                        throw new InvalidOperationException("root_weapon_supply_menu_required");
                    RequireRootWeaponSupplyContact(peer,menu);
                    var validateOwner=CaptureMobileRootWeaponSupplyOwner(peer);var validateContact=CaptureMobileRootWeaponSupplyContact(peer,menu);
                    var metric=scope.Registry.CaptureMetric(scope.Runtime!);
                    void Authority()
                    {
                        // Captured closures deliberately do not rerun generic admission:
                        // this transaction itself is unpublished during its final fence.
                        // They recheck the exact live lease/NPC/position/expiry instead.
                        validateOwner();validateContact();
                        if(!RootWeaponSupplyPeersCompatible(peer))throw new InvalidOperationException("root_weapon_supply_observer_capability_required");
                        if(!ReferenceEquals(_store.State.MobileTumoWeapons![scope.Character],owner)||MobileSelfSupportBusy(peer)||
                            _mobileRootMedicineSessions.GetValueOrDefault(peer.Id)?.Permit is not null||TumoSessionFor(peer).Cast is not null||
                            _store.State.MobileTumoCasts![scope.Character].Casts.LastOrDefault() is{Status:"pending"}||!TumoIdle(scope)||
                            scope.Registry.CaptureMetric(scope.Runtime!)!=metric)throw new InvalidOperationException("root_weapon_supply_fence_changed");
                    }
                    long accepted=Now;
                    var receipt=_store.CommitMobileTumoEquipment(scope.Character,player.CharacterGeneration,next=>
                    {
                        var p=next.AdventurePlayers[scope.Character];var o=next.MobileTumoWeapons![scope.Character];
                        var r=new MobileRootWeaponGrantRequest(scope.Character,p.CharacterGeneration,operation,hash,accepted,p.CreatedUtc.ToUnixTimeMilliseconds(),
                            p.Revision,next.Gameplay.Actors[scope.Character].Revision,request.ExpectedOwnerRevision,p.Revision,
                            MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(next,scope.Character));
                        var identities=MobileRootWeaponExtensionPolicy.CompleteIdentifiers(MobileWeaponSupplyPolicy.AllIdentifiers(next),MobileRootWeaponExtensionPolicy.AllMedicineGrantIdentities(next));
                        var proposal=MobileRootWeaponExtensionPolicy.StageGrant(o,p.Inventory,r,identities,MobileRootMedicinePolicy.HasMedicine(next,scope.Character),
                            MobileRootMedicinePolicy.Items(next,scope.Character).Select(i=>i.SourceInstanceId));
                        if(proposal.Replayed)throw new InvalidOperationException("root_weapon_supply_unexpected_stage_replay");
                        next.MobileTumoWeapons[scope.Character]=proposal.Owner;p.Inventory=proposal.Inventory;p.Revision=proposal.PlayerRevision;return proposal.Receipt;
                    },Authority);
                    committed=true;
                    // Pre-encode and validate the complete batch before any wire
                    // publication. A durable but unpublished pair requires reload.
                    var frames=receipt.Items.Select(i=>MobileWorldCodec.EncodeInventoryCreate(new(1,new ItemInSlot{Slot=(uint)i.InitialBagSlot,
                        Item=new(){Guid=i.Instance.Guid,SerialNumber=i.Instance.Serial,TypeId=i.Instance.Type,Count=1,Owner=scope.Character,Creator=scope.Character,Status=0}}))).ToArray();
                    _mobileRootWeaponSupplyContacts.Remove(peer.Id);reply=RootWeaponSupplyReply(peer,packet.Opcode,request,true,grant:receipt);
                    if(!MobileRootWeaponSupplyContract.ValidGrant(reply.Grant,scope.Character))throw new InvalidDataException("root_weapon_supply_receipt");
                    foreach(var frame in frames)SendMobile(peer,frame);
                }
            }
            session.Requests.Add(requestId,(hash,reply));Send(peer,MobileRootWeaponSupplyContract.Reply,reply);
        }
        catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException or IOException)
        {
            _mobileRootWeaponSupplyContacts.Remove(peer.Id);
            if(committed||_store.WholeTransitionUnpublished||_store.WholeTransitionReplacementAttempted){EnterMobileGlobalRecovery();return;}
            if(request is null){peer.Close(MobileCloseReason.ProtocolInvalid);return;}
            var reply=RootWeaponSupplyReply(peer,packet.Opcode,request,false,error is IOException?"root_weapon_supply_save_failed":error.Message);
            if(session is not null&&hash.Length>0&&!session.Requests.ContainsKey(requestId))session.Requests.Add(requestId,(hash,reply));
            Send(peer,MobileRootWeaponSupplyContract.Reply,reply);
        }
    }
}
