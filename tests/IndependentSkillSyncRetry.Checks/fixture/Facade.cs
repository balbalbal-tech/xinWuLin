// Explicit controlled facade: no Godot tree, GameConnection, authentication, world, or transport execution.
using Godot;
using Jianxia2.Shared;
namespace Godot { public static class Time { public static ulong Now; public static ulong GetTicksMsec()=>Now; } }
namespace Jianxia2.Client.Business
{
public sealed class RecordingConnection
{
    public bool Connected=true;
    public readonly List<(ushort Opcode, CombatTestSkillSyncRequest Request)> Sent=[];
    public Action<CombatTestSkillSyncRequest>? OnSend;
    public Task SendAsync<T>(ushort opcode,T value)
    {
        var request=(CombatTestSkillSyncRequest)(object)value!;
        Sent.Add((opcode,request)); OnSend?.Invoke(request);
        return Task.CompletedTask;
    }
}
public sealed class RecordingUi
{
    public int Suspends;
    public readonly List<(string Text,bool Error)> Notices=[];
    public IEnumerable<CombatTestSkillBinding?> CombatTestSkillBindings=>Array.Empty<CombatTestSkillBinding?>();
    public void SuspendCombatTestSkills()=>Suspends++;
    public void SetAdventureNotice(string text,bool error)=>Notices.Add((text,error));
}
public partial class BusinessMain
{
    private readonly RecordingConnection _connection=new();
    private readonly RecordingUi _ui=new();
    private readonly Dictionary<string,Pending> _pending=[];
    private long _connectionGeneration=1,_authenticationGeneration=2;
    private uint _selected=7;
    private bool _authenticated=true,_leaving=false;
    private BusinessActorState? _cachedBusinessState=new(){CharacterId=7,Generation=1};
    private bool LegacyGameplayEnabled=true,CombatTestOwner=true,CombatTestUiAlive=true;
    private bool _combatTestSkillSaved,_combatTestSkillIntentResolved;
    private string _combatTestSkillAcceptedSession="",_combatTestSkillClockEpoch="";
    private long _combatTestSkillClockAt,_combatTestSkillServerTime;
    private readonly Dictionary<int,CombatTestSkillSnapshot> _combatTestLearnedById=[];
    private CombatTestState? _combatTestState=null;
    public int UiResets,AppliedBooks;
    private void ResetCombatTestSkillUi()=>UiResets++;
    private void ApplyCombatTestSkillBook(CombatTestState state,string session)=>AppliedBooks++;
    private bool CanCastCombatTestSkill(int id,int level,out string reason){reason="facade-no-cast";return false;}

    public IReadOnlyList<(ushort Opcode,CombatTestSkillSyncRequest Request)> Sends=>_connection.Sent;
    public Action<CombatTestSkillSyncRequest>? OnSend {set=>_connection.OnSend=value;}
    public string? PendingId=>_pendingSkillSync?.Id;
    public object? PendingIdentity=>_pendingSkillSync;
    public ulong? SentAt=>_pendingSkillSync?.Sent;
    public ulong RetryAt=>_skillSyncRetryAt;
    public int RetryCount=>_skillSyncTransientRetries;
    public int PendingCount=>_pending.Count;
    public bool Ready=>IndependentSkillSyncReady;
    public bool Saved=>_combatTestSkillSaved;
    public bool Failed=>_skillSyncFailed;
    public bool Negotiated=>_skillSyncNegotiated;
    public bool ResyncUsed=>_skillSyncResyncUsed;
    public long Queries=>_skillSyncQueries;
    public string Owner=>_skillSyncOwner;
    public IReadOnlyList<(string Text,bool Error)> Notices=>_ui.Notices;
    public int Suspends=>_ui.Suspends;
    public uint Character=>_selected;
    public int Generation=>_cachedBusinessState!.Generation;
    public bool Registered(string id)=>_pendingSkillSync?.Id==id && Match(id,CombatTestSkillSyncOp.Query,out _);
    public void Tick(ulong now){Time.Now=now;ProcessIndependentSkills();}
    public void Feed(ushort opcode,CombatTestSkillSyncReply reply)
        =>HandleIndependentSkillPacket(new Packet(opcode,WireJson.Encode(reply)));
    public void InjectUnrelated(int count)
    {for(int i=0;i<count;i++)_pending.Add("unrelated-"+i,new(999,_connectionGeneration,_authenticationGeneration,_selected));}
    public void ReleaseUnrelated(int i=0){if(!_pending.Remove("unrelated-"+i))throw new Exception("missing fixture blocker");}
    public void ChangeOwner(uint character,int generation)
    {_selected=character;_cachedBusinessState=new(){CharacterId=character,Generation=generation};}
    public void SetLegacy()=>CombatTestLegacySkillSync=true;
    public void SetConnected(bool value)=>_connection.Connected=value;
    public string Snapshot()=>System.Text.Json.JsonSerializer.Serialize(new{
        Owner,PendingId,SentAt,RetryAt,RetryCount,PendingCount,Ready,Saved,Failed,Negotiated,ResyncUsed,
        Queries,Sends=Sends.Select(x=>new{x.Opcode,x.Request}).ToArray(),Notices=Notices.Select(n=>new{n.Text,n.Error}).ToArray(),Suspends,UiResets,AppliedBooks,
        BufferOwner=_combatTestSkillSync.Owner,Session=_combatTestSkillSync.Session,
        Revision=_combatTestSkillSync.Revision,Hash=_combatTestSkillSync.Hash,BufferReady=_combatTestSkillSync.Ready,
        NextResync=_skillSyncNextResync,Changes=_skillSyncChanges,Snapshots=_skillSyncSnapshots});
}
}
