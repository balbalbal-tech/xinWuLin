using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    // Integration hook after the ordinary279-282/manual10 route returns to storage.
    // Caller supplies its established real mouse/route helpers. No seed/import or fabricated inventory.
    internal async Task RunOrdinaryStorageLiveSlice(Func<string,bool,Task> talk,Func<Task> close,Func<Key,Task> inventory,
        Func<string,Task> capture,Action<bool,string> check,Func<string,Task<Button>> pointerPress)
    {
        string output=OS.GetEnvironment("STARTER_TOWN_LIVE_QA_OUTPUT");
        if(output.Length==0)throw new InvalidOperationException("storage_live_output_required");
        List<string> checks=[];List<OrdinaryStorageReply> replies=[];var previousObserver=OrdinaryStorageObservedForQa;
        OrdinaryStorageObservedForQa=reply=>{replies.Add(reply);previousObserver?.Invoke(reply);};
        void Check(bool ok,string name){check(ok,"storage_"+name);checks.Add(name);}
        async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        async Task Frames(){for(int n=0;n<4;n++)await Frame();}
        async Task Until(Func<bool> predicate,string name)
        {var end=DateTime.UtcNow.AddSeconds(35);while(!predicate()){if(DateTime.UtcNow>end)throw new TimeoutException("storage_"+name+":"+_storageNotice);await Frame();}}
        IEnumerable<Node> Tree(Node root){if(root.IsQueuedForDeletion())yield break;yield return root;foreach(var child in root.GetChildren())foreach(var node in Tree(child))yield return node;}
        Button Find(string name)=>Tree(_ui).OfType<Button>().Single(n=>n.Name==name);
        Jianxia2.Client.World.ActorView? stableWorldActor=null;string stableWorldPath="";
        Transform3D stableWorldTransform=default,stableFacingTransform=default;Node3D? stableFacing=null;
        Dictionary<MeshInstance3D,float> stableWorldOffsets=[];
        void CaptureWorldBaseline()
        {
            stableWorldActor=_adventure.Player??throw new InvalidOperationException("world_baseline_actor_missing");stableWorldPath=stableWorldActor.ModelPath;
            stableFacing=stableWorldActor.FindChild("Facing",true,false) as Node3D??throw new InvalidOperationException("world_baseline_facing_missing");
            stableWorldTransform=stableWorldActor.Transform;stableFacingTransform=stableFacing.Transform;
            stableWorldOffsets=Tree(_adventure).OfType<MeshInstance3D>().ToDictionary(m=>m,m=>m.SortingOffset);
        }
        void PreviewCount(int count,string phase)
        {
            Check(ReferenceEquals(_adventure.Player,stableWorldActor)&&stableWorldActor!.ModelPath==stableWorldPath&&stableWorldActor.Transform.IsEqualApprox(stableWorldTransform)&&stableFacing!.Transform.IsEqualApprox(stableFacingTransform),phase+"_world_instance_model_transform_facing_unchanged");
            Check(stableWorldOffsets.All(pair=>GodotObject.IsInstanceValid(pair.Key)&&pair.Key.SortingOffset==pair.Value),phase+"_world_all_mesh_sort_offsets_unchanged");
            Check(SourceRolePreview.LivePreviews==count&&SourceRolePreview.LiveCachedModels==count,phase+"_preview_and_cache_count_"+count);
            var previews=Tree(_ui).OfType<SourceRolePreview>().ToArray();Check(previews.Length==count,phase+"_no_orphan_preview_nodes");
            if(count==1)
            {
                var identity=_cachedBusinessState!.Adventure!;var preview=previews.Single();
                Check(preview.Name=="RoleBagSelectedCharacterPreview"&&preview.GetMeta("appearance_id").AsUInt32()==identity.AppearanceId&&preview.GetMeta("gender").AsString()==identity.Gender,phase+"_authenticated_selected_appearance");
                AdventureAvatarAssets.VerifyLoaded(preview,identity.AppearanceId,identity.Gender);
                string expectedWorld=AdventureAvatarAssets.Model(identity.AppearanceId,identity.Gender);
                if(identity is {AppearanceId:10212,Gender:"female"}&&_rabbitTrainingState is {Adopted:true,QuestCompleted:true} hunting&&hunting.CharacterId==identity.CharacterId&&hunting.CharacterGeneration==identity.CharacterGeneration&&hunting.MovementSession==_adventureMovement?.Session)
                { expectedWorld=StarterTrainingAssets.FemaleModel;StarterTrainingAssets.VerifyLoaded(_adventure.Player!,true); }
                else AdventureAvatarAssets.VerifyLoaded(_adventure.Player!,identity.AppearanceId,identity.Gender);
                Check(_adventure.Player?.ModelPath==expectedWorld&&Tree(preview).OfType<Jianxia2.Client.World.ActorView>().Single().ModelPath==AdventureAvatarAssets.Model(identity.AppearanceId,identity.Gender),phase+"_hash_verified_world_variant_and_original_bag_identity");
            }
        }
        async Task Open()
        {
            await talk("storage",true);await pointerPress("OrdinaryStorageNpcOpen");
            await Until(()=>_ui.OrdinaryStorageOpen&&_storageOpen&&StorageFresh&&_pendingOrdinaryStorage is null,"original_npc_entry_server_open");await Frames(); PreviewCount(0,"warehouse_open");
        }
        async Task Ready()=>await Until(()=>StorageFresh&&StorageContact&&_pendingOrdinaryStorage is null&&!StorageForeignBusy&&_pending.Count<32,"transfer_conditions_quiet");
        async Task<string> ItemButton(OrdinaryStorageItem item,bool deposit)
        {
            if(!deposit)return "OrdinaryStorageWithdrawSlot_"+item.Slot;
            if(item.Slot<30)return "OrdinaryStorageDepositSlot_"+item.Slot;
            int page=(item.Slot-30)/30;
            if(_ui.OrdinaryStorageBagPage!=page){await pointerPress(page>_ui.OrdinaryStorageBagPage?"OrdinaryStorageBagNext":"OrdinaryStorageBagPrevious");await Frames();}
            return "OrdinaryStorageSecondarySlot_"+((item.Slot-30)%30);
        }
        static bool SameItem(OrdinaryStorageItem a,OrdinaryStorageItem b)=>a with{Slot=0}==b with{Slot=0};
        void Report(bool passed,Exception? error=null)
        {
            File.WriteAllText(Path.Combine(output,"ordinary-storage-live-report.json"),JsonSerializer.Serialize(new{Passed=passed,Checks=checks,Error=error?.Message,
                Replies=replies.Select(r=>new{r.RequestOpcode,r.Accepted,r.Saved,r.WasReplay,r.Code,State=r.State is {} s?new{s.CharacterId,s.Generation,s.ActorRevision,s.PlayerRevision,s.PolicyId,s.Capacity,s.Unlocked,s.Stored,s.Depositable,s.BagItems}:null}),
                Authority="Fresh ordinary account and earned279/281 items; original retained WarehouseForm and real production NPC/cell pointer intents. No actor import, reward seed, teleport or synthetic inventory.",
                LateDeliveryProbe="A captured genuine production reply is redelivered locally only after Close to verify that retired UI ownership cannot be acquired.",
                Limits="NEW24-slot singleton storage/controller, not original7003 or original missing item-controller parity. Host cold-restart follows this slice in the enclosing ordinary journey."},new JsonSerializerOptions{WriteIndented=true}));
        }
        try
        {
            Check(DisplayServer.GetName()!="headless","rendered_display");
            Check(_starterStoryReply?.State is {NoviceHunting.Omitted7003:true} original&&original.Tasks.Any(t=>t.TaskId==279&&t.Completed)&&original.Tasks.Any(t=>t.TaskId==281&&t.Completed),"real279_and281_entitlement_without_claiming_original7003");
            await Until(()=>TaskJournalReadAvailable&&CanSendStarterStory(StarterStoryOp.StateRequest),"earned_journal_ready");
            var earnedBeforeJournal=WireJson.Encode(_starterStoryReply!.State!);
            Find("StarterOpenJournal").EmitSignal(Button.SignalName.Pressed);
            await Until(()=>_starterStoryView=="journal"&&_pendingStarterStory is null&&_ui.ModalOpen,"earned_journal_authoritative_reply");await Frames();
            Check(_starterStoryReply!.State is {Level:10,Experience:358,Cash:900} earned&&earned.Tasks.Any(t=>t.TaskId==261&&t.Completed)&&earned.Tasks.Any(t=>t.TaskId==282&&t.Completed),"journal_shows_actual_earned261_282_manual10");
            Check(earnedBeforeJournal.SequenceEqual(WireJson.Encode(_starterStoryReply.State)),"journal_preserves_entire_earned_authoritative_state");
            Check(_ui.TaskJournalRowCount==_starterStoryReply.State!.Tasks.Count&&Find("TaskJournalNavigate").Disabled,"completed_history_cannot_trigger_more_rewards_or_navigation");
            Check(SourceRolePreview.LivePreviews==0,"earned_journal_does_not_own_bag_preview");
            await capture("storage00-earned-journal-history");await close();
            await Frames();CaptureWorldBaseline();await inventory(Key.I);await Frames();PreviewCount(1,"initial_ordinary_bag");
            await capture("storage00-original-bag-selected-preview");
            await Open();var before=_ordinaryStorageState!;
            Check(before.Capacity==24&&before.Unlocked&&before.PolicyId==OrdinaryStorageEnvelope.Policy,"server_new24_policy");
            var item=before.Depositable.Single(i=>i.Genre==2&&i.Detail==96&&i.Particular==79&&i.Quantity==1&&i.SourceCatalogSha256=="3862333bd45c21529acbd49ae43374566fee5c05f1d4409010484708798decc3");
            Check(before.BagItems.Contains(item)&&before.Stored.All(i=>i.InstanceId!=item.InstanceId),"earned_unopened_headgear_is_owned_singleton");
            var source=Tree(_ui).OfType<SourcePrefabView>().Single(v=>v.SourcePath=="Assets/OtherAssets/Gui/WarehouseForm.prefab");
            Check(source.SourceNodeCount==241&&Tree(source).Count(n=>n.Name.ToString().StartsWith("OrdinaryWarehouseCell_"))==35,"original241nodes35cells_visible");
            Check(source.Component<Button>("$inBtn")!.Disabled&&source.Component<Button>("$outBtn")!.Disabled,"currency_controls_not_repurposed");
            foreach(var stack in before.BagItems.Where(i=>i.Quantity>1))
            {string stackButton=await ItemButton(stack,true);Check(Find(stackButton).Disabled&&Find(stackButton).TooltipText.Contains("数量"+stack.Quantity),"owned_stack_visible_in_original_cell_"+stack.InstanceId);}
            string depositName=await ItemButton(item,true);await Ready();await capture("storage01-original-warehouse-owned-headgear");
            var oldCallbacks=Find(depositName).GetSignalConnectionList(Button.SignalName.Pressed).Select(c=>c["callable"].AsCallable()).ToArray();
            var button=await pointerPress(depositName);var pending=_pendingOrdinaryStorage;
            Check(pending is {Opcode:OrdinaryStorageOp.Transfer,Request:OrdinaryStorageRequest{Deposit:true,Quantity:1}}&&button.Disabled,"actual_pointer_owns_single_pending_deposit");
            button.EmitSignal(Button.SignalName.Pressed);Check(ReferenceEquals(pending,_pendingOrdinaryStorage),"repeat_deposit_callback_cannot_queue_second_intent");
            await Until(()=>_pendingOrdinaryStorage is null&&_ordinaryStorageState?.Stored.Any(i=>i.InstanceId==item.InstanceId)==true,"server_saved_deposit");await Frames();
            var deposited=_ordinaryStorageState!;var stored=deposited.Stored.Single(i=>i.InstanceId==item.InstanceId);
            Check(StorageFresh&&_ui.OrdinaryStorageOpen&&SameItem(item,stored)&&deposited.BagItems.All(i=>i.InstanceId!=item.InstanceId),"saved_deposit_preserves_exact_identity_without_duplicate");
            Check(deposited.ActorRevision==before.ActorRevision+1&&deposited.PlayerRevision==before.PlayerRevision+1,"deposit_advances_exact_server_revisions");
            Check(replies.Count(r=>r.Accepted&&!r.WasReplay&&r.RequestOpcode==OrdinaryStorageOp.Transfer)==1,"exactly_one_accepted_deposit");
            await capture("storage02-original-warehouse-saved-deposit");
            var genuineReply=replies.Last(r=>r.Accepted&&r.RequestOpcode==OrdinaryStorageOp.Transfer);string oldSession=deposited.Session;
            await close();HandleOrdinaryStoragePacket(new(OrdinaryStorageOp.Reply,WireJson.Encode(genuineReply)));foreach(var callback in oldCallbacks)callback.Call();
            Check(!_storageOpen&&!_ui.OrdinaryStorageOpen&&_ordinaryStorageState is null&&_pendingOrdinaryStorage is null,"close_ignores_real_late_reply_and_retired_callback");
            PreviewCount(0,"closed_warehouse_late_reply");
            await inventory(Key.I);await Frames();PreviewCount(1,"bag_after_closed_warehouse");
            HandleOrdinaryStoragePacket(new(OrdinaryStorageOp.Reply,WireJson.Encode(genuineReply)));foreach(var callback in oldCallbacks)callback.Call();
            Check(!_storageOpen&&!_ui.OrdinaryStorageOpen&&_pendingOrdinaryStorage is null,"old_warehouse_reply_cannot_steal_ordinary_bag");PreviewCount(1,"bag_after_late_warehouse_reply");
            await Open();var reopened=_ordinaryStorageState!;stored=reopened.Stored.Single(i=>i.InstanceId==item.InstanceId);
            Check(reopened.Session!=oldSession&&SameItem(stored,item),"fresh_npc_reopen_rotates_session_and_keeps_saved_item");
            foreach(var callback in oldCallbacks)callback.Call();Check(_pendingOrdinaryStorage is null&&_ordinaryStorageState==reopened,"old_bag_callback_cannot_affect_reopened_storage");
            await Ready();string withdrawName=await ItemButton(stored,false);await pointerPress(withdrawName);
            await Until(()=>_pendingOrdinaryStorage is null&&_ordinaryStorageState?.BagItems.Any(i=>i.InstanceId==item.InstanceId)==true,"server_saved_withdrawal");await Frames();
            var withdrawn=_ordinaryStorageState!;
            Check(_ui.OrdinaryStorageOpen&&StorageFresh&&withdrawn.Stored.All(i=>i.InstanceId!=item.InstanceId)&&SameItem(item,withdrawn.BagItems.Single(i=>i.InstanceId==item.InstanceId)),"withdrawal_restores_same_unopened_owned_item");
            Check(replies.Count(r=>r.Accepted&&!r.WasReplay&&r.RequestOpcode==OrdinaryStorageOp.Transfer)==2,"exactly_deposit_and_withdraw_committed");
            await capture("storage03-original-warehouse-saved-withdrawal");
            await inventory(Key.I);var actual=_starterStoryReply!.State!.Items.Single(i=>i.InstanceId==item.InstanceId);
            Check(actual.Generation==item.Generation&&actual.Genre==item.Genre&&actual.Detail==item.Detail&&actual.Particular==item.Particular&&actual.SourceCatalogSha256==item.SourceCatalogSha256&&actual.Quantity==1&&actual.EquipmentSlot==0,
                "ordinary_bag_confirms_identical_unopened_headgear");
            Check(_starterStoryReply.State is {Level:10,Experience:358,Cash:900}&&_ordinaryGrowthState is {Potential:28},"storage_does_not_change_earned_exp_cash_level_or_potential");
            await Frames();PreviewCount(1,"conserved_ordinary_bag");
            await capture("storage04-ordinary-bag-conserved-headgear");
            for(int round=0;round<3;round++)
            {
                await Open();await close();PreviewCount(0,"repeat_closed_"+round);
                await inventory(Key.I);await Frames();PreviewCount(1,"repeat_bag_"+round);
                HandleOrdinaryStoragePacket(new(OrdinaryStorageOp.Reply,WireJson.Encode(genuineReply)));PreviewCount(1,"repeat_late_reply_"+round);
            }
            Check(replies.Count(r=>r.Accepted&&!r.WasReplay&&r.RequestOpcode==OrdinaryStorageOp.Transfer)==2,"repeated_navigation_causes_no_storage_mutation");
            Report(true);
        }
        catch(Exception error){Report(false,error);throw;}
        finally{OrdinaryStorageObservedForQa=previousObserver;}
    }
}
