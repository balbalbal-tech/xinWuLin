using Godot;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    internal async Task RunOrdinaryCraftingLiveAcceptance()
    {
        string output=OS.GetEnvironment("ORDINARY_CRAFTING_LIVE_OUTPUT");Directory.CreateDirectory(output);
        bool female=OS.GetEnvironment("ORDINARY_CRAFTING_FEMALE")=="1";List<string> checks=[];
        void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);checks.Add(name);GD.Print("PASS CRAFTING_LIVE "+name);}
        async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        async Task Frames(){for(int i=0;i<4;i++)await Frame();}
        async Task Until(Func<bool> predicate,string name){var end=DateTime.UtcNow.AddSeconds(90);while(!predicate()){if(DateTime.UtcNow>=end)throw new TimeoutException(name+":"+_craftingNotice);await Frame();}}
        IEnumerable<Node> Nodes(Node n){if(n.IsQueuedForDeletion())yield break;yield return n;foreach(var c in n.GetChildren())foreach(var d in Nodes(c))yield return d;}
        T Find<T>(string name)where T:Node=>Nodes(_ui).OfType<T>().Single(x=>x.Name==name);
        void Press(string name)=>Find<Button>(name).EmitSignal(Button.SignalName.Pressed);
        void KeyPress(Key key){GetViewport().GuiReleaseFocus();Input.ParseInputEvent(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=true});Input.ParseInputEvent(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=false});}
        async Task Mouse(string name)
        {
            var b=Find<Button>(name);var point=b.GetGlobalTransformWithCanvas()*(b.Size/2);Check(b.IsVisibleInTree()&&!b.Disabled&&GetViewport().GetVisibleRect().HasPoint(point),name+"_actual_mouse_target");
            GetViewport().GuiReleaseFocus();GetViewport().PushInput(new InputEventMouseMotion{Position=point,GlobalPosition=point},true);
            GetViewport().PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true},true);await Frame();
            GetViewport().PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();
        }
        async Task Capture(string name){await Frames();await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);using var image=GetViewport().GetTexture().GetImage();Check(image.SavePng(Path.Combine(output,name+".png"))==Error.Ok,name+"_captured");}
        async Task Open(){KeyPress(Key.F5);await Until(()=>_ui.OrdinarySkillsOpen,"f5_original_basic");await Mouse("OrdinaryCombatLifeTab");await Until(()=>_ui.OrdinaryCraftingOpen&&CraftingFresh&&_pendingOrdinaryCrafting is null,"f5_synced");}
        Check(DisplayServer.GetName()!="headless","rendered_display");
        string account="craft"+Guid.NewGuid().ToString("N")[..12],password=Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(20));
        Press("RegisterButton");Find<LineEdit>("RegistrationUsername").Text=account;Find<LineEdit>("RegistrationPassword").Text=password;Press("RegisterConfirmButton");
        await Until(()=>_authenticated&&_adventureCatalog is{CanCreate:true}&&Nodes(_ui).OfType<Button>().Any(x=>x.Name=="CreateCharacterButton"),"fresh_registration");
        Check(_selected==0&&_adventureCatalog!.OwnedCharacters==0,"no_imported_character");
        if(female)Press("CharacterBody_10212");
        Find<LineEdit>("CharacterName").Text="制艺"+Guid.NewGuid().ToString("N")[..8];Press("CreateCharacterButton");
        await Until(()=>_pendingAdventureCreate is null&&Nodes(_ui).OfType<Button>().Any(x=>x.Name=="EnterSelectedCharacter"&&!x.Disabled),"normal_create");Press("EnterSelectedCharacter");
        await Until(()=>_inAdventure&&_adventure.IsReady&&_adventureWorld is not null&&_adventureMovement is{Moving:false,Saved:true},"normal_world");
        await Open();Check(_ordinaryCraftingState is{Adopted:false,Stamina:100,CanStart:true},"fresh_new_policy_not_pregranted");await Capture("01-original-f5-ready");
        await Mouse("OrdinaryCraftingStart");await Until(()=>_ordinaryCraftingState?.Pending is not null&&_pendingOrdinaryCrafting is null,"server_pending");
        Check(_ordinaryCraftingState is{Stamina:98,ReservedStamina:2,CanStart:false},"server_reserved_two");await Capture("02-server-pending");
        await Mouse("OrdinaryCraftingCancel");await Until(()=>_ordinaryCraftingState is{Pending:null,Stamina:100,LastReceipt.Status:"cancelled"}&&_pendingOrdinaryCrafting is null,"cancel_refund");Check(true,"cancel_refunds_without_item");
        await Mouse("OrdinaryCraftingStart");await Until(()=>_ordinaryCraftingState?.Pending is not null,"second_start");
        KeyPress(Key.Escape);await Frames();Check(!_ui.ModalOpen,"escape_closes_without_client_completion");
        await Until(()=>_ordinaryCraftingState is{Pending:null,Stamina:98,LastReceipt.Status:"completed"},"server_completion_after_three_seconds");
        long item=_ordinaryCraftingState!.LastReceipt!.ItemInstanceId;Check(item>0,"server_receipt_item_identity");
        KeyPress(Key.I);await Until(()=>_starterStoryView=="inventory"&&_pendingStarterStory is null&&_starterStoryReply?.State?.Items.Any(x=>x.InstanceId==item)==true,"normal_bag_contains_product");
        Check(_starterStoryReply!.State!.Items.Count==1,"exactly_one_output_normal_bag");await Capture("03-original-bag-output");
        KeyPress(Key.Escape);await Frames();KeyPress(Key.Escape);await Until(()=>_selected==0&&_ui.Page=="characters"&&!_leaving,"leave");
        Press("CharacterLogoutButton");await Until(()=>_ui.Page=="login"&&!_logoutPending,"logout");
        Find<LineEdit>("Username").Text=account;Find<LineEdit>("Password").Text=password;Press("LoginButton");await Until(()=>_authenticated&&_ui.Page=="characters"&&_adventureCatalog is not null,"relogin");
        Press("EnterSelectedCharacter");await Until(()=>_inAdventure&&_adventure.IsReady&&_adventureMovement is{Moving:false,Saved:true},"reenter");
        await Open();Check(_ordinaryCraftingState is{Stamina:98,Pending:null,LastReceipt.Status:"completed"}&&_ordinaryCraftingState.LastReceipt.ItemInstanceId==item,"reconnect_keeps_exact_receipt_no_duplicate");await Capture("04-reconnected-f5");
        File.WriteAllText(Path.Combine(output,"crafting-live-report.json"),JsonSerializer.Serialize(new{Passed=true,Female=female,Checks=checks,ItemInstanceId=item,Authority="Fresh normal account and character; production TCP, server timer and original retained UI; no imported profile or synthetic replies",Limits="Scripted rendered mouse/keyboard acceptance; not original GS execution or complete parity"},new JsonSerializerOptions{WriteIndented=true}));
    }
}
