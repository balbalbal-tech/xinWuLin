// Explicit controlled facade: no Godot tree, GameConnection, authentication, world, or transport execution.
using Godot;
using Jianxia2.Shared;
namespace Godot { public static class Time { public static ulong Now; public static ulong GetTicksMsec()=>Now; } }
namespace Jianxia2.Client.Business
{
internal static class Quest283Envelope { internal static bool IsRequest(ushort op)=>BusinessMain.OtherRequest(op); }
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
    public void SetBusinessBusy(bool value)=>throw new Exception("unexpected UI busy branch");
    public void CloseBusinessLocally()=>throw new Exception("unexpected dialogue branch");
    public void SetStatus(string text,bool error)=>throw new Exception("unexpected generic status branch");
    public void ResetBusinessUi()=>throw new Exception("unexpected leave branch");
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
    public void ChangeOwner(uint character,int generation)
    {_selected=character;_cachedBusinessState=new(){CharacterId=character,Generation=generation};}
    public void SetLegacy()=>CombatTestLegacySkillSync=true;
    public void SetConnected(bool value)=>_connection.Connected=value;

    private string? _pendingDialogue=null,_pendingSelection=null,_pendingEvents=null;
    private long _eventCursor;
    private object? _travelIntent=null;
    private bool WantedEnvelopeProbeOnly=false,AdventureProbeEnabled=false,_logoutPending=false;
    public readonly List<string> TailCalls=[];
    internal static bool OtherRequest(ushort opcode)
    {if(opcode!=CombatTestSkillSyncOp.Query&&opcode!=999)throw new Exception("unplanned external opcode");return false;}
    private bool Quest283ActionMatches(ActionResult r)=>throw new Exception("unexpected Quest283 matching");
    private bool IsCombatTestRequest(ushort op)=>OtherRequest(op);
    private bool CombatTestActionMatches(ActionResult r)=>throw new Exception("unexpected CombatTestActionMatches");
    private bool IsOrdinaryStorageRequest(ushort op)=>OtherRequest(op);
    private bool OrdinaryStorageActionMatches(ActionResult r)=>throw new Exception("unexpected OrdinaryStorageActionMatches");
    private bool IsOrdinaryCraftingRequest(ushort op)=>OtherRequest(op);
    private bool OrdinaryCraftingActionMatches(ActionResult r)=>throw new Exception("unexpected OrdinaryCraftingActionMatches");
    private bool IsOrdinaryGrowthRequest(ushort op)=>OtherRequest(op);
    private bool OrdinaryGrowthActionMatches(ActionResult r)=>throw new Exception("unexpected OrdinaryGrowthActionMatches");
    private bool IsActiveSkillRequest(ushort op)=>OtherRequest(op);
    private bool ActiveSkillActionMatches(ActionResult r)=>throw new Exception("unexpected ActiveSkillActionMatches");
    private bool IsOrdinaryCombatRequest(ushort op)=>OtherRequest(op);
    private bool OrdinaryCombatActionMatches(ActionResult r)=>throw new Exception("unexpected OrdinaryCombatActionMatches");
    private bool IsCombatSkillRequest(ushort op)=>OtherRequest(op);
    private bool CombatSkillActionMatches(ActionResult r)=>throw new Exception("unexpected CombatSkillActionMatches");
    private bool IsStarterStoryOpcode(ushort op)=>OtherRequest(op);
    private bool StarterStoryActionMatches(ActionResult r)=>throw new Exception("unexpected StarterStoryActionMatches");
    private bool IsNoviceHuntingOpcode(ushort op)=>OtherRequest(op);
    private bool NoviceHuntingActionMatches(ActionResult r)=>throw new Exception("unexpected NoviceHuntingActionMatches");
    private bool IsStarterTrainingOpcode(ushort op)=>OtherRequest(op);
    private bool StarterTrainingActionMatches(ActionResult r)=>throw new Exception("unexpected StarterTrainingActionMatches");
    private bool IsWantedWarrantOpcode(ushort op)=>OtherRequest(op);
    private bool WantedWarrantActionMatches(ActionResult r)=>throw new Exception("unexpected WantedWarrantActionMatches");
    private bool IsWantedRecoveryOpcode(ushort op)=>OtherRequest(op);
    private bool WantedRecoveryActionMatches(ActionResult r)=>throw new Exception("unexpected WantedRecoveryActionMatches");
    private bool IsPlayerGrowthOpcode(ushort op)=>OtherRequest(op);
    private bool PlayerGrowthActionMatches(ActionResult r)=>throw new Exception("unexpected PlayerGrowthActionMatches");
    private bool IsWantedCombatOpcode(ushort op)=>OtherRequest(op);
    private bool WantedCombatActionMatches(ActionResult r)=>throw new Exception("unexpected WantedCombatActionMatches");
    private bool IsWantedLifecycleOpcode(ushort op)=>OtherRequest(op);
    private bool WantedLifecycleActionMatches(ActionResult r)=>throw new Exception("unexpected WantedLifecycleActionMatches");
    private bool CombatTestActionFailure(ActionResult r){TailCalls.Add("CombatTest");return false;}
    private bool FactionTravelActionFailure(ActionResult r){TailCalls.Add("FactionTravel");return false;}
    private bool Quest283ActionFailure(ActionResult r){TailCalls.Add("Quest283");return false;}
    private void AdventureActionFailure(ActionResult r)=>TailCalls.Add("Adventure");
    private void OrdinaryCombatActionFailure(ActionResult r)=>TailCalls.Add("OrdinaryCombat");
    private void StarterStoryActionFailure(ActionResult r)=>TailCalls.Add("StarterStory");
    private void StarterTrainingActionFailure(ActionResult r)=>TailCalls.Add("StarterTraining");
    private void NoviceHuntingActionFailure(ActionResult r)=>TailCalls.Add("NoviceHunting");
    private void CombatSkillActionFailure(ActionResult r)=>TailCalls.Add("CombatSkill");
    private void ActiveSkillActionFailure(ActionResult r)=>TailCalls.Add("ActiveSkill");
    private void OrdinaryGrowthActionFailure(ActionResult r)=>TailCalls.Add("OrdinaryGrowth");
    private void OrdinaryCraftingActionFailure(ActionResult r)=>TailCalls.Add("OrdinaryCrafting");
    private void OrdinaryStorageActionFailure(ActionResult r)=>TailCalls.Add("OrdinaryStorage");
    private void TrainingActionFailure(ActionResult r)=>TailCalls.Add("Training");
    private void WantedActionFailure(ActionResult r)=>TailCalls.Add("Wanted");
    private void WantedTurnInActionFailure(ActionResult r)=>TailCalls.Add("WantedTurnIn");
    private void WantedLifecycleActionFailure(ActionResult r)=>TailCalls.Add("WantedLifecycle");
    private void WantedCombatActionFailure(ActionResult r)=>TailCalls.Add("WantedCombat");
    private void WantedWarrantActionFailure(ActionResult r)=>TailCalls.Add("WantedWarrant");
    private void WantedRecoveryActionFailure(ActionResult r)=>TailCalls.Add("WantedRecovery");
    private void PlayerGrowthActionFailure(ActionResult r)=>TailCalls.Add("PlayerGrowth");
    private void ConnectionLost(string message)=>throw new Exception("forbidden real disconnect/reconnect branch: "+message);
    private void CancelFactionTravelRecovery(bool value)=>throw new Exception("unexpected travel recovery");
    private void RequestAdventureCatalog()=>throw new Exception("unexpected catalog request");
    private void Send<T>(ushort opcode,T value)=>throw new Exception("unexpected unrelated send");
    public void Action(ActionResult result)=>HandleAction(result);
    public void ResetForTest()=>ResetIndependentSkillSync();
    public void ReplaceConnectionAuthentication(long connection,long authentication)
    {_connectionGeneration=connection;_authenticationGeneration=authentication;}
    public bool ContainsPending(string id)=>_pending.ContainsKey(id);
    public string[] PendingRows()=>_pending.OrderBy(p=>p.Key,StringComparer.Ordinal)
        .Select(p=>p.Key+":"+p.Value.Opcode+":"+p.Value.Connection+":"+p.Value.Authentication+":"+p.Value.Character).ToArray();
    private byte[] BufferBytes=>(byte[])typeof(CombatTestSkillSyncBuffer).GetField("_data",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(_combatTestSkillSync)!;
    public bool BufferEmpty=>_combatTestSkillSync.Owner==""&&_combatTestSkillSync.Session==""&&_combatTestSkillSync.Hash==""
        &&_combatTestSkillSync.Revision==0&&_combatTestSkillSync.Skills is null&&!_combatTestSkillSync.Ready&&BufferBytes.Length==0;

    // Complete modeled state, excluding the independently advanced clock and sender delegate identity.
    public string Snapshot()=>System.Text.Json.JsonSerializer.Serialize(new{
        Owner,PendingId,SentAt,RetryAt,RetryCount,PendingCount,Ready,Saved,Failed,Negotiated,ResyncUsed,
        Queries,Sends=Sends.Select(x=>new{x.Opcode,x.Request}).ToArray(),Notices=Notices.Select(n=>new{n.Text,n.Error}).ToArray(),Suspends,UiResets,AppliedBooks,
        BufferOwner=_combatTestSkillSync.Owner,Session=_combatTestSkillSync.Session,
        Revision=_combatTestSkillSync.Revision,Hash=_combatTestSkillSync.Hash,BufferReady=_combatTestSkillSync.Ready,
        NextResync=_skillSyncNextResync,Changes=_skillSyncChanges,Snapshots=_skillSyncSnapshots,
        Pending=PendingRows(),TailCalls=TailCalls.ToArray(),BufferBytes,Skills=_combatTestSkillSync.Skills,
        MapSuspensions=_skillSyncMapSuspensions,MapGatesClosed=_skillSyncMapGatesClosed,NonzeroPages=_skillSyncNonzeroPages,
        IntentResolved=_combatTestSkillIntentResolved,AcceptedSession=_combatTestSkillAcceptedSession,
        ClockEpoch=_combatTestSkillClockEpoch,ClockAt=_combatTestSkillClockAt,ServerTime=_combatTestSkillServerTime,
        Learned=_combatTestLearnedById.OrderBy(p=>p.Key).ToArray(),CombatState=_combatTestState,
        Connection=_connectionGeneration,Authentication=_authenticationGeneration,Character,Generation,
        Authenticated=_authenticated,Leaving=_leaving,Connected=_connection.Connected,
        LegacyGameplayEnabled,CombatTestOwner,CombatTestUiAlive,CombatTestLegacySkillSync,
        Dialogue=_pendingDialogue,Selection=_pendingSelection,Events=_pendingEvents,EventCursor=_eventCursor,
        TravelIntent=_travelIntent,WantedEnvelopeProbeOnly,AdventureProbeEnabled,LogoutPending=_logoutPending});
}
}

