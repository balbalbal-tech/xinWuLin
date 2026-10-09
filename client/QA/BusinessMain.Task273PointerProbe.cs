using Godot;
using Jianxia2.Shared;
using System.Net;
using System.Net.Sockets;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Explicit synthetic controller fixture with real retained UI and real TCP.
    // No production account, host, save, reward, kill or acquired-quest claim.
    private TcpListener? _task273ProbeListener;
    private TcpClient? _task273ProbePeer;
    internal StarterStoryState? Task273ProbeStory => _starterStoryReply?.State;
    internal string Task273ProbeNotice => _ui.AdventureNotice;
    internal bool Task273ProbePendingVisible => UiProbeNodes(_ui).OfType<Jianxia2.Client.UI.SourcePrefabView>().Where(p=>p.IsVisibleInTree()&&!p.IsQueuedForDeletion()).Any(p=>p.Component<Label>("$questStatus") is { } text && text.IsVisibleInTree() && text.Text.Contains("已请求刷新"));
    private static IEnumerable<Node> UiProbeNodes(Node node) => new[]{node}.Concat(node.GetChildren().SelectMany(UiProbeNodes));
    internal bool Task273ProbeHitboxValid()
    {
        var p=UiProbeNodes(_ui).OfType<Jianxia2.Client.UI.SourcePrefabView>().Single(p=>p.Name=="UnityLegacyQuestListForm"&&!p.IsQueuedForDeletion());
        var label=p.Component<Label>("$questStatus")!;var button=p.Component<Button>("$questStatus")!;
        var description=p.Component<Label>("$questDesc")!;
        return label.GetParent()==button.GetParent()&&label.Position.IsEqualApprox(button.Position)&&label.Size.IsEqualApprox(button.Size)&&
            button.GetGlobalRect().End.Y<=description.GetGlobalRect().Position.Y+.1f&&button.Size.Y>30;
    }
    internal async Task StartTask273PointerProbe()
    {
        _task273ProbeListener = new(IPAddress.Loopback, 0); _task273ProbeListener.Start();
        var accept = _task273ProbeListener.AcceptTcpClientAsync();
        if (!await _connection.ConnectAsync("127.0.0.1", ((IPEndPoint)_task273ProbeListener.LocalEndpoint).Port)) throw new IOException("probe_tcp_connect");
        _task273ProbePeer = await accept;
        SetProcess(false);
    }
    internal void ConfigureTask273PointerProbe(string phase)
    {
        CloseStarterStory(false); _pending.Clear(); _pendingAdventureMovement=null;
        _pendingStarterTraining=null; _pendingNoviceHunting=null; _pendingOrdinaryGrowth=null;
        _pendingOrdinaryStorage=null; _pendingOrdinaryCrafting=null; _pendingOrdinaryCombat=null;
        _pendingActiveSkill=null; _pendingCombatSkill=null;
        _selected=7; _authenticated=true; _inAdventure=true; _leaving=false; _adventureSequence=5;
        bool complete=phase=="complete"; int killed=complete?3:phase=="refreshed"?1:0;
        var summary=new AdventurePlayerSummary {CharacterId=7,CharacterGeneration=1,Revision=50,AppearanceId=1011,Gender="male",Hp=100,MaxHp=100,
            PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256=new string('a',64)};
        _cachedBusinessState=new(){CharacterId=7,Generation=1,Revision=50,Level=1,Name="任务导航验证",Saved=true,Adventure=summary};
        _adventureMovement=new(){CharacterId=7,CharacterGeneration=1,PositionRevision=50,Session=new string('b',32),LastSequence=5,
            PolicyId=AdventureEnvelope.MovementPolicy,PolicyVersion=1,NavigationSha256=AdventureEnvelope.NavigationHash,GsMap=100,ClientMap=10025,
            Position=new(63,0,78),Destination=new(63,0,78),Saved=true,Moving=false,Speed=4};
        _adventureWorld=new(){CharacterId=7,CharacterGeneration=1,Saved=true,GsMap=100,ClientMap=10025,PolicyId=_adventureMovement.PolicyId,
            PolicyVersion=1,NavigationSha256=_adventureMovement.NavigationSha256,Self=summary,Movement=_adventureMovement,
            Npcs=[new("martial-teacher","武师","npc_10094",new(66.9769f,0,79.5917f),180,false,true)]};
        var task=new StarterStoryTaskState(273,"牛刀小试","martial-teacher","martial-teacher",true,false,complete,false,false,"starter_wrong_npc","starter_wrong_npc",[],[]);
        var story=new StarterStoryState(7,1,50,1,0,0,64,0,1000,11,0,[task],[],1,"fixture","fixture")
            {StarterTraining=new(StarterTrainingEnvelope.Policy,StarterTrainingEnvelope.Catalog,true,killed,3,complete,1)};
        _starterTrainingState=new(){CharacterId=7,CharacterGeneration=1,Revision=50,PositionRevision=50,MovementSession=_adventureMovement.Session,
            PolicyId=StarterTrainingEnvelope.Policy,SourceCatalogSha256=StarterTrainingEnvelope.Catalog,Adopted=true,QuestAccepted=true,
            KillCount=killed,RequiredKills=3,TriggerCompleted=complete,AttackDamage=10,AttackCooldownMs=700,AttackRange=1.5,ServerUnixMs=10000,
            Targets=phase=="zero"?[]:StarterTrainingEnvelope.Anchors.Select((p,i)=>new StarterTrainingTarget(i+1,1,"新手练功木桩",100,10025,p,i<killed?0:30,30,i<killed)).ToArray()};
        _starterTrainingNeedsRefresh=false; _starterStoryView="journal";
        _starterStoryReply=new(){Accepted=true,Saved=true,State=story};
        _ui.ShowAdventureWorld(_cachedBusinessState); _ui.ShowTaskJournal(story,_adventureWorld.Npcs,actorName:_cachedBusinessState.Name);
    }
    internal async Task<Packet?> ReadTask273ProbePacket(double timeout=90)
    {
        var deadline=DateTime.UtcNow.AddSeconds(timeout);
        while(_task273ProbePeer!.Available==0){if(DateTime.UtcNow>deadline)throw new TimeoutException("pointer_input_required");await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
        using var cancel=new CancellationTokenSource(TimeSpan.FromSeconds(5));
        return await FrameCodec.ReadAsync(_task273ProbePeer.GetStream(),cancel.Token);
    }
    internal bool Task273ProbeWireEmpty => _task273ProbePeer?.Available==0;
    internal void ReinvokeRetiredTask273Callback(StarterStoryState old) => NavigateTaskJournal(old,273);
    internal void StopTask273PointerProbe(){_authenticated=false;_inAdventure=false;_connection.Disconnect(false);_task273ProbePeer?.Dispose();_task273ProbeListener?.Stop();}
}
