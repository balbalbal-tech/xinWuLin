using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.UI;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// QA invokes the same UI entry methods as buttons; all admission/state comes from the real Host socket.
public partial class CanonicalCreatureHostAcceptance : Node
{
    private BusinessMain? main; private string output=""; private bool ownedOutput; private readonly List<string> checks=[];
    private static ObjGuid Npc=>ObjGuid.Create(24849,10);
    private static object? Field(object o,string n)=>o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(o);
    private static void Invoke(object o,string n,params object[] args)=>o.GetType().GetMethod(n,BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(o,args);
    private void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);checks.Add(name);GD.Print("PASS CANONICAL_HOST "+name);}
    private async Task Until(Func<bool> condition,string name){long end=System.Environment.TickCount64+45000;while(!condition()){if(System.Environment.TickCount64>end)throw new TimeoutException(name);main?._Process(.016);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}}
    private async Task<JsonElement> Control(string id,string op,long? revision=null,long? hp=null,long? maxHp=null)
    {
        string request=Path.Combine(output,id+".request.json"), response=Path.Combine(output,id+".response.json");
        File.WriteAllText(request+".tmp",JsonSerializer.Serialize(new{id,op,expectedRevision=revision,hp,maxHp}));File.Move(request+".tmp",request);
        await Until(()=>File.Exists(response),"Host local test controller "+id);
        var result=JsonDocument.Parse(File.ReadAllText(response)).RootElement.Clone();
        if(result.GetProperty("status").GetString()!="OK")throw new InvalidOperationException(result.ToString());return result.GetProperty("state").Clone();
    }
    public override async void _Ready()
    {
        try{
            var args=OS.GetCmdlineUserArgs();int at=Array.IndexOf(args,"--canonical-host-output");if(at<0||at+1>=args.Length)throw new InvalidOperationException("output required");output=args[at+1];if(!Path.IsPathRooted(output)||Directory.Exists(output)||File.Exists(output))throw new InvalidOperationException("fresh absolute output required");Directory.CreateDirectory(output);ownedOutput=true;
            main=new BusinessMain{WorldProfileOverride=BusinessWorldProfile.MobileDecompressedBootstrapV1};AddChild(main);main.SetProcess(false);
            Invoke(main,"MobileAuthenticate","canonical_engine","test_only_password_123",true);
            await Until(()=>Field(main,"_authenticated") is true && Field(main,"_mobileCatalog") is AdventureCreationCatalog{CanCreate:true},"actual auth and creation catalog");
            Check(Field(main,"_mobile") is MobileBootstrapClient{Phase:MobileBootstrapPhase.Authenticated},"real TCP authentication accepted exact profile");
            Invoke(main,"MobileCreateCharacter","引擎侠客",1011u,"male");var ui=(GameUi)Field(main,"_ui")!;
            await Until(()=>Field(ui,"_sourceSelectedCharacter") is uint id && id!=0 && Field(main,"_mobileCreateIntent") is null,"actual saved character create");uint character=(uint)Field(ui,"_sourceSelectedCharacter")!;
            Invoke(main,"MobileOnRequest",Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character});
            var view=(AdventureView)Field(main,"_adventure")!;
            await Until(()=>view.HeroReady && Field(view,"ordinaryObjects") is OrdinaryObjectActorAdapter{ActorCount:1},"actual geometry45 Hero82 and ordinary82");
            var client=(MobileBootstrapClient)Field(main,"_mobile")!;var scope=client.OrdinaryScope!;var adapter=(OrdinaryObjectActorAdapter)Field(view,"ordinaryObjects")!;var entry=scope.Registry.FindController(Npc)!;var body=(CreatureCreateBody)entry.Snapshot().Body;
            Check(ReferenceEquals(adapter.Scope,scope)&&client.Phase==MobileBootstrapPhase.InMap,"real geometry attached same scope before Ready admission");
            Check(body.Values32[4]==80&&body.Values32[5]==1&&body.Values32[6]==0&&body.Values32[7]==0&&body.Values32[18]==-1&&body.Values32[23]==0&&body.Values32[24]==3035&&body.Values64[3]==100&&body.Values64[4]==100,"canonical level team weapons HP values received");
            Check(body.Locatable.LifeTimeMilliseconds==-1&&body.Locatable.SpawnElapsedMilliseconds>0&&body.Locatable.Direction==new Vector3f(-1,0,0)&&body.Unit.CharPrototypeId==1116&&body.Locatable.ModelId==4075,"canonical lifetime age direction prototype model received");
            Check(adapter.Actor(Npc)!.SourceMeshCount>0&&adapter.DisplayName(Npc)=="野叟（游戏指引）"&&!adapter.Actor(Npc)!.Dead,"actual mesh name and live actor");
            var position=adapter.Actor(Npc)!.Position;var map=Field(view,"_map")!;var wire=body.Locatable.Position;var expected=(Vector3)map.GetType().GetMethod("RenderActorPosition")!.Invoke(map,[new Vec3(wire.X,wire.Y,wire.Z)])!;Check(position.IsEqualApprox(expected),"actual actor position matches received82 ground projection");
            uint age=body.Locatable.SpawnElapsedMilliseconds;var before=await Control("capture","capture");var changed=await Control("health","health",before.GetProperty("revision").GetInt64(),0,120);
            Check(changed.GetProperty("sameCreation").GetBoolean()&&changed.GetProperty("dead").GetBoolean(),"real canonical health transaction retains creation");
            Invoke(main,"MobileLeaveCharacter");await Until(()=>client.Phase==MobileBootstrapPhase.Authenticated&&Field(main,"_leaving") is false,"actual leave completion");Check(!scope.Registry.Active&&adapter.ActorCount==0,"leave retires original entity scope");
            Invoke(main,"MobileOnRequest",Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character});
            await Until(()=>view.HeroReady&&Field(view,"ordinaryObjects") is OrdinaryObjectActorAdapter a&&a.ActorCount==1&&!ReferenceEquals(a.Scope,scope),"actual reselect discovery");
            adapter=(OrdinaryObjectActorAdapter)Field(view,"ordinaryObjects")!;var next=client.OrdinaryScope!;body=(CreatureCreateBody)next.Registry.FindController(Npc)!.Snapshot().Body;
            Check(body.Values64[3]==0&&body.Values64[4]==120&&body.Unit.IsDead&&body.Locatable.SpawnElapsedMilliseconds>=age&&adapter.Actor(Npc)!.Dead,"new discovery carries committed HP dead and continued age into actual Actor");
            var final=await Control("retire","retire",changed.GetProperty("revision").GetInt64());await Until(()=>next.Registry.Count==0&&adapter.ActorCount==0,"actual Ready known subject83");Check(!final.GetProperty("live").GetBoolean(),"real Host retirement emits83 and removes actor");
            File.WriteAllText(Path.Combine(output,"report.json"),JsonSerializer.Serialize(new{status="PASS",checks=checks.Count,passed=checks,actualHost=true,actualGodot=true,authStateInjection=false,npcHpBarImplemented=false,initialAge=age,finalAge=body.Locatable.SpawnElapsedMilliseconds,actorPosition=new{position.X,position.Y,position.Z}}));GetTree().Quit(0);
        }catch(Exception error){GD.PrintErr("CANONICAL_HOST_QA_FAILED "+error);try{if(ownedOutput)File.WriteAllText(Path.Combine(output,"failure.json"),JsonSerializer.Serialize(new{status="FAIL",error=error.ToString(),passed=checks}));}catch(IOException reportError){GD.PrintErr("QA_REPORT_WRITE_FAILED "+reportError.Message);}finally{GetTree().Quit(1);}}
    }
}
