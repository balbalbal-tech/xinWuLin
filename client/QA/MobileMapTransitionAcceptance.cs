using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.World;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.QA;

// Explicit QA scene. Synthetic loopback peer; actual BusinessMain, geometry and actors.
public partial class MobileMapTransitionAcceptance : Node
{
    private readonly List<string> _checks=[];
    private BusinessMain? _main;
    private void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);_checks.Add(name);GD.Print("PASS MAP_TRANSITION "+name);}
    private static object? Field(object o,string n)=>o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(o);
    private static void Set(object o,string n,object? v)=>o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(o,v);
    private async Task Until(Func<bool> condition,string name){long end=System.Environment.TickCount64+120000;while(!condition()){if(System.Environment.TickCount64>end)throw new TimeoutException(name);_main?._Process(0.016);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}}
    private static Packet Load()=>MobileWorldCodec.EncodeLoadMap(new(MapTransitionFixture.HeroGuid,MapTransitionFixture.Instance,new(MapTransitionFixture.Position.X,0,MapTransitionFixture.Position.Z,0)));
    public override async void _Ready()
    {
        string? output=null;
        try{
            var args=OS.GetCmdlineUserArgs();int at=Array.IndexOf(args,"--map-transition-output");if(at<0||at+1>=args.Length)throw new InvalidOperationException("fresh output required");var requested=args[at+1];if(!Path.IsPathRooted(requested)||Directory.Exists(requested)||File.Exists(requested))throw new InvalidOperationException("fresh absolute output required");Directory.CreateDirectory(requested);output=requested;
            var nav=MobileOnePathState.LoadNavigation(ProjectSettings.GlobalizePath("res://assets/maps/10025_quanzhou/navigation.json.gz"));
            Vector3f? start=null;for(int x=20;x<150&&start is null;x++)for(int z=20;z<120&&start is null;z++)if(nav.ContainsSegment(new(x,0,z),new(x+1,0,z)))start=new(x,0,z);
            Check(start.HasValue,"source navigation clear segment found");MapTransitionFixture.Position=start!.Value;
            await using var f=await MapTransitionFixture.Open(onePath:true);var c=f.Client;
            _main=new BusinessMain{WorldProfileOverride=BusinessWorldProfile.MobileDecompressedBootstrapV1};AddChild(_main);_main.SetProcess(false);Set(_main,"_mobile",c);Set(_main,"_authenticated",true);Set(_main,"_selected",(uint)77);
            var view=(AdventureView)Field(_main,"_adventure")!;
            await f.Authenticate();await f.Loading();await Until(()=>c.Phase==MobileBootstrapPhase.AwaitingEnter,"first actual geometry ready");var ready=await f.Read();Check(ready.Opcode==45&&ready.Payload.Length==0,"actual geometry callback sends original empty45");await f.EnterHero();await Until(()=>view.HeroReady,"first actual hero mesh");
            var actor=(ActorView)Field(view,"_player")!;ulong actorId=actor.GetInstanceId();var oldMap=c.Presentation.Map;long epoch=c.ScopeEpoch;
            Check(actor.SourceMeshCount>0&&view.GeometryReady,"actual source geometry and hero mesh");
            await f.SendWorld(MobileWorldCodec.EncodeSpeedSettings(new(1,2,4)));await f.Until(()=>c.OnePath?.Ready==true);Check((await f.Read()).Opcode==57,"original speed acknowledgment");
            Check(c.RequestOnePath(new(start.Value.X+1,0,start.Value.Z)),"real47 movement accepted");Check((await f.Read()).Opcode==47,"real47 crosses socket");_main._Process(0.016);Check((bool)Field(actor,"_moving")!,"actual actor moving before43");
            await f.SendWorld(MobileWorldCodec.EncodeLeaveMap(new(MapTransitionFixture.HeroGuid,MapTransitionFixture.Instance)));await f.Until(()=>c.Phase==MobileBootstrapPhase.AwaitingLoad);_main._Process(0.016);
            Check(c.TransitionMotion is {Moving:false}&&!(bool)Field(actor,"_moving")!,"43 stops actual actor animation");Check(view.HeroReady&&actor.GetInstanceId()==actorId&&ReferenceEquals(oldMap,c.Presentation.Map)&&c.ScopeEpoch==epoch,"43 retains actual old map actor and local scope");Check((uint)Field(_main,"_selected")! ==77,"43 preserves selected role");Check(!c.RequestOnePath(start.Value)&&!c.CompleteMapLoad(epoch),"43 blocks movement and old completion45");
            Set(_main,"_mobileLoadStarted",System.Environment.TickCount64-130000);await f.SendWorld(MobileWorldCodec.EncodeRemoveObject(MapTransitionFixture.HeroGuid));await f.WaitIncoming();_main._Process(0.016);Check(c.Phase==MobileBootstrapPhase.AwaitingLoad&&ReferenceEquals(Field(_main,"_mobile"),c),"43 then Hero83 does not reuse expired loading timer");Check((uint)Field(_main,"_selected")! ==77,"Hero83 does not request role list");
            await f.SendWorld(Load());await Until(()=>c.Phase==MobileBootstrapPhase.AwaitingEnter,"same instance second geometry ready");Check(c.ScopeEpoch==epoch+1&&!ReferenceEquals(oldMap,c.Presentation.Map),"same instance44 gets fresh scope");Check((await f.Read()).Opcode==45,"same instance geometry sends45");await f.EnterHero();await Until(()=>view.HeroReady,"same instance new hero");Check(((ActorView)Field(view,"_player")!).GetInstanceId()!=actorId,"same GUID is a new actual ActorView");
            // Hold an old view task while exercising the public completion contract directly.
            // This deliberately models a late renderer task, not a production server order.
            var held=new TaskCompletionSource();var release=new TaskCompletionSource();int gates=0;bool cancelled=false;
            view.BeforePublish=async stop=>{if(++gates!=1)return;using var registration=stop.Register(()=>cancelled=true);held.SetResult();await release.Task;throw new IOException("deliberate_retired_geometry_failure");};
            await f.SendWorld(Load());await Until(()=>held.Task.IsCompleted,"old geometry held");long obsolete=c.ScopeEpoch;Check(c.CompleteMapLoad(obsolete),"QA public completion establishes old awaited enter");Check((await f.Read()).Opcode==45,"controlled old45");await f.EnterHero();
            await f.SendWorld(Load());await f.Until(()=>c.Phase==MobileBootstrapPhase.Loading);_main._Process(0.016);Check(cancelled&&c.ScopeEpoch==obsolete+1,"new44 cancels held old sameinstance geometry");release.SetResult();await Until(()=>c.Phase==MobileBootstrapPhase.AwaitingEnter,"replacement survives old finally");Check((await f.Read()).Opcode==45,"only current geometry sends replacement45");Check(!c.CompleteMapLoad(obsolete)&&c.Failure.Length==0,"old completion and old catch cannot affect replacement");await f.EnterHero();await Until(()=>view.HeroReady&&view.ActiveLoads==0,"replacement actual hero and all tasks settled");Check(view.GeometryReady&&ReferenceEquals(Field(_main,"_mobile"),c),"old async finally leaves replacement geometry intact");
            c.Disconnect();_main._Process(0.016);Check(c.Presentation.Map is null&&Field(_main,"_mobile") is null,"disconnect retires transition owner and actual view");
            File.WriteAllText(Path.Combine(output,"report.json"),JsonSerializer.Serialize(new{status="PASS",checks=_checks.Count,passed=_checks,syntheticPeer=true,actualGodot=true}));GetTree().Quit(0);
        }catch(Exception e){GD.PrintErr("MAP_TRANSITION_QA_FAILED "+e);if(output is not null&&Directory.Exists(output))File.WriteAllText(Path.Combine(output,"failure.json"),JsonSerializer.Serialize(new{status="FAIL",error=e.ToString(),passed=_checks}));GetTree().Quit(1);}
    }
}
