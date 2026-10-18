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
    private sealed record FemaleEquipmentProof(MobilePlayerSenderLease Lease,object Selection,object Creation,object Root,MetricPoint Position,long ActorRevision);
    private sealed record FemaleEquipmentMenu(FemaleEquipmentProof Proof,string Token,string Session,long Started,long Expires);
    private readonly Dictionary<long,FemaleEquipmentMenu> _mobileFemaleEquipmentContacts=[];
    private static bool MobileFemaleEquipmentOpcode(ushort op)=>op is MobileFemaleEquipmentOp.StateRequest or MobileFemaleEquipmentOp.Open or MobileFemaleEquipmentOp.Claim;
    private void RetireMobileFemaleEquipment(Peer peer)=>_mobileFemaleEquipmentContacts.Remove(peer.Id);
    private bool ReadyMobileFemaleEquipment(Peer peer,out MobileSelection scope)
    {
        scope=peer.MobileWorld!;
        return MobileFemaleEquipmentEnabled&&peer.FemaleEquipmentAccepted&&peer.FemaleProfileAccepted&&MobileAuthority(peer)&&
            scope is{Ready:true,SpeedReady:true,Runtime:not null,PlayerConnection:{} lease}&&
            TryValidateMobilePlayerSender(lease,out var actual)&&ReferenceEquals(actual,peer);
    }
    private string? MobileFemaleEquipmentAdmission(Peer peer,bool idle)
    {
        if(!ReadyMobileFemaleEquipment(peer,out var scope)||!MobileFemaleProfilePolicy.EquipmentWorld(_store.State)||
            !MobileFemaleProfilePolicy.Eligible(_store.State,scope.Character))return "mobile_female_equipment_owner_required";
        if(!AllBusinessSaved)return "mobile_female_equipment_save_pending";
        var snapshot=scope.Registry.CaptureMetric(scope.Runtime!);var queue=scope.Registry.InspectMetricQueue(scope.Runtime!);
        if(snapshot.Resources.Hp<=0)return "mobile_player_dead";
        if(idle&&(snapshot.State.Moving||queue.PendingCount!=0||queue.RouteToken is not null))return "mobile_female_equipment_player_not_idle";
        return null;
    }
    private FemaleEquipmentProof ResolveMobileFemaleEquipmentContact(Peer peer)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_female_equipment_gate_required");
        if(MobileFemaleEquipmentAdmission(peer,true) is {} denial)throw new InvalidOperationException(denial);
        var scope=peer.MobileWorld!;var runtime=scope.Runtime!;var lease=scope.PlayerConnection!;
        var entry=_mobileOrdinaryMaps?.FindSource(MobileFemaleEquipmentCatalog.Supplier)??throw new InvalidOperationException("mobile_female_equipment_npc_missing");
        var npc=entry.Creature.Capture();var root=entry.Creature.InspectRuntime();
        if(!npc.Live||npc.IsDead||!root.Live||root.IsDead||!root.PoolResolvesSame||
            entry.LoadedWorld is not{IsRetired:false} world||world.Descriptor.MapId!=100||
            !ReferenceEquals(entry.PlayerRegistry,scope.Registry)||entry.Instance!=scope.Instance||npc.Instance!=scope.Instance||
            npc.Guid!=ObjGuid.Create(MobileFemaleEquipmentCatalog.Supplier,10)||!scope.OrdinaryEntries.Contains(entry)||
            !scope.Knows(MobileFemaleEquipmentCatalog.Supplier,entry.CreationIdentity)||!ReferenceEquals(npc.CreationIdentity,entry.CreationIdentity))
            throw new InvalidOperationException("mobile_female_equipment_npc_identity");
        var point=scope.Registry.CaptureMetric(runtime).State.Position;
        double dx=point.X-npc.Position.X,dz=point.Z-npc.Position.Z;
        if(!double.IsFinite(dx)||!double.IsFinite(dz)||dx*dx+dz*dz>4)throw new InvalidOperationException("mobile_female_equipment_out_of_range");
        var player=_store.State.AdventurePlayers[scope.Character];var actor=_store.State.Gameplay.Actors[scope.Character];
        var mirror=MobileMetricStorePolicy.Mirror(point,scope.Map);
        if(player.Position!=mirror||actor.Map!=mirror.Map||actor.X!=mirror.ScriptX||actor.Y!=mirror.ScriptY)
            throw new InvalidOperationException("mobile_female_equipment_position_mismatch");
        return new(lease,scope,entry.CreationIdentity,root.RootLifetime,point,actor.Revision);
    }
    private static bool SameFemaleEquipmentProof(FemaleEquipmentProof a,FemaleEquipmentProof b)=>
        ReferenceEquals(a.Lease,b.Lease)&&ReferenceEquals(a.Selection,b.Selection)&&ReferenceEquals(a.Creation,b.Creation)&&
        ReferenceEquals(a.Root,b.Root)&&a.Position==b.Position&&a.ActorRevision==b.ActorRevision;
    private bool FemaleEquipmentContactCurrent(Peer peer,FemaleEquipmentMenu menu)
    {
        double age=_time.GetElapsedTime(menu.Started,_time.GetTimestamp()).TotalSeconds;
        if(!double.IsFinite(age)||age<0||age>=60||menu.Session!=MobilePracticeSession(peer))return false;
        try{return SameFemaleEquipmentProof(menu.Proof,ResolveMobileFemaleEquipmentContact(peer));}
        catch(InvalidOperationException){return false;}
    }
    private Action CaptureMobileFemaleEquipmentOwner(Peer peer)
    {
        if(!ReadyMobileFemaleEquipment(peer,out var scope)||scope.Runtime is not {} runtime||scope.PlayerConnection is not {} lease)
            throw new InvalidOperationException("mobile_female_equipment_live_owner");
        var registry=scope.Registry;var player=_store.State.AdventurePlayers[lease.Character];var actor=_store.State.Gameplay.Actors[lease.Character];
        long playerRevision=player.Revision,actorRevision=actor.Revision;
        return ()=>
        {
            if(!Monitor.IsEntered(_gate)||_disposed||_stop.IsCancellationRequested||peer.Stop.IsCancellationRequested||peer.IsClosing||
                !peer.FemaleEquipmentAccepted||!peer.FemaleProfileAccepted||!HasLiveIdentity(peer)||peer.TravelTerminal||lease.Retired||!ReferenceEquals(lease.Host,this)||
                !_selected.TryGetValue(lease.Character,out var owner)||owner!=peer.Id||
                !_peers.TryGetValue(peer.Id,out var actual)||!ReferenceEquals(actual,peer)||
                !ReferenceEquals(peer.MobileWorld,scope)||peer.WholeSelectionEpoch!=lease.SelectionEpoch||peer.Character!=lease.Character||
                !ReferenceEquals(scope.PlayerConnection,lease)||lease.Link<0||lease.Link>=_mobilePlayerLinks.Length||!ReferenceEquals(_mobilePlayerLinks[lease.Link],lease)||
                !ReferenceEquals(scope.Registry,registry)||!ReferenceEquals(scope.Runtime,runtime)||
                !_store.State.Characters.TryGetValue(lease.Character,out var owned)||owned.Account!=peer.Account||
                !ReferenceEquals(_store.State.AdventurePlayers[lease.Character],player)||player.Revision!=playerRevision||
                !ReferenceEquals(_store.State.Gameplay.Actors[lease.Character],actor)||actor.Revision!=actorRevision||
                player.CharacterGeneration!=lease.CharacterGeneration||!registry.IsPlayerConnectionCurrent(runtime,lease,lease.Link))
                throw new InvalidOperationException("mobile_female_equipment_publication_stale");
            var backing=registry.InspectPlayerBacking(runtime);
            if(!ReferenceEquals(backing.PlayerLifetime,lease.PlayerLifetime)||backing.PlayerAddress!=lease.PlayerAddress||
                backing.SlotGeneration!=runtime.SlotGeneration||registry.CaptureMetric(runtime).Resources.Hp<=0)
                throw new InvalidOperationException("mobile_female_equipment_publication_lifetime");
        };
    }
    private Action CaptureMobileFemaleEquipmentContact(Peer peer,FemaleEquipmentMenu menu)
    {
        if(!FemaleEquipmentContactCurrent(peer,menu))throw new InvalidOperationException("mobile_female_equipment_contact_changed");
        var proof=menu.Proof;var scope=peer.MobileWorld!;var runtime=scope.Runtime!;var registry=scope.Registry;
        var entry=_mobileOrdinaryMaps!.FindSource(MobileFemaleEquipmentCatalog.Supplier)!;
        var player=_store.State.AdventurePlayers[scope.Character];var actor=_store.State.Gameplay.Actors[scope.Character];
        return ()=>
        {
            double age=_time.GetElapsedTime(menu.Started,_time.GetTimestamp()).TotalSeconds;
            if(!Monitor.IsEntered(_gate)||!double.IsFinite(age)||age<0||age>=60||
                !ReferenceEquals(_mobileFemaleEquipmentContacts.GetValueOrDefault(peer.Id),menu)||
                !ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope,proof.Selection)||
                !ReferenceEquals(scope.PlayerConnection,proof.Lease)||proof.Lease.Retired||
                !ReferenceEquals(scope.Runtime,runtime)||!ReferenceEquals(scope.Registry,registry)||!registry.IsLive(runtime)||
                !ReferenceEquals(_mobileOrdinaryMaps?.FindSource(MobileFemaleEquipmentCatalog.Supplier),entry)||
                !ReferenceEquals(_store.State.AdventurePlayers[scope.Character],player)||
                !ReferenceEquals(_store.State.Gameplay.Actors[scope.Character],actor)||actor.Revision!=proof.ActorRevision)
                throw new InvalidOperationException("mobile_female_equipment_contact_changed");
            var npc=entry.Creature.Capture();var root=entry.Creature.InspectRuntime();
            if(!npc.Live||npc.IsDead||!root.Live||root.IsDead||!root.PoolResolvesSame||
                !ReferenceEquals(root.RootLifetime,proof.Root)||!ReferenceEquals(entry.CreationIdentity,proof.Creation)||
                !ReferenceEquals(npc.CreationIdentity,proof.Creation)||entry.LoadedWorld is not{IsRetired:false} world||world.Descriptor.MapId!=100||
                !ReferenceEquals(entry.PlayerRegistry,registry)||entry.Instance!=scope.Instance||npc.Instance!=scope.Instance||
                npc.Guid!=ObjGuid.Create(MobileFemaleEquipmentCatalog.Supplier,10)||!scope.OrdinaryEntries.Contains(entry)||!scope.Knows(MobileFemaleEquipmentCatalog.Supplier,entry.CreationIdentity))
                throw new InvalidOperationException("mobile_female_equipment_contact_changed");
            var metric=registry.CaptureMetric(runtime);var queue=registry.InspectMetricQueue(runtime);var point=metric.State.Position;
            double dx=point.X-npc.Position.X,dz=point.Z-npc.Position.Z;var mirror=MobileMetricStorePolicy.Mirror(point,scope.Map);
            if(metric.State.Moving||queue.PendingCount!=0||queue.RouteToken is not null||metric.Resources.Hp<=0||point!=proof.Position||
                !double.IsFinite(dx)||!double.IsFinite(dz)||dx*dx+dz*dz>4||player.Position!=mirror||actor.Map!=mirror.Map||actor.X!=mirror.ScriptX||actor.Y!=mirror.ScriptY)
                throw new InvalidOperationException("mobile_female_equipment_contact_changed");
        };
    }
    private MobileFemaleEquipmentState MobileFemaleEquipmentView(Peer peer,string requestId="",string code="",bool exposeContact=false)
    {
        if(peer.Character is not uint id||peer.MobileWorld is null||MobileFemaleEquipmentPolicy.Find(_store.State,id) is not{} owner)
            return new(){RequestId=requestId,Code="mobile_female_equipment_owner_required"};
        var player=_store.State.AdventurePlayers[id];var actor=_store.State.Gameplay.Actors[id];
        bool contact=exposeContact&&_mobileFemaleEquipmentContacts.TryGetValue(peer.Id,out var held)&&FemaleEquipmentContactCurrent(peer,held);
        var menu=contact?_mobileFemaleEquipmentContacts[peer.Id]:null;
        var rows=MobileFemaleEquipmentCatalog.Entries.Select(entry=>
        {
            var item=owner.Items.SingleOrDefault(x=>x.Type==entry.Type);var template=MobileFemaleEquipmentPolicy.Resolve(entry.Type);
            bool room=MobileFemaleEquipmentPolicy.HasCapacity(player.Inventory.FreeCells,player.Inventory.CurrentWeight,player.Inventory.MaximumWeight,template.Weight);
            return new MobileFemaleEquipmentStatus{Ordinal=entry.Ordinal,Type=entry.Type,Claimed=item is not null,
                CanClaim=contact&&AllBusinessSaved&&item is null&&room&&
                    !MobileWeaponSupplyPolicy.AllIdentifiers(_store.State).Any(x=>x.Guid==MobileFemaleEquipmentCatalog.WireGuid(id,entry.Ordinal)||x.Serial==MobileFemaleEquipmentCatalog.WireGuid(id,entry.Ordinal)),
                WireGuid=item?.Guid??0,Serial=item?.Serial??0,SourceInstanceId=item?.SourceInstanceId??0,SourceGeneration=item?.SourceGeneration??0,
                BagSlot=item is null?-2:MobileFemaleEquipmentPolicy.BagSlot(player.Inventory,item.SourceInstanceId)};
        }).ToArray();
        return new(){RequestId=requestId,CatalogVersion=MobileFemaleEquipmentCatalog.Version,CharacterId=id,Generation=player.CharacterGeneration,
            MovementSession=MobilePracticeSession(peer),PositionRevision=actor.Revision,PlayerRevision=player.Revision,InventoryRevision=owner.Revision,
            Enabled=MobileFemaleEquipmentEnabled&&peer.FemaleEquipmentAccepted,Saved=AllBusinessSaved,Items=rows,
            ContactToken=menu?.Token??"",ContactExpiresUnixMs=menu?.Expires??0,Code=code};
    }
    private void HandleMobileFemaleEquipment(Peer peer,Packet packet,string requestId)
    {
        if(!MobileFemaleEquipmentEnabled||!peer.FemaleEquipmentAccepted){peer.Close(MobileCloseReason.ProtocolInvalid);return;}
        bool accepted=false;string code="";
        try
        {
            if(packet.Opcode==MobileFemaleEquipmentOp.StateRequest)
            {
                _=Read<EmptyRequest>(packet);RetireMobileFemaleEquipment(peer);
                Send(peer,MobileFemaleEquipmentOp.State,MobileFemaleEquipmentView(peer,requestId));return;
            }
            if(MobileFemaleEquipmentAdmission(peer,true) is{} denied)throw new InvalidOperationException(denied);
            var view=MobileFemaleEquipmentView(peer);
            if(packet.Opcode==MobileFemaleEquipmentOp.Open)
            {
                RetireMobileFemaleEquipment(peer);var request=Read<MobileFemaleEquipmentOpenRequest>(packet);
                if(request.TargetNpc!=MobileFemaleEquipmentCatalog.Supplier||request.Generation!=view.Generation||request.MovementSession!=view.MovementSession||request.PositionRevision!=view.PositionRevision)
                    throw new InvalidOperationException("mobile_female_equipment_contact_stale");
                var proof=ResolveMobileFemaleEquipmentContact(peer);
                _mobileFemaleEquipmentContacts[peer.Id]=new(proof,Convert.ToHexString(RandomNumberGenerator.GetBytes(32)),view.MovementSession,_time.GetTimestamp(),checked(Now+60000));accepted=true;
            }
            else if(packet.Opcode==MobileFemaleEquipmentOp.Claim)
            {
                var request=Read<MobileFemaleEquipmentClaimRequest>(packet);var entry=MobileFemaleEquipmentCatalog.FindType(request.RequestedType);
                if(entry is null)throw new InvalidOperationException("mobile_female_equipment_type");
                if(MobileFemaleEquipmentPolicy.Find(_store.State,view.CharacterId)!.Items.Any(x=>x.Type==request.RequestedType))throw new InvalidOperationException("mobile_female_equipment_already_owned");
                if(request.TargetNpc!=MobileFemaleEquipmentCatalog.Supplier||request.Generation!=view.Generation||request.MovementSession!=view.MovementSession||
                    request.PositionRevision!=view.PositionRevision||request.ExpectedInventoryRevision!=view.InventoryRevision||
                    !_mobileFemaleEquipmentContacts.TryGetValue(peer.Id,out var menu)||request.ContactToken!=menu.Token||!FemaleEquipmentContactCurrent(peer,menu))
                    throw new InvalidOperationException("mobile_female_equipment_claim_stale");
                var validateOwner=CaptureMobileFemaleEquipmentOwner(peer);var validateContact=CaptureMobileFemaleEquipmentContact(peer,menu);
                var owner=MobileFemaleEquipmentPolicy.Find(_store.State,view.CharacterId);
                void Authority(){validateOwner();validateContact();if(!ReferenceEquals(owner,MobileFemaleEquipmentPolicy.Find(_store.State,view.CharacterId)))throw new InvalidOperationException("mobile_female_equipment_owner_changed");}
                var grant=new StoredFemaleEquipmentGrant{OperationId=Guid.NewGuid().ToString("N"),AcceptedMs=Now,MovementSession=view.MovementSession,
                    SourceNpc=MobileFemaleEquipmentCatalog.Supplier,SourceCreation=PracticeCreation(menu.Proof.Creation),ActorRevision=view.PositionRevision,
                    PlayerRevision=view.PlayerRevision,InventoryRevision=view.InventoryRevision};
                var inputs=MobileWeaponInstancePolicy.NewInputs(grant.AcceptedMs);
                _store.CommitMobileFemaleEquipment(view.CharacterId,view.Generation,next=>MobileFemaleEquipmentPolicy.StageClaim(next,view.CharacterId,entry.Type,grant,inputs),Authority);
                try
                {
                    if(!ReadyMobileFemaleEquipment(peer,out _))throw new InvalidOperationException("mobile_female_equipment_committed_owner_changed");
                    var item=MobileFemaleEquipmentPolicy.Bag(_store.State,view.CharacterId).Single(x=>x.Item.TypeId==entry.Type);
                    SendMobile(peer,MobileWorldCodec.EncodeInventoryCreate(new(1,item)));
                }
                catch{EnterMobileGlobalRecovery();throw;}
                RetireMobileFemaleEquipment(peer);accepted=true;
            }
            else throw new InvalidOperationException("mobile_female_equipment_opcode");
        }
        catch(Exception error) when(error is InvalidOperationException or InvalidDataException or OverflowException or IOException)
        {code=error.Message;if(_store.WholeTransitionUnpublished||_store.WholeTransitionReplacementAttempted)EnterMobileGlobalRecovery();}
        Send(peer,MobileFemaleEquipmentOp.Reply,new MobileFemaleEquipmentReply{RequestId=requestId,RequestOpcode=packet.Opcode,Accepted=accepted,Saved=AllBusinessSaved,Code=code,
            State=MobileFemaleEquipmentView(peer,code:code,exposeContact:accepted&&packet.Opcode==MobileFemaleEquipmentOp.Open)});
    }
    private bool ReplayMobileFemaleEquipment(Peer peer,Cached prior)
    {
        if(!MobileFemaleEquipmentOpcode(prior.Op))return false;
        // A replay never repeats original102 or resurrects a contact capability.
        RetireMobileFemaleEquipment(peer);
        foreach(var frame in prior.Frames)
        {
            ushort op=BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2));
            if(op==MobileFemaleEquipmentOp.State)
            {var old=WireJson.Decode<MobileFemaleEquipmentState>(frame.AsSpan(4));Send(peer,op,MobileFemaleEquipmentView(peer,old.RequestId));}
            else if(op==MobileFemaleEquipmentOp.Reply)
            {
                var old=WireJson.Decode<MobileFemaleEquipmentReply>(frame.AsSpan(4));
                Send(peer,op,new MobileFemaleEquipmentReply{RequestId=old.RequestId,RequestOpcode=prior.Op,Accepted=old.Accepted&&prior.Op==MobileFemaleEquipmentOp.Claim,
                    Saved=AllBusinessSaved,WasReplay=true,Code=prior.Op==MobileFemaleEquipmentOp.Open?"mobile_female_equipment_reopen_required":old.Code,
                    State=MobileFemaleEquipmentView(peer)});
            }
        }
        return true;
    }
    private bool HandleMobileFemaleEquipmentExchange(Peer peer,Packet packet)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_female_equipment_gate_required");
        try
        {
            var reader=new PacketReader(packet.Payload);uint source=reader.U32(),target=reader.U32();reader.EnsureEnd();
            if(MobileFemaleEquipmentAdmission(peer,true) is{} denial)throw new InvalidOperationException(denial);
            var scope=peer.MobileWorld!;int generation=_store.State.AdventurePlayers[scope.Character].CharacterGeneration;
            bool equip=packet.Opcode==98;var authority=CaptureMobileFemaleEquipmentOwner(peer);
            var slots=_store.CommitMobileFemaleEquipment(scope.Character,generation,next=>MobileFemaleEquipmentPolicy.StageSwap(next,scope.Character,source,target,equip),authority);
            try
            {
                if(!ReadyMobileFemaleEquipment(peer,out var current)||!ReferenceEquals(current,scope))throw new InvalidOperationException("mobile_female_equipment_committed_owner_changed");
                RetireMobileFemaleEquipment(peer);
                var swap=new PacketWriter();swap.I32(equip?1:0);swap.U32(equip?slots.Bag:slots.Equipment);swap.I32(equip?0:1);swap.U32(equip?slots.Equipment:slots.Bag);
                SendMobile(peer,new(106,swap.ToArray()));SendMobile(peer,new(equip?(ushort)99:(ushort)101,Array.Empty<byte>()));
                var reload=MobileWorldCodec.EncodeEquipmentReload(new(scope.Hero,MobileFemaleEquipmentPolicy.Equipped(_store.State,scope.Character)));
                SendMobile(peer,reload);
                PublishRemoteFemaleEquipment(peer,scope,reload);
            }
            catch{EnterMobileGlobalRecovery();throw;}
        }
        catch(Exception error) when(error is ProtocolException or InvalidDataException or OverflowException)
        {peer.Close(MobileCloseReason.ProtocolInvalid);}
        catch(InvalidOperationException)
        {if(_store.WholeTransitionUnpublished||_store.WholeTransitionReplacementAttempted)EnterMobileGlobalRecovery();else peer.Close();}
        catch(IOException){EnterMobileGlobalRecovery();}
        return true;
    }
}
