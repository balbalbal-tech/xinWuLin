using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.QA;
// Retained-layout/controller component test only; synthetic data is not live progression evidence.
public partial class OrdinaryStorageLayoutProbe:Node
{
    public override async void _Ready()
    {
        try
        {
            var checks=new List<string>();void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);checks.Add(name);GD.Print("PASS STORAGE_LAYOUT "+name);}
            var ui=new GameUi();AddChild(ui);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            ui.ShowAdventureWorld(new BusinessActorState{CharacterId=1,Generation=1,Level=8,Name="LAYOUT ONLY",Revision=20});ui.OpenOrdinaryStorage();
            OrdinaryStorageItem Item(long id,int slot,int quantity=1)=>new(id,1,"窝头",slot,1){Quantity=quantity,Genre=1,Detail=1,Particular=1,SourceCatalogSha256="fb57dbbf33fe4364a89ce5d1aafbe5b54b053436767a09b65c4a6b8904014812"};
            var main=Item(11,0);var secondary=Item(12,30);var last=Item(13,63);var stack=Item(14,1,2);var stored=Item(15,0) with{Name="新手头饰包",Genre=2,Detail=96,Particular=79,SourceCatalogSha256="3862333bd45c21529acbd49ae43374566fee5c05f1d4409010484708798decc3"};
            var state=new OrdinaryStorageState(1,1,20,20,"new-ordinary-storage279-24-singleton-v1",new string('a',32),24,true,[stored],[main,secondary,last]){BagItems=[main,secondary,last,stack]};
            ui.ShowOrdinaryStorage(state,false,true,"组件验证，不是真实进度");for(int i=0;i<5;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            var source=Nodes(ui).OfType<SourcePrefabView>().Single(x=>x.SourcePath=="Assets/OtherAssets/Gui/WarehouseForm.prefab");
            var originalTitle=Nodes(source).OfType<Label>().Single(l=>l.GetParent().HasMeta("unity_file_id")&&l.GetParent().GetMeta("unity_file_id").AsString()=="1039389347791174");
            GD.Print("STORAGE_TITLE_DIAGNOSTIC "+JsonSerializer.Serialize(new{originalTitle.Text,Visible=originalTitle.IsVisibleInTree(),originalTitle.ZIndex,Position=originalTitle.GetGlobalRect().Position.ToString(),Size=originalTitle.GetGlobalRect().Size.ToString()}));
            Check(originalTitle.Size==new Vector2(200,60)&&originalTitle.AutowrapMode==TextServer.AutowrapMode.Off,"source_title_stays_in_original200x60_titlebar");
            Check(source.SourceNodeCount==241,"all_241_original_nodes_retained");
            Check(source.Object("$WarehouseBagForm?")!.Position.X==-597&&source.Object("$MainBagForm?")!.Position.X==601&&source.Object("$SubBagForm?")!.Position.X==79,"original_three_panel_geometry_unchanged");
            var cells=Nodes(ui).OfType<Control>().Where(x=>x.Name.ToString().StartsWith("OrdinaryWarehouseCell_")).ToArray();
            Check(cells.Length==35,"original_35_warehouse_cells_retained");
            Check(cells.All(c=>c.Position==new Vector2(int.Parse(c.Name.ToString().Split('_')[1])%5*92,int.Parse(c.Name.ToString().Split('_')[1])/5*92)),"original_5_by_7_92pixel_spacing");
            Check(cells.Skip(24).All(c=>Nodes(c).OfType<Label>().Any(l=>l.Text=="未开放")),"11_unavailable_cells_visibly_labeled");
            Button Find(string name)=>Nodes(ui).OfType<Button>().Single(x=>x.Name==name);
            Check(!Find("OrdinaryStorageDepositSlot_0").Disabled&&!Find("OrdinaryStorageSecondarySlot_0").Disabled,"main_and_middle_canonical_items_accessible");
            Check(Find("OrdinaryStorageDepositSlot_1").Disabled&&Find("OrdinaryStorageDepositSlot_1").TooltipText.Contains("数量2"),"unsupported_owned_stack_visible_and_disabled");
            Check(!Find("OrdinaryStorageWithdrawSlot_0").Disabled,"stored_item_is_withdrawable");
            Check(Find("OrdinaryStorageWithdrawSlot_0").GetNode<Label>("OrdinaryStorageItemName").ZIndex>=Find("OrdinaryStorageWithdrawSlot_0").ZIndex,"unknown_icon_name_draws_above_original_slot");
            var transferred=new List<(long Id,bool Deposit)>();ui.OrdinaryStorageTransferRequested+=(context,item,deposit)=>{Check(ReferenceEquals(context,state),"same_snapshot_action_context");transferred.Add((item.InstanceId,deposit));};
            Find("OrdinaryStorageDepositSlot_0").EmitSignal(Button.SignalName.Pressed);Find("OrdinaryStorageSecondarySlot_0").EmitSignal(Button.SignalName.Pressed);
            Check(transferred.SequenceEqual(new[]{(11L,true),(12L,true)}),"first_and_middle_page_bind_actual_ids");
            var oldPageCallbacks=Find("OrdinaryStorageSecondarySlot_0").GetSignalConnectionList(Button.SignalName.Pressed).Select(c=>c["callable"].AsCallable()).ToArray();
            Find("OrdinaryStorageBagNext").EmitSignal(Button.SignalName.Pressed);
            int heldCount=transferred.Count;foreach(var callback in oldPageCallbacks)callback.Call();Check(transferred.Count==heldCount,"retired_page_callback_cannot_transfer_new_page_item");
            Check(ui.OrdinaryStorageBagPage==1&&!Find("OrdinaryStorageSecondarySlot_3").Disabled&&Find("OrdinaryStorageSecondarySlot_4").Disabled,"last_page_exposes_slot63_without_extra_slots");
            Find("OrdinaryStorageSecondarySlot_3").EmitSignal(Button.SignalName.Pressed);Check(transferred.Last()==(13L,true),"last_page_keeps_canonical_slot63_identity");
            Find("OrdinaryStorageWithdrawSlot_0").EmitSignal(Button.SignalName.Pressed);Check(transferred.Last()==(15L,false),"withdraw_action_bound_to_server_id");
            ui.ShowOrdinaryStorage(state,true,true,"");int prior=transferred.Count;Find("OrdinaryStorageSecondarySlot_3").EmitSignal(Button.SignalName.Pressed);
            Check(transferred.Count==prior&&Find("OrdinaryStorageBagPrevious").Disabled,"pending_disables_repeat_and_page_changes");
            ui.ShowOrdinaryStorage(state,false,false,"正在同步");Find("OrdinaryStorageWithdrawSlot_0").EmitSignal(Button.SignalName.Pressed);Check(transferred.Count==prior,"stale_snapshot_disables_transfer");
            ui.ShowOrdinaryStorage(state,false,true,"");Find("OrdinaryStorageBagPrevious").EmitSignal(Button.SignalName.Pressed);Check(ui.OrdinaryStorageBagPage==0&&!Find("OrdinaryStorageSecondarySlot_0").Disabled,"source_previous_arrow_restores_middle_page");
            var retiredStateCallbacks=Find("OrdinaryStorageDepositSlot_0").GetSignalConnectionList(Button.SignalName.Pressed).Select(c=>c["callable"].AsCallable()).ToArray();
            var replacement=main with{InstanceId=99};var replaced=state with{ActorRevision=21,PlayerRevision=21,Depositable=[replacement,secondary,last],BagItems=[replacement,secondary,last,stack]};
            ui.ShowOrdinaryStorage(replaced,false,true,"");heldCount=transferred.Count;foreach(var callback in retiredStateCallbacks)callback.Call();Check(transferred.Count==heldCount,"retired_state_callback_cannot_transfer_replaced_item");
            ui.ShowOrdinaryStorage(state,false,true,"");Find("OrdinaryStorageDepositSlot_0").EmitSignal(Button.SignalName.ButtonDown);ui.ShowOrdinaryStorage(replaced,false,true,"");Find("OrdinaryStorageDepositSlot_0").EmitSignal(Button.SignalName.Pressed);Check(transferred.Count==heldCount,"held_pointer_cannot_change_identity_after_refresh");
            ui.ShowOrdinaryStorage(state,false,true,"");
            foreach(string control in new[]{"$inBtn","$outBtn","$repairBtn","$lockBtn","$changePWBtn"})Check(source.Component<Button>(control)?.Disabled==true,"unsupported_original_control_disabled_"+control);
            Check(new[]{"$SettingPasswordForm?","$InputPasswordForm?","$ResetPasswordForm?","$bank"}.All(n=>source.Object(n)?.Visible==false),"unsupported_password_and_currency_forms_closed");
            Check(source.Objects("$glodTxt").Concat(source.Objects("$silverTxt")).Concat(source.Objects("$copperTxt")).All(c=>Nodes(c).OfType<Label>().All(l=>l.Text=="—")),"no_fake_currency_balances");
            Check(ui.OrdinaryStorageText.Contains("NEW")&&ui.OrdinaryStorageText.Contains("24"),"temporary24_policy_visible");
            var controls=new List<object>();foreach(string name in new[]{"OrdinaryStorageDepositSlot_0","OrdinaryStorageSecondarySlot_0","OrdinaryStorageWithdrawSlot_0","OrdinaryStorageBagNext"})
            {var b=Find(name);var r=b.GetGlobalRect();Check(b.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(r.GetCenter()),"visible_target_"+name);controls.Add(new{Name=name,Bounds=new[]{r.Position.X,r.Position.Y,r.Size.X,r.Size.Y}});}
            string output=OS.GetEnvironment("ORDINARY_STORAGE_LAYOUT_OUTPUT");if(output.Length>0)
            {
                Directory.CreateDirectory(output);
                if(DisplayServer.GetName()!="headless"){await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);using var image=GetViewport().GetTexture().GetImage();Check(image.SavePng(Path.Combine(output,"warehouse-layout-component.png"))==Error.Ok,"rendered_component_capture");}
                File.WriteAllText(Path.Combine(output,"report.json"),JsonSerializer.Serialize(new{Passed=true,Scope="Component-only synthetic state; not live progression",Checks=checks,Controls=controls,Display=DisplayServer.GetName()},new JsonSerializerOptions{WriteIndented=true}));
            }
            int closed=0;ui.OrdinaryStorageCloseRequested+=()=>closed++;ui.CloseModal();Check(closed==1&&!ui.OrdinaryStorageOpen,"close_notifies_once");
            GD.Print("STORAGE_LAYOUT_PASS checks="+checks.Count);GetTree().Quit();
        }
        catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
    }
    private static IEnumerable<Node> Nodes(Node root)
    {if(root.IsQueuedForDeletion())yield break;yield return root;foreach(var c in root.GetChildren())foreach(var n in Nodes(c))yield return n;}
}
