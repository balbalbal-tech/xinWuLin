using Godot;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Networking;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Shared;

namespace Jianxia2.Client.QA;

// Opt-in scene, loopback only. No live accounts, combat or property-write command.
public partial class JsonReceiveLifecycleProbe : Node
{
    private readonly List<string> checks=[];
    private string output="";
    private void Check(bool value,string name){if(!value)throw new InvalidOperationException(name);checks.Add(name);GD.Print("PASS "+name);}
    private static FieldInfo Find(object o,string name){for(Type? t=o.GetType();t is not null;t=t.BaseType){var f=t.GetField(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.DeclaredOnly);if(f is not null)return f;}throw new MissingFieldException(name);}
    private static object? Get(object o,string name)=>Find(o,name).GetValue(o);
    private static void Set(object o,string name,object value)=>Find(o,name).SetValue(o,value);
    private async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
    private async Task Until(Func<bool> predicate){long end=System.Environment.TickCount64+120000;while(!predicate()){if(System.Environment.TickCount64>end)throw new TimeoutException("engine receive condition");await Frame();}}
    private static async Task Send(TcpClient peer,ushort opcode,byte[] payload)=>await FrameCodec.WriteAsync(peer.GetStream(),opcode,payload);
    private static async Task SendJson<T>(TcpClient peer,ushort opcode,T value)=>await FrameCodec.WriteJsonAsync(peer.GetStream(),opcode,value);
    private async Task<(TcpListener Listener,TcpClient Peer,GameConnection Connection)> Connect(Node main)
    {
        var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();int port=((IPEndPoint)listener.LocalEndpoint).Port;
        Set(main,"_port",port);var c=(GameConnection)Get(main,"_connection")!;var accept=listener.AcceptTcpClientAsync();
        Check(await c.ConnectAsync("127.0.0.1",port),"engine frontend real loopback connect");return(listener,await accept,c);
    }
    public override async void _Ready()
    {
        try
        {
            string[] args=OS.GetCmdlineUserArgs();int at=Array.IndexOf(args,"--json-receive-output");
            if(at<0||at+1>=args.Length)throw new ArgumentException("--json-receive-output fresh-dir");
            output=Path.GetFullPath(args[at+1]);if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
            await MainBudgetAndNotice();await BusinessNotice();await LocalCloseOwners();await QuitExitOverlap();await MapContinuationOwners();
            Task quit=await BeginQuitOwnerCase();
            File.WriteAllText(Path.Combine(output,"report.json"),JsonSerializer.Serialize(new{status="PASS",checks=checks.Count,passed=checks,actualGodot=true,actualMainAndBusinessMain=true,realLoopback=true,controlledMapFrameWaits=true,actualSourceMapLoad=true,pixelAcceptance=false,expectedCurrentLoadFailures=1,expectedRejectedPacketWarnings=1,syntheticAuthTimeoutState=true,actualQuitTimer=true},new JsonSerializerOptions{WriteIndented=true}));
            await quit;
        }
        catch(Exception error){GD.PushError(error.ToString());if(output.Length!=0&&Directory.Exists(output))File.WriteAllText(Path.Combine(output,"failure.txt"),error.ToString());GetTree().Quit(1);}
    }
    private async Task MainBudgetAndNotice()
    {
        var main=new Main();AddChild(main);main.SetProcess(false);var pair=await Connect(main);using var listener=pair.Listener;using var peer=pair.Peer;var c=pair.Connection;
        for(int i=0;i<83;i++)await Send(peer,65000,BitConverter.GetBytes(i));await Until(()=>c.Incoming.Count==83);
        main._Process(0);Check(c.Incoming.Count==3&&c.Connected,"actual Main retains exact3 after80 unknown packets");
        main._Process(0);Check(c.Incoming.IsEmpty&&c.Connected,"actual Main next frame drains remaining3 normally");
        await Send(peer,65000,new byte[]{1});await Send(peer,65000,new byte[]{2});await Until(()=>c.Incoming.Count==2);peer.Client.Shutdown(SocketShutdown.Both);await Until(()=>!c.Notices.IsEmpty);
        main._Process(0);Check(c.Incoming.IsEmpty&&!c.CaptureReceiveLease().CanDrain,"actual Main notice retires queued frames before dispatch");
        main._Process(0);Check(c.Incoming.IsEmpty&&!c.CaptureReceiveLease().CanDrain,"actual Main disconnected idle does not rearm");
        c.Dispose();main.QueueFree();await Frame();
    }
    private async Task BusinessNotice()
    {
        var main=new BusinessMain();AddChild(main);main.SetProcess(false);var pair=await Connect(main);using var listener=pair.Listener;using var peer=pair.Peer;var old=pair.Connection;
        for(int i=0;i<83;i++)await Send(peer,65000,BitConverter.GetBytes(i));await Until(()=>old.Incoming.Count==83);
        main._Process(0);Check(old.Incoming.IsEmpty&&ReferenceEquals(old,Get(main,"_connection")),"actual BusinessMain preserves unbounded ordinary drain");
        await Send(peer,65000,new byte[]{1});await Send(peer,65000,new byte[]{2});await Until(()=>old.Incoming.Count==2);peer.Client.Shutdown(SocketShutdown.Both);await Until(()=>!old.Notices.IsEmpty);
        main._Process(0);var fresh=(GameConnection)Get(main,"_connection")!;
        Check(!ReferenceEquals(old,fresh)&&old.Incoming.IsEmpty&&!fresh.CaptureReceiveLease().CanDrain,"actual BusinessMain uses ConnectionLost retirement path");
        fresh.Dispose();main.QueueFree();await Frame();
    }
    private async Task LocalCloseOwners()
    {
        foreach(string kind in new[]{"malformed","timeout","logout","notice","tree-exit"})
        {
            var main=new ControlledReceiveMain();AddChild(main);main.SetProcess(false);var pair=await Connect(main);
            using var listener=pair.Listener;using var peer=pair.Peer;var c=pair.Connection;
            await SendJson(peer,Op.AuthResult,new AuthResult{Success=true,Token="local_fixture_token",Username="local_fixture"});
            await SendJson(peer,Op.WorldSnapshot,new WorldSnapshot{MapId=10025,Tick=1,ServerUnixMs=1,SelfId=1});
            await Until(()=>c.Incoming.Count==2);main._Process(0);await Until(()=>main.Boundaries.Count==1);
            await SendJson(peer,Op.WorldSnapshot,new WorldSnapshot{MapId=10025,Tick=2,ServerUnixMs=2,SelfId=1});
            await Until(()=>c.Incoming.Count==1);main._Process(0);
            Check((bool)Get(main,"_mapLoading")!&&Get(main,"_pendingMapSnapshot") is WorldSnapshot{Tick:2},kind+" starts with an owned wait and queued follow-up");
            switch(kind)
            {
                case "malformed":
                    await Send(peer,Op.WorldSnapshot,new byte[]{(byte)'{'});await Until(()=>c.Incoming.Count==1);main._Process(0);break;
                case "timeout":
                    // Explicit state fixture: production timeout branch, not a claim of a real 12-second server silence.
                    Set(main,"_authPending",true);Set(main,"_authTimeout",0.0);main._Process(.1);break;
                case "logout":typeof(Main).GetMethod("Logout",BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(main,null);await Until(()=>!c.Connected);break;
                case "notice":peer.Client.Shutdown(SocketShutdown.Both);await Until(()=>!c.Notices.IsEmpty);main._Process(0);break;
                case "tree-exit":RemoveChild(main);break;
            }
            Check(!c.Connected&&!(bool)Get(main,"_mapLoading")!&&Get(main,"_mapLoadOwner") is null&&Get(main,"_pendingMapSnapshot") is null,kind+" retires pending map owner before local close completes");
            int generation=c.CaptureReceiveLease().Generation;
            for(int i=0;i<2;i++)
            {
                if(kind=="tree-exit")main._ExitTree();
                else typeof(Main).GetMethod("CloseLocalConnection",BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(main,new object[]{false,true});
            }
            Check(c.CaptureReceiveLease().Generation==generation,kind+" repeated local close or exit is idempotent");
            main.Boundaries[0].SetException(new InvalidDataException("retired_"+kind+"_fixture"));await Frame();await Frame();
            Check(!c.Connected&&!(bool)Get(main,"_mapLoading")!&&Get(main,"_mapLoadOwner") is null,kind+" stale await error cannot revive state or touch retired tree");
            main.QueueFree();await Frame();
        }
    }
    private async Task QuitExitOverlap()
    {
        foreach(bool remount in new[]{false,true})
        {
            var main=new ControlledReceiveMain();AddChild(main);main.SetProcess(false);var pair=await Connect(main);
            using var listener=pair.Listener;using var peer=pair.Peer;var c=pair.Connection;
            await SendJson(peer,Op.AuthResult,new AuthResult{Success=true,Token="local_fixture_token",Username="local_fixture"});
            await SendJson(peer,Op.WorldSnapshot,new WorldSnapshot{MapId=10025,Tick=1,ServerUnixMs=1,SelfId=1});
            await Until(()=>c.Incoming.Count==2);main._Process(0);await Until(()=>main.Boundaries.Count==1);
            Task quit=main.QuitCleanlyAsync();int generation=c.CaptureReceiveLease().Generation;
            RemoveChild(main);if(remount){AddChild(main);main.SetProcess(false);}
            await quit; // The real .25s timer must finish without touching the retired/new tree scope.
            Check(quit.IsCompletedSuccessfully&&IsInsideTree()&&!c.Connected&&c.CaptureReceiveLease().Generation==generation,"Quit await after tree exit cannot fault or quit a remounted scene "+remount);
            Check((bool)Get(main,"_treeExited")!&&Get(main,"_mapLoadOwner") is null&&!(bool)Get(main,"_mapLoading")!,"Quit tree exit keeps pending owner retired "+remount);
            main.Boundaries[0].SetException(new InvalidDataException("retired_quit_exit_fixture"));await Frame();await Frame();
            main.QueueFree();await Frame();
        }
    }
    private async Task<Task> BeginQuitOwnerCase()
    {
        var main=new ControlledReceiveMain();AddChild(main);main.SetProcess(false);var pair=await Connect(main);
        using var listener=pair.Listener;using var peer=pair.Peer;var c=pair.Connection;
        await SendJson(peer,Op.AuthResult,new AuthResult{Success=true,Token="local_fixture_token",Username="local_fixture"});
        await SendJson(peer,Op.WorldSnapshot,new WorldSnapshot{MapId=10025,Tick=1,ServerUnixMs=1,SelfId=1});
        await Until(()=>c.Incoming.Count==2);main._Process(0);await Until(()=>main.Boundaries.Count==1);
        Task quit=main.QuitCleanlyAsync();
        Check(!c.Connected&&(bool)Get(main,"_quitting")!&&(bool)Get(main,"_transportDisposed")!&&!(bool)Get(main,"_mapLoading")!&&Get(main,"_mapLoadOwner") is null,"actual Quit retires owner and disposes before its existing timer");
        int generation=c.CaptureReceiveLease().Generation;_ = main.QuitCleanlyAsync();
        Check(c.CaptureReceiveLease().Generation==generation,"repeated Quit does not dispose transport twice");
        main.Boundaries[0].SetException(new InvalidDataException("retired_quit_fixture"));
        return quit; // Caller writes the report synchronously, then awaits the real Quit timer.
    }
    private async Task MapContinuationOwners()
    {
        var main=new ControlledReceiveMain();AddChild(main);main.SetProcess(false);var pair=await Connect(main);using var listener=pair.Listener;var c=pair.Connection;using var peer1=pair.Peer;
        async Task Enter(TcpClient peer,long tick)
        {
            await SendJson(peer,Op.AuthResult,new AuthResult{Success=true,Token="local_fixture_token",Username="local_fixture",RuntimeMode="demo-fixture"});
            await SendJson(peer,Op.WorldSnapshot,new WorldSnapshot{MapId=10025,Tick=tick,ServerUnixMs=tick,SelfId=1});
            await Until(()=>c.Incoming.Count>=2);main._Process(0);
        }
        async Task<TcpClient> Resume()
        {
            int oldGeneration=c.CaptureReceiveLease().Generation;var accept=listener.AcceptTcpClientAsync();
            typeof(Main).GetMethod("Resume",BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(main,null);
            var peer=await accept;await Until(()=>c.Connected&&c.CaptureReceiveLease().Generation!=oldGeneration);
            Check(!(bool)Get(main,"_mapLoading")!&&Get(main,"_mapLoadOwner") is null,"actual Resume retires pending loader ownership immediately");return peer;
        }
        await Enter(peer1,1);await Until(()=>main.Boundaries.Count==1);var oldOwner=Get(main,"_mapLoadOwner");
        main.Boundaries[0].SetResult();await Until(()=>main.Boundaries.Count==2);
        Check(Get(main,"_map") is MapLoader map&&map.MapId==10025&&map.BatchCount>0,"actual Main loaded source map before second frame wait");
        using var peer2=await Resume();await Enter(peer2,2);await Until(()=>main.Boundaries.Count==3);var secondOwner=Get(main,"_mapLoadOwner");
        Check(!ReferenceEquals(oldOwner,secondOwner)&&(bool)Get(main,"_mapLoading")!,"replacement has distinct active map owner");
        main.Boundaries[1].SetResult();await Frame();await Frame();
        Check(c.Connected&&ReferenceEquals(secondOwner,Get(main,"_mapLoadOwner"))&&(bool)Get(main,"_mapLoading")!&&Get(main,"_snapshot") is null,"old second-await success cannot apply snapshot or clear new loader");
        using var peer3=await Resume();await Enter(peer3,3);await Until(()=>main.Boundaries.Count==4);var thirdOwner=Get(main,"_mapLoadOwner");
        await SendJson(peer3,Op.WorldSnapshot,new WorldSnapshot{MapId=10025,Tick=4,ServerUnixMs=4,SelfId=1});await Until(()=>c.Incoming.Count==1);main._Process(0);var pending=Get(main,"_pendingMapSnapshot");
        Check(pending is WorldSnapshot{Tick:4},"new loader has its own pending follow-up snapshot");
        main.Boundaries[2].SetException(new InvalidDataException("old_load_fixture"));await Frame();await Frame();
        Check(c.Connected&&ReferenceEquals(thirdOwner,Get(main,"_mapLoadOwner"))&&(bool)Get(main,"_mapLoading")!&&ReferenceEquals(pending,Get(main,"_pendingMapSnapshot")),"old first-await failure and finally cannot close or clear third owner");
        main.Boundaries[3].SetException(new InvalidDataException("current_load_fixture"));await Until(()=>!c.Connected);
        Check(Get(main,"_mapLoadOwner") is null&&!(bool)Get(main,"_mapLoading")!&&Get(main,"_pendingMapSnapshot") is null,"current loader error still clears its state and disconnects");
        c.Dispose();main.QueueFree();await Frame();
    }
}
