using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;
using System.Reflection;
namespace Jianxia2.Client.QA;

// Actual retained original NPC controls and viewport input; synthetic confirmed
// views only. Real NPC/network/save acceptance is tested separately by TCP.
public partial class RootWeaponSupplyUiProbe:Node
{
    private int _checks;
    private static IEnumerable<Node> Nodes(Node root){yield return root;foreach(Node child in root.GetChildren())foreach(var n in Nodes(child))yield return n;}
    private void Check(bool value,string label){if(!value)throw new InvalidDataException(label);_checks++;GD.Print("ROOT_WEAPON_UI_PASS "+label);}
    private async Task Frames(int count=3){for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private async Task Click(Button button)
    {
        var p=button.GetGlobalTransformWithCanvas()*(button.Size/2);
        Check(GetViewport().GetVisibleRect().HasPoint(p),"button center inside viewport");
        foreach(bool down in new[]{true,false})
        {GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=down,Position=p,GlobalPosition=p,ButtonMask=down?MouseButtonMask.Left:0},true);await Frames(1);}
    }
    public override async void _Ready()
    {
        try
        {
            GetWindow().Size=new(960,600);GetWindow().ContentScaleSize=Vector2I.Zero;
            var ui=new GameUi{WantedEnvelopeProbeOnly=true,MouseFilter=Control.MouseFilterEnum.Ignore};AddChild(ui);ui.SetProcess(false);
            var flags=BindingFlags.Instance|BindingFlags.NonPublic;
            typeof(GameUi).GetProperty("WantedEnvelopeProbeOnly",flags)!.SetValue(ui,false);
            typeof(GameUi).GetProperty(nameof(GameUi.Page))!.SetValue(ui,"adventure");ui.Theme=Ui.MakeTheme();Ui.Fill(ui);
            var page=new Control{MouseFilter=Control.MouseFilterEnum.Ignore};var modal=new Control{Visible=false,MouseFilter=Control.MouseFilterEnum.Stop};
            ui.AddChild(page);Ui.Fill(page);ui.AddChild(modal);Ui.Fill(modal);
            typeof(GameUi).GetField("_page",flags)!.SetValue(ui,page);typeof(GameUi).GetField("_modal",flags)!.SetValue(ui,modal);
            int claims=0;object token=new();
            MobileRootWeaponSupplyState state=new(){Sequence=1,OwnerRevision=1,PlayerRevision=1,ActorRevision=1,ContactToken=new('a',64),ContactExpiresMs=1,NpcCreation=1,CanGrant=true,FreeCells=61,Weight=36,MaximumWeight=1000};
            void Show(RootWeaponSupplySnapshot snapshot){token=new();ui.ShowMobileRootWeapons(snapshot,token,"验收角色",()=>{claims++;return true;},ui.CloseMobileRootWeapons);}
            Button Pair()=>Nodes(ui).OfType<Button>().Single(b=>b.Name=="RootWeaponsPair"&&!b.IsQueuedForDeletion());
            Show(new(state,false,""));await Frames();
            var panel=Nodes(ui).OfType<SourcePrefabView>().Single(p=>!p.IsQueuedForDeletion());
            Check(ui.MobileRootWeaponsOpen&&ui.MobileRootWeaponsCurrent(token)&&panel.SourcePath=="Assets/Resources/NpcMainWindow.prefab","original retained NPC prefab and exact token");
            Check(!Pair().Disabled&&claims==0,"open never grants and explicit pair enabled");
            await Click(Pair());Check(claims==1&&Pair().Disabled,"actual pointer one request then disabled");
            Pair().EmitSignal(Button.SignalName.Pressed);Check(claims==1,"double press no second request");
            var old=Pair();Show(new(state,true,""));await Frames();Check(Pair().Disabled&&claims==1,"pending view stays disabled");
            if(GodotObject.IsInstanceValid(old))old.EmitSignal(Button.SignalName.Pressed);Check(claims==1,"retired token cannot grant");
            Show(new(state,false,"root_weapon_supply_contact_moved_or_recreated"));await Frames();Check(Pair().Disabled&&claims==1,"named invalid contact cannot grant");
            Show(new(state with{HasExtension=true,CanGrant=false,Sequence=2},false,""));await Frames();
            Check(Pair().Disabled&&claims==1,"confirmed owned pair cannot repeat");
            Show(new(state with{ContactToken="",CanGrant=false,ContactExpiresMs=0,NpcCreation=0},false,""));await Frames();
            Check(Pair().Disabled&&claims==1,"state only no implicit menu permission");
            GetWindow().Size=new(640,600);Show(new(state,false,""));await Frames();
            Check(GetViewport().GetVisibleRect().Intersects(Pair().GetGlobalTransformWithCanvas()*new Rect2(Vector2.Zero,Pair().Size)),"narrow original option remains visible");
            var retired=Pair();ui.CloseMobileRootWeapons();if(GodotObject.IsInstanceValid(retired))retired.EmitSignal(Button.SignalName.Pressed);
            Check(!ui.MobileRootWeaponsOpen&&!ui.MobileRootWeaponsCurrent(token)&&claims==1,"close revokes actual old button");
            ui.QueueFree();await Frames();GD.Print("ROOT_WEAPON_UI_FINALPASS "+_checks);GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError("ROOT_WEAPON_UI_FAIL "+e);GetTree().Quit(1);}
    }
}
