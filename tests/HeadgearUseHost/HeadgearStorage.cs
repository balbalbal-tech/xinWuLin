using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.Headgear;
using Jianxia2.BusinessHost.OrdinaryStorage;
using Jianxia2.Shared;

internal sealed partial class StarterTownSuite
{
    private async Task HeadgearStorageJourney(string gender,string save,AuthRequest credentials,uint id,long clock,StarterHeadgearRequest use,long cap)
    {
        OrdinaryStorageRequest deposit=null!,withdraw=null!;string issued="",preserved="";long revision=0;int birthChecks=0;
        await using(var f=new TrainingHostFixture(root,maps,save,initialClockTicks:clock))
        {
            await f.Host.StartAsync();await using var c=await f.Login(credentials);await TrainingHostFixture.Select(c,id);
            var p=f.Host.Store.State.AdventurePlayers[id];var state=await StorageOpen(c);
            Check(state.Depositable.Count(i=>i.InstanceId==cap)==1&&p.Inventory.Equipment.Values.All(i=>i!=cap),"NEW fixed issued cap alone is deposit eligible and unequipped");
            issued=JsonSerializer.Serialize(p.HeadgearUse,BusinessStore.Json);preserved=Preserved(f,id);
            HeadgearStorageTampering(f,id,false);
            await HeadgearStorageAdmission(f,c,id,cap);
            state=await StorageOpen(c);
            foreach(var q in new[]{StorageIntent(state,cap,true) with{ItemGeneration=2},StorageIntent(state,cap,true) with{Quantity=2},StorageIntent(state,cap,true) with{Generation=state.Generation+1}})
                await Reject(f,c,OrdinaryStorageOp.Transfer,q,"storage_request_invalid");
            await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,cap,true) with{Session="other-owner"},"storage_session_stale");
            await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,cap,true) with{ExpectedActorRevision=state.ActorRevision-1},"storage_revision_stale");
            await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,cap,true) with{ExpectedPlayerRevision=state.PlayerRevision-1},"storage_revision_stale");
            if(gender=="male")await StorageOwnerBoundaries(f,c,credentials,id,state,cap);
            state=await StorageOpen(c);deposit=StorageIntent(state,cap,true);
            await f.Fault(c,true);try{await Reject(f,c,OrdinaryStorageOp.Transfer,deposit,"storage_save_failed");}finally{await f.Fault(c,false);}
            state=await Transfer(f,c,deposit);
            Check(Preserved(f,id)==preserved&&JsonSerializer.Serialize(p.HeadgearUse,BusinessStore.Json)==issued,"deposit preserves issuer and complete fixed-cap birth receipt");birthChecks++;
            Check((await StoryState(c)).State!.Items.All(i=>i.InstanceId!=cap),"stored cap omitted from ordinary bag projection");
            await CapReplay(f,c,deposit);await Reject(f,c,OrdinaryStorageOp.Transfer,deposit with{Deposit=false},"request_id_payload_conflict","storage_request_id_conflict");
            string before=f.StateJson();byte[] bytes=File.ReadAllBytes(f.StoreFile);
            var used=await Story(c,StarterStoryOp.UseHeadgear,use with{RequestId=Guid.NewGuid().ToString("N")});
            Check(used.Accepted&&used.WasReplay&&used.Effects.Count==0&&f.StateJson()==before&&bytes.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"stored cap use replay never materializes second cap or bag");
            await Reject(f,c,StarterStoryOp.UseHeadgear,use with{RequestId=Guid.NewGuid().ToString("N"),OperationId=Guid.NewGuid().ToString("N")},"headgear_already_used");
            HeadgearStorageTampering(f,id,true);
            clock=f.Clock.GetTimestamp();revision=p.Revision;
        }
        await using(var f=new TrainingHostFixture(root,maps,save,initialClockTicks:clock))
        {
            await f.Host.StartAsync();await using var c=await f.Login(credentials);await TrainingHostFixture.Select(c,id);
            var p=f.Host.Store.State.AdventurePlayers[id];Check(p.Revision==revision&&p.Inventory.StorageSlots!.Contains(cap)&&!p.Inventory.BagSlots.Contains(cap)&&Preserved(f,id)==preserved,"cold load retains exact stored cap and all unrelated player facts");
            Check(JsonSerializer.Serialize(p.HeadgearUse,BusinessStore.Json)==issued,"cold stored cap retains exact born revisions and original eleven unknown AddItem arguments");birthChecks++;
            await CapReplay(f,c,deposit);Interlocked.Increment(ref coldStorageReplays);
            string beforeUseReplay=f.StateJson();byte[] beforeUseBytes=File.ReadAllBytes(f.StoreFile);
            var repeatedUse=await Story(c,StarterStoryOp.UseHeadgear,use with{RequestId=Guid.NewGuid().ToString("N")});
            Check(repeatedUse.Accepted&&repeatedUse.WasReplay&&repeatedUse.Effects.Count==0&&f.StateJson()==beforeUseReplay&&beforeUseBytes.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"cold stored exact use replay preserves sole cap and every durable byte");
            await Reject(f,c,OrdinaryStorageOp.Transfer,deposit with{Deposit=false},"request_id_payload_conflict","storage_request_id_conflict");
            // A new authenticated connection exercises durable comparison without the old wire cache.
            await using(var other=await f.Login(credentials))
            {await TrainingHostFixture.Select(other,id);await Reject(f,other,OrdinaryStorageOp.Transfer,deposit with{Deposit=false},"storage_request_id_conflict");}
            await TrainingHostFixture.Select(c,id);var state=await StorageOpen(c);
            int maximum=p.Inventory.MaximumWeight;await MutateNegative(f,c,()=>p.Inventory.MaximumWeight=(int)p.Inventory.CurrentWeight);
            try{await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,cap,false),"storage_weight_exceeded");}
            finally{await MutateNegative(f,c,()=>p.Inventory.MaximumWeight=maximum);}
            BusinessStore.Validate(f.Host.Store.State);
            withdraw=StorageIntent(state,cap,false);
            await f.Fault(c,true);try{await Reject(f,c,OrdinaryStorageOp.Transfer,withdraw,"storage_save_failed");}finally{await f.Fault(c,false);}
            state=await Transfer(f,c,withdraw);await CapReplay(f,c,withdraw);
            Check(p.Inventory.BagSlots.Contains(cap)&&!p.Inventory.StorageSlots!.Contains(cap)&&Preserved(f,id)==preserved&&JsonSerializer.Serialize(p.HeadgearUse,BusinessStore.Json)==issued,"withdrawal returns same cap with immutable issuer metadata and birth revisions");birthChecks++;
            await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,cap,false),"storage_item_not_in_box");
            clock=f.Clock.GetTimestamp();revision=p.Revision;
        }
        await using(var f=new TrainingHostFixture(root,maps,save,initialClockTicks:clock))
        {
            await f.Host.StartAsync();await using var c=await f.Login(credentials);await TrainingHostFixture.Select(c,id);
            var p=f.Host.Store.State.AdventurePlayers[id];await CapReplay(f,c,withdraw);Interlocked.Increment(ref coldStorageReplays);
            Check(p.Revision==revision&&p.Inventory.BagSlots.Contains(cap)&&JsonSerializer.Serialize(p.HeadgearUse,BusinessStore.Json)==issued&&Preserved(f,id)==preserved,"second cold replay preserves exact withdrawn canonical cap");birthChecks++;
            // Male branch fills all 24 slots using this cap and 23 genuinely crafted
            // loaves, then exercises full-bag refusal and drains the 512-entry ledger.
            if(gender=="male")await StorageCapacity(f,c,id,cap);
            BusinessStore.Validate(f.Host.Store.State);
            Check(p.Inventory.BagSlots.Contains(cap)&&p.Inventory.Equipment.Values.All(i=>i!=cap)&&JsonSerializer.Serialize(p.HeadgearUse,BusinessStore.Json)==issued,"capacity ledger never duplicates equips or rewrites the issued cap");
            File.WriteAllText(Path.Combine(report,"headgear-storage-"+gender+".json"),JsonSerializer.Serialize(new{passed=true,gender,capId=cap,particular=p.Inventory.Items[cap].Particular,birthChecks,policy="NEW fixed-cap storage compatibility via existing ordinary-storage policy",canonicalAuthority="Inventory.Items",coldDepositReplay=true,coldWithdrawReplay=true,saveFailureRollbackBothDirections=true,unknownAddItemArgumentsUnchanged=true,full24ActualItems=gender=="male",history512Drained=gender=="male",overweightArrangement="reversible rejection-only MaximumWeight fault; restored before valid mutation",fullBagArrangement=gender=="male"?"reversible rejection-only duplicate-slot fault; restored before valid mutation":"not run in female branch",sourceBindingSemanticsRecovered=false,equipment=false},new JsonSerializerOptions{WriteIndented=true}));
        }
    }
    private async Task CapReplay(TrainingHostFixture f,TrainingHostWire c,OrdinaryStorageRequest request)
    {
        string before=f.StateJson();byte[] bytes=File.ReadAllBytes(f.StoreFile);
        var reply=(await c.Call(OrdinaryStorageOp.Transfer,request)).Json<OrdinaryStorageReply>();
        Check(reply.Accepted&&reply.Saved&&reply.WasReplay&&before==f.StateJson()&&bytes.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"fixed-cap exact deposit/withdraw replay preserves every live and durable byte");
    }
    private async Task HeadgearStorageAdmission(TrainingHostFixture f,TrainingHostWire c,uint id,long cap)
    {
        var p=f.Host.Store.State.AdventurePlayers[id];var original=p.HeadgearUse!;
        foreach(string test in new[]{"missing-domain","foreign-owner","future-birth","missing-earned281","other-cap"})
        {
            var state=await StorageOpen(c);var intent=StorageIntent(state,cap,true);var capItem=p.Inventory.Items[cap];var earned=p.NoviceHunting!.Completions;
            var copy=JsonSerializer.Deserialize<StoredHeadgearUse>(JsonSerializer.Serialize(original,BusinessStore.Json),BusinessStore.Json)!;
            await MutateNegative(f,c,()=>
            {
                if(test=="missing-domain")p.HeadgearUse=null;
                if(test=="foreign-owner"){copy.CharacterId++;p.HeadgearUse=copy;}
                if(test=="future-birth"){copy.ExpectedPlayerRevision=p.Revision;p.HeadgearUse=copy;}
                if(test=="missing-earned281")p.NoviceHunting.Completions=earned.Where(x=>x.Key!=281).ToDictionary(x=>x.Key,x=>x.Value);
                if(test=="other-cap")
                {var fake=JsonSerializer.Deserialize<StoredAdventureItem>(JsonSerializer.Serialize(capItem,BusinessStore.Json),BusinessStore.Json)!;fake.Particular=20;p.Inventory.Items[cap]=fake;}
            });
            try{await Reject(f,c,OrdinaryStorageOp.Transfer,intent,test is "missing-domain" or "other-cap"?"storage_item_unsupported":"storage_admission_failed");}
            finally{await MutateNegative(f,c,()=>{p.HeadgearUse=original;p.Inventory.Items[cap]=capItem;p.NoviceHunting.Completions=earned;});}
            BusinessStore.Validate(f.Host.Store.State);
        }
    }
    private void HeadgearStorageTampering(TrainingHostFixture f,uint id,bool stored)
    {
        string original=f.StateJson();var records=new List<object>();
        void Damaged(string label,Action<StoredAdventurePlayer> change,bool storageOnly=false)
        {
            var copy=JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)!;change(copy.AdventurePlayers[id]);string rejection="";
            try{if(storageOnly)OrdinaryStoragePolicy.Validate(copy);else BusinessStore.Validate(copy);}catch(InvalidDataException e){rejection=e.Message;}
            Check(rejection.Length>0,"fixed-cap saved-state rejection:"+label);records.Add(new{label,rejection,storageOnly});
        }
        var source=f.Host.Store.State.AdventurePlayers[id];var receipt=source.HeadgearUse!;long cap=receipt.GrantedInstanceId;
        var unissued=JsonSerializer.Deserialize<StoredAdventureItem>(JsonSerializer.Serialize(source.Inventory.Items[cap],BusinessStore.Json),BusinessStore.Json)!;
        unissued.InstanceId=source.Inventory.NextInstanceId;
        Check(!OrdinaryStoragePolicy.Admitted(source,unissued),"exact cap tuple and hash without its issued ID never establishes ownership");
        Damaged("missing-use-domain",p=>p.HeadgearUse=null);
        Damaged("wrong-use-owner",p=>p.HeadgearUse!.CharacterId++);
        Damaged("wrong-use-generation",p=>p.HeadgearUse!.Generation++);
        Damaged("missing-earned281",p=>p.NoviceHunting!.Completions.Remove(281));
        Damaged("unissued-cap-id",p=>p.HeadgearUse!.GrantedInstanceId=p.Inventory.NextInstanceId);
        Damaged("missing-creation-provenance",p=>p.HeadgearUse!.CreationSha256="");
        Damaged("unknown-cap-body",p=>p.Inventory.Items[cap].Particular=20);
        Damaged("wrong-gender-fixed-cap",p=>{p.HeadgearUse!.Particular=p.Gender=="male"?38:2;p.HeadgearUse.SourceAddItemArguments=HeadgearPolicy.SourceVector(p.HeadgearUse.Particular);});
        Damaged("invented-born-player-revision",p=>p.HeadgearUse!.ExpectedPlayerRevision=p.Revision);
        Damaged("invented-born-actor-revision",p=>p.HeadgearUse!.ExpectedActorRevision=f.Host.Store.State.Gameplay.Actors[id].Revision);
        Damaged("equipped-cap",p=>{int cell=p.Inventory.BagSlots.IndexOf(cap);if(cell>=0)p.Inventory.BagSlots[cell]=0;else p.Inventory.StorageSlots![p.Inventory.StorageSlots.IndexOf(cap)]=0;p.Inventory.Equipment[1]=cap;});
        Damaged("duplicate-cap-instance",p=>{var duplicate=JsonSerializer.Deserialize<StoredAdventureItem>(JsonSerializer.Serialize(p.Inventory.Items[cap],BusinessStore.Json),BusinessStore.Json)!;duplicate.InstanceId=p.Inventory.NextInstanceId++;p.Inventory.Items.Add(duplicate.InstanceId,duplicate);p.Inventory.BagSlots[p.Inventory.BagSlots.IndexOf(0)]=duplicate.InstanceId;});
        if(stored)
        {
            Damaged("unreceipted-stored-cap",p=>p.OrdinaryStorage!.Receipts.RemoveAll(r=>r.InstanceId==cap));
            Damaged("duplicate-bag-and-storage-cap",p=>p.Inventory.BagSlots[p.Inventory.BagSlots.IndexOf(0)]=cap);
            // Isolate the exact born-revision guard from generic ledger chronology.
            // These read-only clones retain one cap receipt and valid slot/actor order.
            foreach(bool actor in new[]{false,true})Damaged(actor?"transfer-before-cap-actor-birth":"transfer-before-cap-player-birth",p=>
            {
                var r=p.OrdinaryStorage!.Receipts.Last(x=>x.InstanceId==cap);p.OrdinaryStorage.Receipts=[r with{ExpectedPlayerRevision=actor?r.ExpectedPlayerRevision:p.HeadgearUse!.ExpectedPlayerRevision,ExpectedActorRevision=actor?p.HeadgearUse!.ExpectedActorRevision:r.ExpectedActorRevision}];
            },true);
        }
        File.WriteAllText(Path.Combine(report,"headgear-storage-tampering-"+source.Gender+"-"+(stored?"stored":"bag")+".json"),JsonSerializer.Serialize(new{passed=true,stored,records},new JsonSerializerOptions{WriteIndented=true}));
    }
}
