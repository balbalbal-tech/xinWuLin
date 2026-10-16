using Godot;
using System.Reflection;
using Jianxia2.Client.UI;
using Jianxia2.Client.Networking.MobileBootstrap;
public partial class MobileSystemChatHudCheck : Node
{
    int checks;
    void Check(bool ok,string name) { if(!ok)throw new InvalidOperationException(name);checks++; }
    static void Field(object obj,string name,object value)=>obj.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(obj,value);
    public override async void _Ready()
    {
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        GameUi? ui=null;
        try
        {
            var entries=new MobileSystemAnnouncement[]{new(1,100,"旧公告"),new(2,200,"[url=https://invalid]新公告[/url]")};
            Check(GameUi.MobileSystemChatText(new(200,entries))==entries[1].Text+"\n旧公告","newest first");
            Check(GameUi.MobileSystemChatText(new(60099,entries)).Contains("旧公告"),"59999ms retained");
            Check(GameUi.MobileSystemChatText(new(60100,entries))==entries[1].Text,"60000ms expires");
            Check(GameUi.MobileSystemChatText(new(60200,entries))=="","all expired");
            Check(GameUi.MobileSystemChatText(new(99,entries))=="","future time not treated fresh");
            Check(GameUi.MobileSystemChatText(new(200,new[]{new MobileSystemAnnouncement(1,100,"同文"),new(2,200,"同文")}))=="同文\n同文","duplicate receives preserved");
            ui=new GameUi{WantedEnvelopeProbeOnly=true,Size=new(1920,1080)};AddChild(ui);
            typeof(GameUi).GetProperty("Page")!.SetValue(ui,"adventure");
            var hud=SourcePrefabView.Create(ui,"MainWindow",exclusiveTextureLifetime:true);hud.ShowRoot();
            Field(ui,"_adventureHud",hud);Field(ui,"_mobileHudMap",new MobileMapPresentation(Guid.NewGuid(),1,1,default,default,default));
            typeof(GameUi).GetMethod("ArrangeMobileBootstrapHud",BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(ui,new[]{hud});
            var label=hud.Component<Label>("$chatLabel")!;
            Check(hud.SourcePath=="Assets/Resources/UI/Forms/MainWindow.prefab"&&label.MaxLinesVisible==4,"actual source HUD existing line geometry");
            ui.SetMobileBootstrapNotice("普通载入状态");var ordinary=label.Text;
            ui.UpdateMobileSystemChat(new(200,entries));
            Check(label.Text==entries[1].Text+"\n旧公告","plain Label keeps markup literal");
            ui.SetMobileBootstrapNotice("后续同步状态");
            Check(label.Text.StartsWith("[url=")&&label.TooltipText.Contains("后续同步状态"),"ordinary refresh cannot overwrite live announcement");
            ui.UpdateMobileSystemChat(new(60200,entries));
            Check(label.Text.Contains("后续同步状态"),"expiry restores latest notice");
            ui.UpdateMobileSystemChat(new(200,entries));ui.UpdateMobileSystemChat(null);
            Check(label.Text.Contains("后续同步状态"),"retired scope clears displayed announcements");
            typeof(GameUi).GetMethod("ResetMobileBootstrapHud",BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(ui,null);
            Check((string)typeof(GameUi).GetField("_mobileSystemChatText",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(ui)! == "","HUD reset clears cache");
            ui.Free();ui=null;await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            var fonts=(Dictionary<string,FontFile>)typeof(SourceFonts).GetField("Cache",BindingFlags.NonPublic|BindingFlags.Static)!.GetValue(null)!;
            foreach(var font in fonts.Values)font.Fallbacks.Clear();foreach(var font in fonts.Values)font.Dispose();fonts.Clear();
            GD.Print($"MOBILE_SYSTEM_CHAT_PASS checks={checks}");GetTree().Quit(0);
        }
        catch(Exception e){if(ui is not null&&GodotObject.IsInstanceValid(ui))ui.Free();GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
