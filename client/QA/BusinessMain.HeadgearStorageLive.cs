using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    internal async Task RunHeadgearStorageLiveAcceptance()
    {
        string output=OS.GetEnvironment("HEADGEAR_UI_OUTPUT"),phase=OS.GetEnvironment("HEADGEAR_UI_PHASE");
        if(output.Length==0||DisplayServer.GetName()=="headless"||phase is not ("deposit" or "withdraw" or "cold"))throw new InvalidOperationException("fixed_cap_storage_display_phase_required");
        using var auth=JsonDocument.Parse(File.ReadAllText(OS.GetEnvironment("HEADGEAR_UI_AUTH")));
        uint character=auth.RootElement.GetProperty("characterId").GetUInt32();string gender=auth.RootElement.GetProperty("gender").GetString()!;int choice=gender=="male"?2:38;
        List<string> checks=[];List<OrdinaryStorageReply> replies=[];OrdinaryStorageObservedForQa=r=>replies.Add(r);
        void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);checks.Add(label);GD.Print("HEADGEAR_STORAGE_CHECK "+label);}
        async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        async Task Frames(){for(int i=0;i<4;i++)await Frame();}
        async Task Until(Func<bool> test,string label){var end=DateTime.UtcNow.AddSeconds(40);while(!test()){if(DateTime.UtcNow>end)throw new TimeoutException(label+":"+_storageNotice);await Frame();}}
        IEnumerable<Node> Tree(Node root){if(root.IsQueuedForDeletion())yield break;yield return root;foreach(var child in root.GetChildren())foreach(var n in Tree(child))yield return n;}
        T Find<T>(string name)where T:Node=>Tree(_ui).OfType<T>().Single(n=>n.Name==name);
        void Press(string name){var button=Find<Button>(name);Check(button.IsVisibleInTree()&&!button.Disabled,"available_source_callback_"+name);button.EmitSignal(BaseButton.SignalName.Pressed);}
        void KeyPress(Key key){GetViewport().GuiReleaseFocus();Input.ParseInputEvent(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=true});Input.ParseInputEvent(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=false});}
        async Task<Button> Pointer(string name)
        {
            var b=Find<Button>(name);var point=b.GetGlobalTransformWithCanvas()*(b.Size/2);Check(b.IsVisibleInTree()&&!b.Disabled&&GetViewport().GetVisibleRect().HasPoint(point),"pointer_original_control_"+name);GetViewport().GuiReleaseFocus();
            GetViewport().PushInput(new InputEventMouseMotion{Position=point,GlobalPosition=point},true);GetViewport().PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true},true);await Frame();
            GetViewport().PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false},true);return b;
        }
        async Task Capture(string name){await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);using var image=GetViewport().GetTexture().GetImage();Check(image.SavePng(Path.Combine(output,name+".png"))==Error.Ok,"rendered_"+name);}
        async Task Bag(){await Until(()=>CanSendStarterStory(StarterStoryOp.StateRequest)&&_pendingOrdinaryGrowth is null,"bag_ready");KeyPress(Key.I);await Until(()=>_starterStoryView=="inventory"&&_pendingStarterStory is null&&_starterStoryReply?.InventoryContext is not null&&_ui.ModalOpen,"actual_bag_reply");await Frames();}
        async Task Close(){KeyPress(Key.Escape);await Until(()=>!_ui.ModalOpen&&_pendingStarterStory is null&&_pendingOrdinaryStorage is null,"modal_closed");await Frames();}
        async Task Open()
        {
            await Until(()=>CanSendStarterStory(StarterStoryOp.StateRequest)&&_pendingOrdinaryGrowth is null,"keeper_ready");Check(StorageContact,"saved_actual_keeper_contact");KeyPress(Key.E);
            await Until(()=>_starterStoryReply?.Menu?.NpcKey=="storage"&&_pendingStarterStory is null&&_ui.ModalOpen,"actual_keeper_dialogue");await Frames();await Pointer("OrdinaryStorageNpcOpen");
            await Until(()=>_ui.OrdinaryStorageOpen&&StorageFresh&&_pendingOrdinaryStorage is null&&!StorageForeignBusy,"actual_keeper_storage_reply");await Frames();
        }
        async Task<string> ButtonFor(OrdinaryStorageItem i,bool deposit)
        {
            if(!deposit)return "OrdinaryStorageWithdrawSlot_"+i.Slot;
            if(i.Slot<30)return "OrdinaryStorageDepositSlot_"+i.Slot;
            int page=(i.Slot-30)/30;if(_ui.OrdinaryStorageBagPage!=page){await Pointer(page>_ui.OrdinaryStorageBagPage?"OrdinaryStorageBagNext":"OrdinaryStorageBagPrevious");await Frames();}
            return "OrdinaryStorageSecondarySlot_"+((i.Slot-30)%30);
        }
        void Report(bool passed,Exception? e=null)=>File.WriteAllText(Path.Combine(output,"live-report.json"),JsonSerializer.Serialize(new{passed,phase,gender,checks,error=e?.Message,replies=replies.Select(r=>new{r.RequestOpcode,r.Accepted,r.Saved,r.WasReplay,r.Code,revision=r.State?.PlayerRevision}),authority="Same fresh earned281 save, original bag Use followed by original WarehouseForm keeper/cell pointer; no item grants or injected inventory",input="Actual engine pointer events, not human mouse claim",display=DisplayServer.GetName()},new JsonSerializerOptions{WriteIndented=true}));
        try
        {
            Find<LineEdit>("Username").Text=auth.RootElement.GetProperty("username").GetString()!;Find<LineEdit>("Password").Text=auth.RootElement.GetProperty("password").GetString()!;Press("LoginButton");
            await Until(()=>_authenticated&&_ui.Page=="characters"&&_adventureCatalog is not null,"login");Press("SelectCharacter_"+character);Press("EnterSelectedCharacter");
            await Until(()=>_inAdventure&&_adventure.IsReady&&_adventureMovement is{Moving:false,Saved:true}&&_adventureWorld is not null,"world_ready");
            await Bag();var bagBefore=_starterStoryReply!.State!;Check(bagBefore.Tasks.Any(t=>t.TaskId==281&&t.Completed),"genuine_completed281");
            if(phase=="cold")
            {
                var cap=bagBefore.Items.Single(i=>i.Genre==0&&i.Detail==103&&i.Particular==choice);Check(cap.EquipmentSlot==0&&cap.Quantity==1&&cap.Weight==5,"cold_withdrawn_exact_fixed_cap");
                await Pointer("StarterBagItem_"+cap.InstanceId);await Frames();await Capture("cold-withdrawn-cap-tooltip");await Close();await Open();Check(_ordinaryStorageState!.Stored.All(i=>i.InstanceId!=cap.InstanceId)&&_ordinaryStorageState.Depositable.Count(i=>i.InstanceId==cap.InstanceId)==1,"cold_same_cap_not_duplicated");await Capture("cold-withdrawn-original-warehouse");await Close();Report(true);return;
            }
            bool deposit=phase=="deposit";await Close();await Open();var state=_ordinaryStorageState!;
            var item=(deposit?state.Depositable:state.Stored).Single(i=>i.Genre==0&&i.Detail==103&&i.Particular==choice);
            Check(item.Quantity==1&&item.Weight==5&&(deposit?bagBefore.Items.Any(i=>i.InstanceId==item.InstanceId):bagBefore.Items.All(i=>i.InstanceId!=item.InstanceId)),"cap_location_matches_actual_bag_projection");
            var source=Tree(_ui).OfType<SourcePrefabView>().Single(s=>s.SourcePath.EndsWith("/WarehouseForm.prefab",StringComparison.Ordinal));Check(source.SourceNodeCount==241&&Tree(source).Count(n=>n.Name.ToString().StartsWith("OrdinaryWarehouseCell_"))==35,"unchanged_original241nodes35cells");
            string buttonName=await ButtonFor(item,deposit);Check(!Find<Button>(buttonName).GetNode<Label>("OrdinaryStorageItemName").Visible,"verified_original_cap_icon_replaces_text_fallback");var old=Find<Button>(buttonName).GetSignalConnectionList(BaseButton.SignalName.Pressed).Select(x=>x["callable"].AsCallable()).ToArray();await Capture("before-"+phase+"-original-warehouse");
            await Pointer(buttonName);var pending=_pendingOrdinaryStorage;Check(pending is{Opcode:OrdinaryStorageOp.Transfer}&&pending.Request is OrdinaryStorageRequest q&&q.Deposit==deposit&&q.InstanceId==item.InstanceId,"pointer_owns_exact_cap_transfer");
            foreach(var callback in old)callback.Call();Check(ReferenceEquals(pending,_pendingOrdinaryStorage),"repeat_pointer_callback_never_enqueues_second_transfer");
            await Until(()=>_pendingOrdinaryStorage is null&&(deposit?_ordinaryStorageState!.Stored:_ordinaryStorageState!.BagItems).Any(i=>i.InstanceId==item.InstanceId),"saved_transfer");await Frames();
            var after=_ordinaryStorageState!;var moved=(deposit?after.Stored:after.BagItems).Single(i=>i.InstanceId==item.InstanceId);Check((moved with{Slot=0})==(item with{Slot=0})&&after.PlayerRevision==state.PlayerRevision+1&&after.ActorRevision==state.ActorRevision+1,"same_issued_metadata_and_exact_once_revisions");
            Check(replies.Count(r=>r.RequestOpcode==OrdinaryStorageOp.Transfer&&r.Accepted&&!r.WasReplay)==1,"one_committed_transfer");await Capture("after-"+phase+"-original-warehouse");
            var genuine=replies.Last(r=>r.RequestOpcode==OrdinaryStorageOp.Transfer&&r.Accepted);await Close();HandleOrdinaryStoragePacket(new(OrdinaryStorageOp.Reply,WireJson.Encode(genuine)));foreach(var callback in old)callback.Call();await Frames();Check(!_ui.ModalOpen&&_pendingOrdinaryStorage is null&&!_storageOpen,"close_rejects_genuine_late_reply_and_old_callback");
            await Bag();var bagAfter=_starterStoryReply!.State!;Check(bagAfter.CurrentWeight==bagBefore.CurrentWeight+(deposit?-5:5)&&bagAfter.Cash==bagBefore.Cash&&bagAfter.Experience==bagBefore.Experience&&bagAfter.Level==bagBefore.Level,"exact_weight_delta_no_reward_or_level_change");Check(deposit?bagAfter.Items.All(i=>i.InstanceId!=item.InstanceId):bagAfter.Items.Count(i=>i.InstanceId==item.InstanceId&&i.EquipmentSlot==0)==1,"real_bag_updated_without_equipping");await Capture("after-"+phase+"-ordinary-bag");await Close();
            await Open();var reopened=_ordinaryStorageState;foreach(var callback in old)callback.Call();HandleOrdinaryStoragePacket(new(OrdinaryStorageOp.Reply,WireJson.Encode(genuine)));await Frames();Check(ReferenceEquals(reopened,_ordinaryStorageState)&&_pendingOrdinaryStorage is null,"old_callback_and_reply_cannot_acquire_reopened_owner");await Close();Report(true);
        }
        catch(Exception e){Report(false,e);throw;}
        finally{OrdinaryStorageObservedForQa=null;}
    }
}
