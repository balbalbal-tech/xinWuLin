using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    internal void RunOrdinaryCraftingControllerAcceptance()
    {
        int checks=0;void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);checks++;GD.Print("PASS CRAFTING_BOUNDARY "+name);}
        var recipe=new OrdinaryCraftingRecipe(1,"窝头",1,"家传技艺",1,1,2,0,3000,54,"unknown",1,1,1,0,999);
        var before=new OrdinaryCraftingState(4,2,30,30,true,"new-test",1,100,100,0,100,true,"",recipe,null,null);
        var after=before with{ActorRevision=31,PlayerRevision=31,Stamina=98,AvailableStamina=98,ReservedStamina=2,CanStart=false,Pending=new("owned",1000,4000),LastReceipt=new("owned","pending","",0)};
        var reply=new OrdinaryCraftingReply{RequestId="owned",RequestOpcode=OrdinaryCraftingOp.Start,Accepted=true,Saved=true,State=after};
        void Setup()
        {
            _pending.Clear();_selected=4;_authenticated=true;_inAdventure=true;_leaving=false;
            _cachedBusinessState=new(){CharacterId=4,Generation=2,Revision=30,Level=1};_ui.ShowAdventureWorld(_cachedBusinessState);
            _ordinaryGrowthCharacter=4;_ordinaryGrowthGeneration=2;_ordinaryGrowthConnection=_connectionGeneration;_ordinaryGrowthAuthentication=_authenticationGeneration;
            _ordinaryGrowthActorRevision=30;_ordinaryGrowthPlayerRevision=30;_ordinaryCraftingState=before;_craftingConfirmed=true;
            _pendingOrdinaryCrafting=new("owned",OrdinaryCraftingOp.Start,_connectionGeneration,_authenticationGeneration,4,2,new EmptyRequest{RequestId="owned"},Time.GetTicksMsec());
            _pending.Add("owned",new(OrdinaryCraftingOp.Start,_connectionGeneration,_authenticationGeneration,4));
        }
        void Inject(OrdinaryCraftingReply r,ushort op=OrdinaryCraftingOp.Reply)=>HandleOrdinaryCraftingPacket(new(op,WireJson.Encode(r)));
        Setup();var held=_pendingOrdinaryCrafting;SendOrdinaryCrafting(OrdinaryCraftingOp.Start);SendOrdinaryCrafting(OrdinaryCraftingOp.Cancel);Check(ReferenceEquals(held,_pendingOrdinaryCrafting)&&_pending.Count==1,"repeated_clicks_never_queue_extra_intents");
        Setup();Inject(reply);Check(_ordinaryCraftingState==after&&_pendingOrdinaryCrafting is null,"owned_reply_commits_server_pending");
        Inject(reply);Check(_ordinaryCraftingState==after&&_pendingOrdinaryCrafting is null,"duplicate_reply_cannot_reacquire");
        foreach(var bad in new[]{reply with{RequestId="foreign"},reply with{RequestOpcode=OrdinaryCraftingOp.Cancel},reply with{State=after with{CharacterId=8}},reply with{State=after with{Generation=3}}})
        {Setup();Inject(bad);Check(_ordinaryCraftingState==before&&_pendingOrdinaryCrafting is not null,"foreign_reply_rejected_"+checks);}
        Setup();_connectionGeneration++;Inject(reply);Check(_ordinaryCraftingState==before,"old_connection_rejected");
        Setup();_authenticationGeneration++;Inject(reply);Check(_ordinaryCraftingState==before,"old_authentication_rejected");
        Setup();Inject(reply with{State=after with{ActorRevision=29,PlayerRevision=29}});Check(_ordinaryCraftingState==before&&_pendingOrdinaryCrafting is null,"matching_stale_reply_resolves_without_rollback");
        Setup();Inject(reply with{RequestId="",RequestOpcode=OrdinaryCraftingOp.Changed},OrdinaryCraftingOp.Changed);Check(_ordinaryCraftingState==after&&_pendingOrdinaryCrafting is not null,"changed_does_not_unlock_owned_request");
        Inject(reply with{RequestId="",RequestOpcode=OrdinaryCraftingOp.Changed,State=before with{ActorRevision=31,PlayerRevision=31}},OrdinaryCraftingOp.Changed);Check(_ordinaryCraftingState==after,"same_revision_contradiction_rejected");
        Setup();RetireAdventure();Inject(reply);Check(_ordinaryCraftingState is null&&_pendingOrdinaryCrafting is null,"retired_scene_stays_retired");
        Check(!OrdinaryCraftingEnvelope.TryReply(new(OrdinaryCraftingOp.Reply,WireJson.Encode(reply with{State=after with{AvailableStamina=100}})),out _),"inconsistent_stamina_rejected");
        Check(!OrdinaryCraftingEnvelope.TryReply(new(OrdinaryCraftingOp.Changed,WireJson.Encode(reply)),out _),"malformed_changed_identity_rejected");
        Check(OrdinaryCraftingEnvelope.Valid(before with{Adopted=false}),"bounded_new_initial_adoption_allowed");
        GD.Print("CRAFTING_BOUNDARY_PASS checks="+checks);
    }
}
