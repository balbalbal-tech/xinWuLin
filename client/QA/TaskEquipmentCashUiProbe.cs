using Godot;
using System.Text.Json;
using Jianxia2.Client.UI;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;
// Actual retained Godot source UI with redacted receipts captured by actual TCP Client.
// Pointer dispatch is real; callback capture does not claim a second live engine TCP session or pixels.
public partial class TaskEquipmentCashUiProbe:Node
{
    private GameUi _ui=null!;private int _checks;
    private static IEnumerable<Node> Walk(Node node){yield return node;foreach(var child in node.GetChildren())foreach(var item in Walk(child))yield return item;}
    private async Task Frames(int n=3){for(int i=0;i<n;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private void Check(bool valid,string label){if(!valid)throw new InvalidDataException(label);_checks++;GD.Print("TASK_EQUIPMENT_UI_PASS "+label);}
    private static Rect2 CanvasRect(Control c)=>c.GetGlobalTransformWithCanvas()*new Rect2(Vector2.Zero,c.Size);
    private async Task Finish(int code)
    {
        if(_ui is not null&&GodotObject.IsInstanceValid(_ui))_ui.QueueFree();
        _ui=null!;await Frames();GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();await Frames();GetTree().Quit(code);
    }
    public override async void _Ready()
    {
        try
        {
            string input=OS.GetEnvironment("TASK_EQUIPMENT_UI_INPUT"),output=OS.GetEnvironment("TASK_EQUIPMENT_UI_OUTPUT");
            var caps=JsonSerializer.Deserialize<SourceItemGrantCapability[]>(File.ReadAllText(Path.Combine(input,"ui-item-capabilities.json")))!;
            GetWindow().Size=new(1440,900);GetWindow().ContentScaleSize=Vector2I.Zero;
            _ui=new GameUi{WantedEnvelopeProbeOnly=true};AddChild(_ui);_ui.SetProcess(false);_ui.PrepareCombatTestNpcUiFixture();await Frames();
            foreach(string phase in new[]{"bag","equipped","finished","unequipped","configured-cash","cold"})
            {
                string file=Path.Combine(input,"ui-"+phase+".json");if(!File.Exists(file)){if(phase=="configured-cash")continue;throw new FileNotFoundException(file);}
                var reply=JsonSerializer.Deserialize<StarterStoryReply>(File.ReadAllText(file))!;
                Check(reply is{TaskFlowVersion:MobileTaskFlowContract.Version,Accepted:true,State:not null,Menu:not null,InventoryContext:not null},phase+" current actual TCP state");
                var state=reply.State!;int calls=0;long selected=0;bool direction=false;
                _ui.ShowMobileStarter261(new(MobileStarter261LoadState.Ready,reply,null,""),new object(),"真实任务测试",_=>false,()=>{},
                    equipItem:(id,equip)=>{calls++;selected=id;direction=equip;return false;},taskItemCapabilities:caps);
                await Frames();var panel=Walk(_ui).OfType<SourcePrefabView>().Single(p=>!p.IsQueuedForDeletion());
                Check(panel.SourcePath=="Assets/Resources/NpcMainWindow.prefab",phase+" real source NPC panel");
                string text=string.Join("\n",Walk(panel).OfType<RichTextLabel>().Select(x=>x.Text));
                Check(text.Contains("铜钱："+state.Cash),phase+" exact Cash displayed "+state.Cash);
                foreach(var item in state.Items)
                {
                    Check(text.Contains(item.Name),phase+" real item name");
                    var cap=caps.Single(c=>c.DefinitionIdentity==item.SourceCatalogSha256);
                    var button=Walk(panel).OfType<Button>().SingleOrDefault(b=>b.Name=="MobileTaskEquipment"+item.InstanceId);
                    if(!cap.CanEquip){Check(button is null,phase+" grant-only has no equip control");continue;}
                    Check(button is not null&&!button.Disabled&&Walk(button.GetParent()).OfType<Label>().Any(label=>label.Text==(item.EquipmentSlot==0?"装备 ":"卸下 ")+item.Name),phase+" actual location control label");
                    var scroll=Walk(panel).OfType<SourceScrollRegion>().Single(s=>s.Name=="MobileStarter261OptionsScroll");scroll.RefreshBounds();
                    var row=CanvasRect(button!);var clip=CanvasRect(scroll);float scale=scroll.GetGlobalTransformWithCanvas().Scale.Y;
                    if(row.Position.Y<clip.Position.Y||row.End.Y>clip.End.Y)scroll.SetOffset(scroll.Offset+(row.Position.Y-clip.Position.Y)/scale);
                    await Frames();var hit=CanvasRect(button!).Intersection(CanvasRect(scroll)).Intersection(GetViewport().GetVisibleRect());
                    Check(hit.Size.X>10&&hit.Size.Y>10,phase+" visible real pointer region");var point=hit.GetCenter();int before=calls;
                    using var motion=new InputEventMouseMotion{Position=point,GlobalPosition=point};
                    using var pressed=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=true,ButtonMask=MouseButtonMask.Left};
                    using var released=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false};
                    GetViewport().GuiReleaseFocus();GetViewport().PushInput(motion,true);await Frames(1);
                    GetViewport().PushInput(pressed,true);await Frames(1);
                    GetViewport().PushInput(released,true);await Frames();
                    Check(calls==before+1&&selected==item.InstanceId&&direction==(item.EquipmentSlot==0),phase+" pointer routes exact instance and equip direction once");
                }
                Check(text.Contains(state.Items.Any(i=>i.EquipmentSlot>0)?"武器位已装备":"背包格"),phase+" bag and equipped are visibly distinct");
                _ui.CloseMobileStarter261();await Frames();
            }
            Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{passed=true,checks=_checks,scope="Actual Godot retained source UI and pointer events; sanitized real TCP state; callbacks only, no pixel or second network claim"}));
            GD.Print("TASK_EQUIPMENT_UI_FINALPASS "+_checks);await Finish(0);
        }
        catch(Exception ex){GD.PrintErr("TASK_EQUIPMENT_UI_FAIL "+ex);await Finish(1);}
    }
}
