using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.QA;

// Synthetic TCP peer; actual BusinessMain geometry callback, sole registry and Godot adapter.
public partial class CanonicalCreatureClientAcceptance : Node
{
    private readonly List<string> checks=[]; private BusinessMain? main;
    private void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);checks.Add(name);GD.Print("PASS CANONICAL_CLIENT "+name);}
    private static object? Field(object o,string n)=>o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(o);
    private static void Set(object o,string n,object? v)=>o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(o,v);
    private async Task Until(Func<bool> condition,string name){long end=System.Environment.TickCount64+120000;while(!condition()){if(System.Environment.TickCount64>end)throw new TimeoutException(name);main?._Process(.016);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}}
    private static ObjGuid Npc=>ObjGuid.Create(24849,10);
    private async Task SendNpc(OrdinaryCreatureFixture f,CreatureCreateBody? b=null){await f.SendWorld(MobileWorldCodec.EncodeCreateObject(new(Npc,b??OrdinaryCreatureFixture.Npc()),OrdinaryCreatureFixture.HeroGuid));await f.WaitIncoming();main!._Process(.016);}
    public override async void _Ready()
    {
        string? output=null;
        try{
            var args=OS.GetCmdlineUserArgs();int at=Array.IndexOf(args,"--canonical-client-output");if(at<0||at+1>=args.Length)throw new InvalidOperationException("fresh output required");string requested=args[at+1];if(!Path.IsPathRooted(requested)||Directory.Exists(requested)||File.Exists(requested))throw new InvalidOperationException("fresh output required");Directory.CreateDirectory(requested);output=requested;
            await using var f=await OrdinaryCreatureFixture.Open();var c=f.Client;
            main=new BusinessMain{WorldProfileOverride=BusinessWorldProfile.MobileDecompressedBootstrapV1};AddChild(main);main.SetProcess(false);Set(main,"_mobile",c);Set(main,"_authenticated",true);Set(main,"_selected",(uint)77);
            var view=(AdventureView)Field(main,"_adventure")!;
            await f.Authenticate();await f.Loading();await Until(()=>c.Phase==MobileBootstrapPhase.AwaitingEnter,"geometry ready");var ready=await f.Read();Check(ready.Opcode==45&&ready.Payload.Length==0,"actual geometry emits original45");
            var adapter=(OrdinaryObjectActorAdapter)Field(view,"ordinaryObjects")!;var scope=c.OrdinaryScope!;Check(ReferenceEquals(scope,adapter.Scope)&&scope.Registry.Count==0,"same facade scope attached before45/42");
            await f.EnterHero();await Until(()=>view.HeroReady,"actual hero");Check(view.MobileActorCount==1,"Hero stays outside ordinary adapter");
            var held=new TaskCompletionSource();var release=new TaskCompletionSource();adapter.BeforePublish=async (_,stop)=>{held.TrySetResult();await release.Task;};
            await SendNpc(f);await Until(()=>held.Task.IsCompleted,"first NPC load held");var entry=scope.Registry.FindController(Npc)!;var creation=entry.CreationIdentity;
            var update=OrdinaryCreatureFixture.Npc();update.Values64[3]=60;update.Locatable.SpawnElapsedMilliseconds=2345;update.Creature.NameOverride="真实后续快照";await SendNpc(f,update);
            Check(ReferenceEquals(entry,scope.Registry.FindController(Npc))&&ReferenceEquals(creation,entry.CreationIdentity)&&adapter.ActiveLoads==1,"refresh while pending retains creation and single load");release.SetResult();await Until(()=>adapter.ActorCount==1&&adapter.ActiveLoads==0,"NPC actual mesh");
            Check(adapter.Actor(Npc)!.SourceMeshCount>0&&adapter.DisplayName(Npc)=="真实后续快照","actual actor publishes latest snapshot after await");Check(entry.Snapshot().Body.Values64[3]==60&&entry.Snapshot().Body.Locatable.SpawnElapsedMilliseconds==2345,"HP and age survive socket registry snapshot");Check(view.MobileActorCount==1&&view.OrdinaryNpcStatus=="rendered","no duplicate legacy NPC actor and real status rendered");
            ulong actorId=adapter.Actor(Npc)!.GetInstanceId();await f.SendWorld(MobileWorldCodec.EncodeLeaveMap(new(OrdinaryCreatureFixture.HeroGuid,OrdinaryCreatureFixture.Instance)));await f.Until(()=>c.Phase==MobileBootstrapPhase.AwaitingLoad);main._Process(.016);Check(adapter.Actor(Npc)!.GetInstanceId()==actorId&&scope.Registry.Count==1,"43 keeps actual ordinary actor");await f.SendWorld(MobileWorldCodec.EncodeRemoveObject(Npc));await f.WaitIncoming();main._Process(.016);Check(adapter.ActorCount==0&&!entry.Alive,"43 then83 removes actual actor");
            await f.SendWorld(MobileWorldCodec.EncodeLoadMap(new(OrdinaryCreatureFixture.HeroGuid,OrdinaryCreatureFixture.Instance,new(20,0,30,0))));await Until(()=>c.Phase==MobileBootstrapPhase.AwaitingEnter,"sameinstance map");await f.Read();Check(!scope.Registry.Active&&!ReferenceEquals(scope,c.OrdinaryScope),"sameinstance44 replaces scope");await f.EnterHero();await Until(()=>view.HeroReady,"replacement hero");adapter=(OrdinaryObjectActorAdapter)Field(view,"ordinaryObjects")!;scope=c.OrdinaryScope!;
            var held2=new TaskCompletionSource();var release2=new TaskCompletionSource();int count=0;adapter.BeforePublish=async (_,stop)=>{if(++count==1){held2.TrySetResult();await release2.Task;}};
            await SendNpc(f);await Until(()=>held2.Task.IsCompleted,"old creation pending");var old=scope.Registry.FindController(Npc)!;await f.SendWorld(MobileWorldCodec.EncodeRemoveObject(Npc));await f.WaitIncoming();main._Process(.016);await SendNpc(f);var fresh=scope.Registry.FindController(Npc)!;Check(!old.Alive&&!ReferenceEquals(old.CreationIdentity,fresh.CreationIdentity),"83/82 creates new registry identity during old await");release2.SetResult();await Until(()=>adapter.ActorCount==1&&adapter.ActiveLoads==0,"fresh creation rendered");Check(scope.Current(fresh)&&adapter.Actor(Npc) is not null,"old finally cannot erase fresh actor");
            await f.SendWorld(MobileWorldCodec.EncodeRemoveObject(Npc));await f.WaitIncoming();main._Process(.016);var held3=new TaskCompletionSource();var release3=new TaskCompletionSource();adapter.BeforePublish=async (_,stop)=>{held3.TrySetResult();await release3.Task;};await SendNpc(f);await Until(()=>held3.Task.IsCompleted,"EOF pending load");f.ClosePeer();await Until(()=>Field(main,"_mobile") is null,"actual EOF retirement");Check(!scope.Registry.Active&&adapter.ActorCount==0,"EOF retires shared scope before old completion");release3.SetResult();await Until(()=>adapter.ActiveLoads==0,"old EOF load finally");Check(Field(main,"_mobile") is null&&!view.GeometryReady,"retired async never restores map/session");
            File.WriteAllText(Path.Combine(output,"report.json"),JsonSerializer.Serialize(new{status="PASS",checks=checks.Count,passed=checks,syntheticPeer=true,actualGodot=true,npcHpBarImplemented=false}));GetTree().Quit(0);
        }catch(Exception error){GD.PrintErr("CANONICAL_CLIENT_QA_FAILED "+error);if(output is not null)File.WriteAllText(Path.Combine(output,"failure.json"),JsonSerializer.Serialize(new{status="FAIL",error=error.ToString(),passed=checks}));GetTree().Quit(1);}
    }
}
