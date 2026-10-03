using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.QA;

public partial class SourceUiConfigurationProbe : Node
{
    private GameUi _ui=null!;private int _checks;
    private WorldSnapshot Snapshot(RuntimeConfigurationProvenance? config,string mode="unity-source")=>new(){RuntimeMode=mode,Configuration=config,SelfId=1,MapId=10001,NativeCombat=new(){Enabled=true,HostProvenance="NEW_RECONSTRUCTION",Ruleset="test-new-rules"},Players=[new(){Id=1,Name="来源测试",MapId=10001,Level=1,Hp=120,MaxHp=120,Mp=0,MaxMp=0,NativeExperience=77,CombatStatus="source-timing-new-combat-host"}]};
    public override async void _Ready()
    {
        try
        {
            GetTree().Root.Size=new Vector2I(1440,900);GetTree().Root.ContentScaleSize=new Vector2I(1440,900);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;await Frames();var layer=new CanvasLayer();AddChild(layer);_ui=new GameUi();layer.AddChild(_ui);await Frames();
            var config=new RuntimeConfigurationProvenance{ValueAuthority="NEW-over-Unity",SourceCommit="10997606fbcb870f23762487239e6a5fa9f7db72",ConfigSha256=new string('a',64),ManifestSha256=new string('b',64),ChangedFieldCount=40,FieldOriginsTruncated=true,Notice="包含人工NEW字段覆盖；提取基准不表示改后值仍为原版。",FieldOrigins=Enumerable.Range(1,5).Select(i=>new ConfigurationFieldOrigin{Table="quest",Id=(uint)(1200+i),Field="reward",Origin="NEW"}).ToList()};
            _ui.HandlePacket(new Packet(Op.AuthResult,JsonSerializer.SerializeToUtf8Bytes(new AuthResult{Success=true,RuntimeMode="unity-source",Configuration=config},WireJson.Options)));Check(_ui.SourceConfigurationSummary.Contains(config.Notice),"authentication configuration notice is retained before world entry");
            _ui.ShowWorld();_ui.UpdateWorld(Snapshot(config),0);await Frames();var hud=View("UnityMainWindow");var name=hud.Component<Label>("$playerName")!;
            Check(name.Text=="来源测试"&&hud.Component<Label>("$lblexp")!.Text=="77","original narrow player and XP labels contain no provenance paragraph");Check(hud.Component<Label>("$hpLbl")!.Text=="120/120"&&hud.Component<Label>("$mpLbl")!.Text=="0/0","live combat labels retain only server numeric values");
            Check(name.TooltipText.Contains("NEW-over-Unity")&&name.TooltipText.Contains(config.Notice)&&name.TooltipText.Contains("修改字段数：40"),"original name control exposes exact server authority and notice");Check(name.TooltipText.Contains("quest[1201].reward：NEW")&&name.TooltipText.Contains("仅列 4 项")&&!name.TooltipText.Contains("quest[1205]"),"bounded provenance excerpt does not claim a complete field list");Check(name.MouseFilter==Control.MouseFilterEnum.Pass,"source name tooltip receives hover without a replacement control");
            Check(hud.Component<Label>("$hpLbl")!.TooltipText.Contains("NEW_RECONSTRUCTION"),"rebuilt combat provenance stays distinct from exported data authority");var notice=View("UnityLegacyPromptBubblingBox");Check(notice.IsVisibleInTree()&&notice.Component<Label>("Label")!.Text.Contains("NEW 覆盖（40 项）"),"edited values trigger one concise original Prompt");
            _ui.SetStatus("服务器任务状态已确认");_ui.UpdateWorld(Snapshot(config),0);await Frames();Check(notice.Component<Label>("Label")!.Text=="服务器任务状态已确认","repeated snapshots do not overwrite newer server notices with provenance spam");
            var baseline=config with{ValueAuthority="Unity-unmodified",ChangedFieldCount=0,FieldOrigins=[],FieldOriginsTruncated=false,ConfigSha256="",ManifestSha256="",Notice="原始导出值；战斗宿主规则另标NEW。"};_ui.ShowWorld();_ui.UpdateWorld(Snapshot(baseline),0);await Frames();hud=View("UnityMainWindow");
            Check(hud.Component<Label>("$playerName")!.TooltipText.Contains("Unity-unmodified")&&hud.Component<Label>("$hpLbl")!.TooltipText.Contains("NEW_RECONSTRUCTION"),"unmodified data does not relabel reconstructed combat as original");
            _ui.UpdateWorld(Snapshot(null),0);await Frames();Check(_ui.SourceConfigurationSummary=="服务器未提供配置来源声明","runtime mode alone cannot claim unmodified data");_ui.UpdateWorld(Snapshot(null,"demo-fixture"),0);await Frames();Check(_ui.SourceConfigurationSummary=="演示服务配置","demo fixture does not claim original data authority");
            _ui.QueueFree();await Frames();GC.Collect();GC.WaitForPendingFinalizers();await Frames();GD.Print($"SOURCE_UI_CONFIGURATION_PROBE PASS checks={_checks} synthetic=true TCP=false screenshots=false");GetTree().Quit();
        }
        catch(Exception e){GD.PushError("SOURCE_UI_CONFIGURATION_PROBE FAIL "+e);GetTree().Quit(1);}
    }
    private static IEnumerable<Node> Walk(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var child in Walk(c))yield return child;}
    private SourcePrefabView View(string name)=>Walk(_ui).OfType<SourcePrefabView>().First(v=>v.Name==name&&!v.IsQueuedForDeletion());
    private void Check(bool value,string message){if(!value)throw new Exception(message);_checks++;GD.Print("SOURCE_UI_CONFIGURATION_CHECK "+message);}
    private async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
}
