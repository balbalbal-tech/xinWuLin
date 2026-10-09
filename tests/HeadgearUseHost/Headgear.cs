using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.Headgear;
using Jianxia2.Shared;
internal sealed partial class StarterTownSuite
{
    private async Task HeadgearJourney(string gender,string save,AuthRequest credentials,uint id,long clock)
    {
        StarterHeadgearRequest intent=null!;long capId=0;string inventory="";
        await using(var f=new TrainingHostFixture(root,maps,save,initialClockTicks:clock))
        {
            await f.Host.StartAsync();await using var c=await f.Login(credentials);await TrainingHostFixture.Select(c,id);
            var p=f.Host.Store.State.AdventurePlayers[id];
            Check(p.HeadgearUse is null,"legacy genuine281 reward remains unopened before explicit use");
            long bag=p.NoviceHunting!.Completions[281].GrantedItem;
            long preUseLoaf=await CraftActualLoaf(f,c,id);
            LegacyHeadgearCompatibility(f,id);
            await WalkNpc(f,c,"storage");var storage=await StorageOpen(c);
            storage=await Transfer(f,c,StorageIntent(storage,bag,true));
            async Task<StarterHeadgearRequest> Intent()
            {
                var story=await StoryState(c);return new(){RequestId=Guid.NewGuid().ToString("N"),OperationId=Guid.NewGuid().ToString("N"),
                    Session=story.InventoryContext!.Session,ExpectedRevision=story.State!.Revision,ExpectedActorRevision=f.Host.Store.State.Gameplay.Actors[id].Revision,InstanceId=bag,ItemGeneration=1};
            }
            await Reject(f,c,StarterStoryOp.UseHeadgear,await Intent(),"headgear_item_not_in_bag");
            storage=await StorageOpen(c);await Transfer(f,c,StorageIntent(storage,bag,false));
            var q=await Intent();await Reject(f,c,StarterStoryOp.UseHeadgear,q with{ItemGeneration=2},"headgear_request_invalid");
            q=await Intent();await Reject(f,c,StarterStoryOp.UseHeadgear,q with{ExpectedActorRevision=q.ExpectedActorRevision-1},"headgear_actor_revision_stale");
            q=await Intent();await Reject(f,c,StarterStoryOp.UseHeadgear,q with{InstanceId=1},"headgear_owned_reward_required");
            q=await Intent();await Reject(f,c,StarterStoryOp.UseHeadgear,q with{Session="forged"},"starter_inventory_session_stale");
            // Only copied negative live objects are changed; the refused staged
            // adoption must leave the already committed save byte-identical.
            foreach(long target in new[]{p.CityTour!.Completions[Jianxia2.BusinessHost.CityTour.CityTourPolicy.FirstTask(p.Gender)].ItemInstanceId,preUseLoaf})
            {
                q=await Intent();var originalItem=p.Inventory.Items[target];
                var damaged=JsonSerializer.Deserialize<StoredAdventureItem>(JsonSerializer.Serialize(originalItem,BusinessStore.Json),BusinessStore.Json)!;RetypeUnknown(damaged);
                await MutateNegative(f,c,()=>p.Inventory.Items[target]=damaged);
                try{await Reject(f,c,StarterStoryOp.UseHeadgear,q,"starter_admission_failed");Check(p.HeadgearUse is null,"retyped issuance cannot adopt headgear domain");}
                finally{await MutateNegative(f,c,()=>p.Inventory.Items[target]=originalItem);}
            }
            // Negative-only capacity fault: restore before positive acceptance.
            q=await Intent();int maximum=p.Inventory.MaximumWeight;
            await MutateNegative(f,c,()=>p.Inventory.MaximumWeight=(int)p.Inventory.CurrentWeight);
            try{await Reject(f,c,StarterStoryOp.UseHeadgear,q,"starter_state_invalid");}
            finally{await MutateNegative(f,c,()=>p.Inventory.MaximumWeight=maximum);}
            q=await Intent();await SaveFailure(f,c,StarterStoryOp.UseHeadgear,q);
            Check(p.HeadgearUse is null&&p.Inventory.Items.ContainsKey(bag),"checkpoint failure neither consumes nor issues");
            intent=q with{RequestId=Guid.NewGuid().ToString("N")};long cash=f.Host.Store.State.Gameplay.Actors[id].Economy!.Cash!.Value,exp=p.Experience,next=p.Inventory.NextInstanceId;
            int cell=p.Inventory.BagSlots.IndexOf(bag),count=p.Inventory.Items.Count;long weight=p.Inventory.CurrentWeight;
            var used=await Story(c,StarterStoryOp.UseHeadgear,intent);
            Check(used.Accepted&&used.Saved&&!used.WasReplay,"explicit earned-bag use durable:"+used.Code);
            capId=next;Check(p.HeadgearUse is{}&&p.HeadgearUse.GrantedInstanceId==next&&!p.Inventory.Items.ContainsKey(bag)&&p.Inventory.Items.Count==count&&p.Inventory.BagSlots[cell]==next&&p.Inventory.NextInstanceId==next+1,"one actual bag consumed to one new canonical instance, same cell");
            Check(HeadgearPolicy.IsCap(p.Inventory.Items[next],gender=="male"?2:38)&&p.Inventory.CurrentWeight==weight+5,"fixed allowed appearance output and source base weight");
            Check(p.Experience==exp&&f.Host.Store.State.Gameplay.Actors[id].Economy!.Cash==cash&&p.Inventory.Equipment.Values.All(x=>x!=next),"no reward money, EXP, autoequip or secondary inventory");
            Check(p.HeadgearUse!.SourceAddItemArguments.SequenceEqual(HeadgearPolicy.SourceVector(gender=="male"?2:38)),"eleven source args retained solely as provenance");
            string before=f.StateJson();var replay=await Story(c,StarterStoryOp.UseHeadgear,intent with{RequestId=Guid.NewGuid().ToString("N")});
            Check(replay.Accepted&&replay.WasReplay&&replay.Effects.Count==0&&before==f.StateJson(),"durable operation replay does not consume or reward again");
            await Reject(f,c,StarterStoryOp.UseHeadgear,intent with{RequestId=Guid.NewGuid().ToString("N"),InstanceId=next},"headgear_operation_conflict");
            await Reject(f,c,StarterStoryOp.UseHeadgear,intent with{RequestId=Guid.NewGuid().ToString("N"),OperationId=Guid.NewGuid().ToString("N")},"headgear_already_used");
            storage=await StorageOpen(c);Check(storage.Depositable.Any(i=>i.InstanceId==next),"exact already-issued NEW fixed cap admitted by original storage projection");
            HeadgearTampering(f,id);
            long postUseLoaf=await CraftActualLoaf(f,c,id); // Future genuine issuance must remain admissible after the new domain.
            HeadgearConservation(f,id,gender);
            // The issuer binding also admits actual retained rewards/products in
            // either canonical location after adoption, without a second inventory.
            foreach(long target in new[]{p.CityTour!.Completions[Jianxia2.BusinessHost.CityTour.CityTourPolicy.FirstTask(p.Gender)].ItemInstanceId,postUseLoaf})
            {
                storage=await StorageOpen(c);storage=await Transfer(f,c,StorageIntent(storage,target,true));
                storage=await Transfer(f,c,StorageIntent(storage,target,false));
            }
            BusinessStore.Validate(f.Host.Store.State);clock=f.Clock.GetTimestamp();inventory=JsonSerializer.Serialize(p.Inventory,BusinessStore.Json);
        }
        await using(var f=new TrainingHostFixture(root,maps,save,initialClockTicks:clock))
        {
            await f.Host.StartAsync();await using var c=await f.Login(credentials);await TrainingHostFixture.Select(c,id);
            string before=f.StateJson();var replay=await Story(c,StarterStoryOp.UseHeadgear,intent with{RequestId=Guid.NewGuid().ToString("N")});
            Check(replay.Accepted&&replay.WasReplay&&before==f.StateJson(),"cold reconnect replay reauthorizes new owner without repeat grant");
            Check(JsonSerializer.Serialize(f.Host.Store.State.AdventurePlayers[id].Inventory,BusinessStore.Json)==inventory&&replay.State!.Items.Any(i=>i.InstanceId==capId),"cold production projection and sole inventory preserved");
        }
        await HeadgearStorageJourney(gender,save,credentials,id,clock,intent,capId);
        File.WriteAllText(Path.Combine(report,"headgear-"+gender+".json"),JsonSerializer.Serialize(new{passed=true,gender,appearance=gender=="male"?1011:10212,particular=gender=="male"?2:38,policy=HeadgearPolicy.Id,actualTask281Bag=true,bagSeeded=false,coldReplay=true,sourceBodyBridge=false,equipment=false,visualRestoration=false},new JsonSerializerOptions{WriteIndented=true}));
    }
    private void HeadgearTampering(TrainingHostFixture f,uint id)
    {
        string original=f.StateJson();
        void Damaged(Action<StoredAdventurePlayer> mutate,string label)
        {
            var s=JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)!;mutate(s.AdventurePlayers[id]);bool rejected=false;
            try{BusinessStore.Validate(s);}catch(InvalidDataException){rejected=true;}Check(rejected,"cold headgear rejection:"+label);
        }
        Damaged(p=>p.HeadgearUse=null,"missing use receipt");
        Damaged(p=>p.HeadgearUse!.Version=2,"unknown domain version");
        Damaged(p=>p.HeadgearUse!.Particular=20,"unadmitted male2");
        Damaged(p=>p.HeadgearUse!.AppearanceId=10213,"unknown appearance");
        Damaged(p=>p.HeadgearUse!.CharacterId++,"changed ownership");
        Damaged(p=>p.HeadgearUse!.SourceAddItemArguments[6]=0,"changed original call provenance");
        Damaged(p=>p.HeadgearUse!.BaseOuterDefense=24,"invented modifier");
        Damaged(p=>p.HeadgearUse!.ExpectedPlayerRevision=p.NoviceHunting!.Completions[281].Revision-1,"use before source issuance");
        Damaged(p=>p.Inventory.NextInstanceId++,"new domain issuance hole");
        Damaged(p=>{var r=p.HeadgearUse!;p.Inventory.Items.Add(r.Consumed.InstanceId,r.Consumed);p.Inventory.BagSlots[p.Inventory.BagSlots.IndexOf(0)]=r.Consumed.InstanceId;},"bag resurrection");
        Damaged(p=>p.Inventory.Items[p.HeadgearUse!.GrantedInstanceId].Weight=0,"cap metadata altered");
        Damaged(p=>p.Inventory.Items.Remove(p.HeadgearUse!.GrantedInstanceId),"missing granted cap");
    }
}
