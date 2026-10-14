using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using Environment=System.Environment;

namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    internal async Task RunOwnerHpWireAcceptance(string control,string output)
    {
        var checks=new List<string>();string stage="start";
        void Check(bool ok,string name){stage=name;if(!ok)throw new InvalidOperationException(name);checks.Add(name);GD.Print("PASS OWNER_HP_WIRE "+name);}
        async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        async Task Until(Func<bool> test,string name){stage=name;long end=Environment.TickCount64+120000;while(!test()){if(Environment.TickCount64>end)throw new TimeoutException(name);await Frame();}}
        T Find<T>(string name)where T:Node=>_ui.FindChild(name,true,false) as T??throw new InvalidOperationException("missing_"+name);
        void Press(string name){var button=Find<Button>(name);if(button.Disabled)throw new InvalidOperationException("disabled_"+name);button.EmitSignal(Button.SignalName.Pressed);}
        string HpText(){var hud=typeof(GameUi).GetField("_adventureHud",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(_ui) as SourcePrefabView;return hud?.Component<Label>("$hpLbl")?.Text??"";}
        try
        {
            Check(_mobileOwnerHpFixtureEnabled&&!_mobileRepeatedEnabled&&!_mobileOnePathEnabled,"explicit fixture flag no movement profile");
            Press("RegisterButton");Find<LineEdit>("RegistrationUsername").Text="hpqa"+Guid.NewGuid().ToString("N")[..12];
            Find<LineEdit>("RegistrationPassword").Text=Guid.NewGuid().ToString("N");Press("RegisterConfirmButton");
            await Until(()=>_authenticated&&_mobileCatalog is {CanCreate:true}&&_ui.FindChild("CreateCharacterButton",true,false) is Button,"actual auth catalog");
            Find<LineEdit>("CharacterName").Text="属性试侠"+Guid.NewGuid().ToString("N")[..6];Press("CreateCharacterButton");
            await Until(()=>_mobileCreation is null&&_ui.FindChild("EnterSelectedCharacter",true,false) is Button {Disabled:false},"actual created selection");
            Press("EnterSelectedCharacter");
            await Until(()=>_adventure.GeometryReady&&_adventure.HeroReady&&_mobile?.Presentation.Hero is not null&&_mobile.Objects.Count==2,"actual map and hero resources loaded");
            var client=_mobile!;var hero=client.Presentation.Hero!;var actor=_adventure.Player;long creates=client.CreateCount,loads=client.LoadCount;
            Check(client.EnableOwnerHpAdmission&&client.ObservedOpcodes.Contains((ushort)42)&&client.ObservedOpcodes.Contains((ushort)82),"actual auth select45 enter42 create82 complete");
            Check(actor is {NativePresentation:true,SourceMeshCount:>0},"actual original hero mesh instantiated");
            await Until(()=>HpText()==$"{hero.Hp}/{hero.MaxHp}","initial82 HP label");
            string before=HpText();var scope=client.HeroAttributes!;var events=new List<uint>();scope.PropertyChanged+=events.Add;
            string command=Path.Combine(control,"command-1.json");File.WriteAllText(command+".pending",JsonSerializer.Serialize(new{characterId=client.HeroGuid.Uid}));File.Move(command+".pending",command);
            await Until(()=>File.Exists(Path.Combine(control,"result-1.json"))&&client.Presentation.CurrentHp==75&&HpText()==$"75/{hero.MaxHp}","real checker socket85 updates actual HP label");
            Check(ReferenceEquals(hero,client.Presentation.Hero)&&ReferenceEquals(actor,_adventure.Player)&&client.CreateCount==creates&&client.LoadCount==loads,"HP-only no hero replacement or model reload");
            Check(events.SequenceEqual(new uint[]{1003})&&scope.ReadRaw(3)==75,"actual write-before1003 overlay");
            Check(_ui.AdventureNotice.Contains("HP同步测试数据")&&_ui.AdventureNotice.Contains("fixture"),"HUD explicitly labels fixture not combat");
            double ratio=client.Presentation.CurrentHpRatio;
            var actualHud=(SourcePrefabView)typeof(GameUi).GetField("_adventureHud",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(_ui)!;
            float actualFill=actualHud.At<SourcePrefabImage>("$myHpSlider/fg")!.Fill;
            Check(ratio==Math.Clamp(75d/hero.MaxHp,0,1)&&Math.Abs(actualFill-(float)ratio)<0.000001f,"existing HP bar actual fill reads overlay");
            string after=HpText();LeaveCharacter();await Until(()=>client.Phase==MobileBootstrapPhase.Authenticated&&_ui.Page=="characters","actual leave retires world");
            Check(!scope.Active&&client.HeroAttributes is null&&client.Presentation.CurrentHp is null,"Godot leave clears HP overlay");
            var report=new{status="PASS",kind="fixture checker -> real socket -> Godot HP widget",checks,initialHpText=before,updatedHpText=after,hpRatio=ratio,hpWidgetFill=actualFill,
                heroCreationIdentityPreserved=true,actorReferencePreserved=true,createCount=creates,mapLoadCount=loads,actualGodotVersion=Engine.GetVersionInfo()["string"].AsString(),
                displayServer=DisplayServer.GetName(),visualPixelInspection=false,scope="Engine-loaded actual scene, mesh and existing label/bar application. No combat, original Player cadence, saved HP or arbitrary replay detection."};
            File.WriteAllText(Path.Combine(output,"report.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
        }
        catch(Exception e){File.WriteAllText(Path.Combine(output,"report.json"),JsonSerializer.Serialize(new{status="FAIL",stage,kind=e.GetType().Name,message=e.Message,checks}));throw;}
        finally {MobileRetireConnection();}
    }
}
