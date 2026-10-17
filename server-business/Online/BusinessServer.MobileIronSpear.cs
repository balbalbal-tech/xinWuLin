using System.Security.Cryptography;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Packet=Jianxia2.Shared.Packet;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private bool MobileIronSpearEnabled=>MobileCombatPracticeEnabled&&MobileEquipmentPreviewEnabled&&_mobileOptions?.EnableIronSpear==true;
    private bool MobileWeaponInstanceEnabled=>MobileWeaponSupplyEnabled&&_mobileOptions?.EnableWeaponInstance==true;
    private bool MobileWeaponSupplyEnabled=>MobileIronSpearEnabled&&_mobileOptions?.EnableWeaponSupply==true;
    private bool MobileWeaponSupplyAdmitted(Peer peer)=>MobileWeaponSupplyEnabled&&peer.WeaponSupplyAcceptedVersion==MobileWeaponSupplyCatalog.Version;
    private int AcceptWeaponSupplyVersion(Peer peer,int requested)
    {
        if(requested is not(0 or MobileWeaponSupplyCatalog.Version))throw new InvalidDataException("mobile_weapon_supply_version");
        return requested==MobileWeaponSupplyCatalog.Version&&peer.IronSpearAccepted&&MobileWeaponSupplyEnabled?MobileWeaponSupplyCatalog.Version:0;
    }
    private readonly Dictionary<long,MobilePracticeLesson> _mobileIronSpearContacts=[];
    private static bool MobileIronSpearOpcode(ushort op)=>op is MobileIronSpearOp.StateRequest or MobileIronSpearOp.Open or MobileIronSpearOp.Claim;
    private void RetireMobileIronSpear(Peer peer)=>_mobileIronSpearContacts.Remove(peer.Id);
    private string? MobileIronSpearAdmission(Peer peer)
    {
        if(!MobileIronSpearEnabled||!peer.IronSpearAccepted||peer.Character is not uint id||
            !_store.State.AdventurePlayers.TryGetValue(id,out var player)||!_store.State.MobileEquipmentPreviews.ContainsKey(id))return "mobile_iron_spear_disabled_or_owner";
        if(MobileWeaponSupplyEnabled&&!MobileWeaponSupplyAdmitted(peer))return "mobile_weapon_supply_capability_required";
        if(MobileWeaponInstanceEnabled&&!peer.WeaponInstanceAccepted)return "mobile_weapon_instance_capability_required";
        if(MobilePlayerIsDead(peer))return "mobile_player_dead";
        if(_store.State.Gameplay.Actors[id].Level<1)return "mobile_iron_spear_requires_source_level1";
        return MobileManualGrowthAdmission(peer,new(id,player.CharacterGeneration,peer.Account!,peer.Id),true);
    }
    // Validate captured synchronous publication without re-entering general admission
    // while Store deliberately holds an unpublished whole transition.
    private Action CaptureMobileIronSpearOwner(Peer peer)
    {
        if(!ReadyRemoteRecipient(peer,out var scope)||scope.Runtime is not {} runtime||scope.PlayerConnection is not {} lease)
            throw new InvalidOperationException("mobile_iron_spear_live_owner");
        var registry=scope.Registry;var player=_store.State.AdventurePlayers[lease.Character];var actor=_store.State.Gameplay.Actors[lease.Character];
        long playerRevision=player.Revision,actorRevision=actor.Revision;
        return ()=>
        {
            if(!Monitor.IsEntered(_gate)||_disposed||_stop.IsCancellationRequested||peer.Stop.IsCancellationRequested||peer.IsClosing||
                !peer.IronSpearAccepted||MobileWeaponInstanceEnabled&&!peer.WeaponInstanceAccepted||MobileWeaponSupplyEnabled&&!MobileWeaponSupplyAdmitted(peer)||!HasLiveIdentity(peer)||peer.TravelTerminal||lease.Retired||!ReferenceEquals(lease.Host,this)||
                !_selected.TryGetValue(lease.Character,out var owner)||owner!=peer.Id||
                !_peers.TryGetValue(peer.Id,out var actual)||!ReferenceEquals(actual,peer)||
                !ReferenceEquals(peer.MobileWorld,scope)||peer.WholeSelectionEpoch!=lease.SelectionEpoch||peer.Character!=lease.Character||
                !ReferenceEquals(scope.PlayerConnection,lease)||lease.Link<0||lease.Link>=_mobilePlayerLinks.Length||!ReferenceEquals(_mobilePlayerLinks[lease.Link],lease)||
                !ReferenceEquals(scope.Registry,registry)||!ReferenceEquals(scope.Runtime,runtime)||
                !_store.State.Characters.TryGetValue(lease.Character,out var owned)||owned.Account!=peer.Account||
                !ReferenceEquals(_store.State.AdventurePlayers[lease.Character],player)||player.Revision!=playerRevision||
                !ReferenceEquals(_store.State.Gameplay.Actors[lease.Character],actor)||actor.Revision!=actorRevision||
                player.CharacterGeneration!=lease.CharacterGeneration||!registry.IsPlayerConnectionCurrent(runtime,lease,lease.Link))
                throw new InvalidOperationException("mobile_iron_spear_publication_stale");
            var backing=registry.InspectPlayerBacking(runtime);
            if(!ReferenceEquals(backing.PlayerLifetime,lease.PlayerLifetime)||backing.PlayerAddress!=lease.PlayerAddress||
                backing.SlotGeneration!=runtime.SlotGeneration||registry.CaptureMetric(runtime).Resources.Hp<=0)
                throw new InvalidOperationException("mobile_iron_spear_publication_lifetime");
        };
    }
    private MobileIronSpearState MobileIronSpearView(Peer peer,string requestId="",string code="")
    {
        if(peer.Character is not uint id||peer.MobileWorld is null||!_store.State.MobileEquipmentPreviews.TryGetValue(id,out var preview))
            return new(){RequestId=requestId,Code="mobile_iron_spear_owner_required"};
        var player=_store.State.AdventurePlayers[id];var actor=_store.State.Gameplay.Actors[id];
        var spear=MobileIronSpearPolicy.Find(_store.State,id);string session=MobilePracticeSession(peer);
        bool contact=_mobileIronSpearContacts.TryGetValue(peer.Id,out var menu)&&menu.Session==session&&
            _time.GetElapsedTime(menu.Started,_time.GetTimestamp()).TotalSeconds is >=0 and <60;
        if(contact)try{contact=SameMobileStarter261(menu!.Proof,ResolveMobileStarter261(peer));}catch(InvalidOperationException){contact=false;}
        bool identity=id is >0 and <0x40000000u;
        int catalogVersion=MobileWeaponSupplyAdmitted(peer)?MobileWeaponSupplyCatalog.Version:0;
        var supplies=MobileWeaponSupplyPolicy.Find(_store.State,id);
        var rows=catalogVersion==0?null:MobileWeaponSupplyCatalog.Entries.Select(entry=>
        {
            var item=MobileWeaponSupplyPolicy.Find(_store.State,id,entry.Type);
            return new MobileWeaponSupplyStatus{Ordinal=entry.Ordinal,Type=entry.Type,Claimed=item is not null,WireGuid=item?.Guid??0,BagSlot=item?.BagSlot??-2,
                CanClaim=MobileIronSpearAdmission(peer) is null&&contact&&item is null&&preview.Bag[6]==0&&preview.Bag[7]==0&&
                    MobileEquipmentExchangePolicy.FreeBagCell(_store.State,id)>=0&&MobileIronSpearPolicy.GuidAvailable(_store.State,MobileWeaponSupplyCatalog.WireGuid(id,entry.Ordinal))};
        }).ToArray();
        return new(){RequestId=requestId,SupplyCatalogVersion=catalogVersion,SupplyRevision=catalogVersion==0?0:supplies?.Revision??0,Supplies=rows,CharacterId=id,Generation=player.CharacterGeneration,MovementSession=session,
            PositionRevision=actor.Revision,PreviewRevision=preview.Revision,SpearRevision=spear?.Revision??0,
            Enabled=MobileIronSpearEnabled&&peer.IronSpearAccepted,Saved=AllBusinessSaved,Claimed=spear is not null,
            WireGuid=spear?.Guid??0,BagSlot=spear?.BagSlot??-2,ContactToken=contact?menu!.Token:"",ContactExpiresUnixMs=contact?menu!.Expires:0,Code=code,
            CanClaim=MobileIronSpearAdmission(peer) is null&&contact&&spear is null&&identity&&preview.Bag[6]==0&&preview.Bag[7]==0&&
                MobileIronSpearPolicy.FreeBagCell(_store.State,id)>=0&&MobileIronSpearPolicy.GuidAvailable(_store.State,MobileIronSpearPolicy.WireGuid(id))};
    }
    private void HandleMobileIronSpear(Peer peer,Packet packet,string requestId)
    {
        if(!MobileIronSpearEnabled||!peer.IronSpearAccepted||MobileWeaponInstanceEnabled&&!peer.WeaponInstanceAccepted||MobileWeaponSupplyEnabled&&!MobileWeaponSupplyAdmitted(peer)){peer.Close(MobileCloseReason.ProtocolInvalid);return;}
        bool accepted=false;string code="";
        try
        {
            if(packet.Opcode==MobileIronSpearOp.StateRequest)
            {_=Read<EmptyRequest>(packet);Send(peer,MobileIronSpearOp.State,MobileIronSpearView(peer,requestId));return;}
            if(MobileIronSpearAdmission(peer) is {} denied)throw new InvalidOperationException(denied);
            var view=MobileIronSpearView(peer);
            if(packet.Opcode==MobileIronSpearOp.Open)
            {
                var request=Read<MobileIronSpearOpenRequest>(packet);
                if(request.Generation!=view.Generation||request.MovementSession!=view.MovementSession||request.PositionRevision!=view.PositionRevision)
                    throw new InvalidOperationException("mobile_iron_spear_contact_stale");
                var proof=ResolveMobileStarter261(peer);
                _mobileIronSpearContacts[peer.Id]=new(proof,Convert.ToHexString(RandomNumberGenerator.GetBytes(32)),view.MovementSession,
                    _store.State.AdventurePlayers[view.CharacterId].Revision,_time.GetTimestamp(),checked(Now+60000));accepted=true;
            }
            else if(packet.Opcode==MobileIronSpearOp.Claim)
            {
                var request=Read<MobileIronSpearClaimRequest>(packet);
                uint type=request.RequestedType==0?MobileIronSpearPolicy.Type:request.RequestedType;
                bool supplemental=type!=MobileIronSpearPolicy.Type;
                if(supplemental&&(!MobileWeaponSupplyAdmitted(peer)||MobileWeaponSupplyCatalog.FindType(type) is null))throw new InvalidOperationException("mobile_weapon_supply_type_or_capability");
                var selected=supplemental?view.Supplies?.SingleOrDefault(x=>x.Type==type):null;
                if(supplemental?selected?.Claimed==true:view.Claimed)throw new InvalidOperationException(supplemental?"mobile_weapon_supply_already_owned":"mobile_iron_spear_already_owned");
                if(!(supplemental?selected?.CanClaim==true:view.CanClaim)||MobileWeaponSupplyAdmitted(peer)&&request.ExpectedSupplyRevision!=view.SupplyRevision||request.Generation!=view.Generation||request.MovementSession!=view.MovementSession||
                    request.PositionRevision!=view.PositionRevision||request.ExpectedPreviewRevision!=view.PreviewRevision||request.ContactToken!=view.ContactToken)
                    throw new InvalidOperationException("mobile_iron_spear_claim_stale");
                var menu=_mobileIronSpearContacts[peer.Id];
                var validateContact=CaptureMobilePracticeContactValidator(peer,menu,()=>_mobileIronSpearContacts.GetValueOrDefault(peer.Id));
                var validateOwner=CaptureMobileIronSpearOwner(peer);
                var supplyOwner=MobileWeaponSupplyPolicy.Find(_store.State,view.CharacterId);
                void ValidateOwner()
                {
                    validateOwner();
                    if(_store.State.MobileEquipmentPreviews[view.CharacterId].Revision!=view.PreviewRevision)throw new InvalidOperationException("mobile_iron_spear_owner_changed");
                    if(!ReferenceEquals(supplyOwner,MobileWeaponSupplyPolicy.Find(_store.State,view.CharacterId)))throw new InvalidOperationException("mobile_weapon_supply_owner_changed");
                    validateContact();
                }
                var grant=new MobileIronSpearGrant(Guid.NewGuid().ToString("N"),Now,view.MovementSession,24849,PracticeCreation(menu.Proof.Creation),
                    view.PositionRevision,_store.State.AdventurePlayers[view.CharacterId].Revision,view.PreviewRevision);
                var instanceInputs=MobileWeaponInstanceEnabled?MobileWeaponInstancePolicy.NewInputs(grant.AcceptedMs):null;
                _store.CommitMobileIronSpear(view.CharacterId,view.Generation,next=>{if(supplemental)MobileWeaponSupplyPolicy.StageClaim(next,view.CharacterId,view.Generation,type,grant);else MobileIronSpearPolicy.StageClaim(next,view.CharacterId,view.Generation,grant);if(instanceInputs is {} inputs)MobileWeaponInstancePolicy.StageClaim(next,view.CharacterId,type,grant,inputs);return true;},ValidateOwner);
                try
                {
                    var item=MobileEquipmentExchangePolicy.Bag(_store.State,view.CharacterId).SingleOrDefault(x=>x.Item.TypeId==type)??throw new InvalidOperationException("mobile_weapon_supply_committed_item_missing");
                    SendMobile(peer,MobileWorldCodec.EncodeInventoryCreate(new(1,item)));
                }
                catch{EnterMobileGlobalRecovery();throw;}
                _mobileIronSpearContacts.Remove(peer.Id);accepted=true;
            }
            else throw new InvalidOperationException("mobile_iron_spear_opcode");
        }
        catch(Exception error) when(error is InvalidOperationException or InvalidDataException or OverflowException or IOException)
        {code=error.Message;if(_store.WholeTransitionUnpublished)EnterMobileGlobalRecovery();}
        Send(peer,MobileIronSpearOp.Reply,new MobileIronSpearReply{RequestId=requestId,RequestOpcode=packet.Opcode,Accepted=accepted,
            Saved=AllBusinessSaved,Code=code,State=MobileIronSpearView(peer,code:code)});
    }
    private bool HandleMobileIronSpearEquipment(Peer peer,Packet packet,uint sourceSlot,uint targetSlot,bool equip)
    {
        if(peer.Character is not uint id||!MobileEquipmentExchangePolicy.HasOwner(_store.State,id))return false;
        if(MobileWeaponSupplyEnabled&&!MobileWeaponSupplyAdmitted(peer))throw new InvalidDataException("mobile_weapon_supply_capability_required");
        if(MobileWeaponInstanceEnabled&&!peer.WeaponInstanceAccepted)throw new InvalidDataException("mobile_weapon_instance_capability_required");
        if(!MobileIronSpearEnabled||!peer.IronSpearAccepted)throw new InvalidDataException("mobile_iron_spear_capability_required");
        if(!ReadyRemoteRecipient(peer,out var scope)||scope.Runtime is null)throw new InvalidDataException("mobile_iron_spear_live_owner");
        int generation=_store.State.AdventurePlayers[id].CharacterGeneration;
        var Authority=CaptureMobileIronSpearOwner(peer);
        var slots=_store.CommitMobileIronSpear(id,generation,next=>MobileIronSpearPolicy.StageSwap(next,id,sourceSlot,targetSlot,equip),Authority);
        try
        {
            Authority();var swap=new PacketWriter();swap.I32(equip?1:0);swap.U32(equip?slots.Bag:slots.Equipment);swap.I32(equip?0:1);swap.U32(equip?slots.Equipment:slots.Bag);
            SendMobile(peer,new(106,swap.ToArray()));SendMobile(peer,new(equip?(ushort)99:(ushort)101,Array.Empty<byte>()));
            var reload=MobileWorldCodec.EncodeEquipmentReload(new(scope.Hero,MobileIronSpearPolicy.Equipped(_store.State,id)));SendMobile(peer,reload);
            foreach(var recipient in _peers.Values)
            {
                if(ReferenceEquals(recipient,peer)||!ReadyRemoteRecipient(recipient,out var observer)||!observer.EquipmentPreview||observer.Instance!=scope.Instance||
                    !observer.KnownPlayers.TryGetValue(id,out var known)||!ReferenceEquals(known,scope))continue;
                SendMobile(recipient,reload);
            }
        }
        catch{EnterMobileGlobalRecovery();throw;}
        return true;
    }
}
