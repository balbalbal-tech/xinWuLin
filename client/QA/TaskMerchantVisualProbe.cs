using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Packet=Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.QA;

// Replays the exact admitted snapshot captured from a real TCP task world.
// Does not claim live engine networking or recovered original merchant geometry.
public partial class TaskMerchantVisualProbe : Node
{
    public override async void _Ready()
    {
        OrdinaryObjectActorAdapter? adapter=null;string? output=null;var passed=new List<string>();bool success=false;string error="";
        void Check(bool value,string label){if(!value)throw new InvalidDataException(label);passed.Add(label);GD.Print("PASS MERCHANT_VISUAL "+label);}
        async Task Until(Func<bool> condition){long limit=System.Environment.TickCount64+60000;while(!condition()){if(System.Environment.TickCount64>limit)throw new TimeoutException("merchant visual load");await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}}
        try
        {
            string[] args=OS.GetCmdlineUserArgs();string Arg(string key){int i=Array.IndexOf(args,key);return i>=0&&i+1<args.Length?args[i+1]:throw new ArgumentException(key);}
            string input=Arg("--task-merchant-input"),requested=Arg("--task-merchant-output");
            if(!Path.IsPathRooted(input)||!Path.IsPathRooted(requested)||Directory.Exists(requested)||File.Exists(requested))throw new InvalidDataException("fresh paths required");
            Directory.CreateDirectory(requested);output=requested;
            using var meta=JsonDocument.Parse(File.ReadAllText(Path.Combine(input,"merchant-snapshot.json")));
            var m=meta.RootElement;Check(m.GetProperty("origin").GetString()=="actual-current-TCP-admitted-snapshot-reencoded82","input origin explicitly TCP snapshot not original raw bytes");
            var hero=new ObjGuid(m.GetProperty("hero").GetUInt64());var instance=new InstGuid(m.GetProperty("instance").GetUInt64());
            var descriptor=MobileConfiguredSpawnCatalog.NonCombatNpcs.Single();var guid=ObjGuid.Create(descriptor.RuntimeUid,10);
            var scope=new New_OrdinaryRenderScope(hero,instance,2,OrdinaryAdmissionPolicy.CanonicalCreatureV1,configuredSpawns:new[]{descriptor});
            adapter=new();AddChild(adapter);adapter.Initialize(scope,()=>true,p=>new Vector3(p.X,p.Y,p.Z),ProjectSettings.GlobalizePath("res://"));
            var packet=new Packet(82,File.ReadAllBytes(Path.Combine(input,"merchant82.bin")));adapter.Receive(packet);
            await Until(()=>adapter.ActorCount==1||adapter.Failure is not null);
            Check(adapter.Failure is null&&adapter.ActorCount==1,"actual ordinary adapter publishes one loaded actor");
            var actor=adapter.Actor(guid)!;var entry=scope.Registry.FindController(guid)!;
            Check(descriptor.Role==MobileConfiguredSpawnRole.NonCombatNpc&&entry.Snapshot().Body.Unit.CharPrototypeId==1438&&entry.Snapshot().Body.Locatable.ModelId==4115,"original NPC identity and noncombat role retained");
            Check(actor.EntityId==24834&&actor.ModelPath=="res://assets/characters/npc_10069.gltf"&&actor.SourceMeshCount>0,"actual repository merchant mesh is loaded onto merchant entity");
            Check(adapter.DisplayName(guid)=="武器店老板"&&actor.OverheadHealth is null,"original merchant name and no combat health presentation");
            object? Field(string name)=>typeof(ActorView).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(actor);
            Check(Field("_snapshotMotion") is null&&Field("_predictedMotion") is null&&Field("_weaponAttachment") is null&&Field("_mountModel") is null,"no player prediction locomotion weapon or mount capabilities");
            ulong actorId=actor.GetInstanceId();object creation=entry.CreationIdentity;adapter.Receive(packet);
            Check(adapter.Actor(guid)!.GetInstanceId()==actorId&&ReferenceEquals(entry.CreationIdentity,creation),"duplicate82 retains exact entity and creation");
            adapter.Receive(MobileWorldCodec.EncodeRemoveObject(guid));Check(adapter.ActorCount==0&&!entry.Alive,"83 retires actual actor and registry");
            adapter.Receive(packet);await Until(()=>adapter.ActorCount==1||adapter.Failure is not null);
            Check(adapter.Failure is null&&!ReferenceEquals(scope.Registry.FindController(guid)!.CreationIdentity,creation)&&adapter.Actor(guid)!.GetInstanceId()!=actorId,"recreated merchant receives new lifetime");
            scope.Retire();adapter._Process(0);Check(adapter.ActorCount==0,"owner retirement removes presentation");success=true;
        }
        catch(Exception e){error=e.ToString();GD.PrintErr(error);}
        finally{adapter?.Retire();if(output is not null)File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{success,error,passed,recoveredUnityConvertedMerchantGeometry=true,display=DisplayServer.GetName()},new JsonSerializerOptions{WriteIndented=true}));GetTree().Quit(success?0:1);}
    }
}
