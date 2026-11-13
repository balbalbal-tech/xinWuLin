using Jianxia2.Shared;
namespace Godot
{
    // Controlled clock and diagnostics only. No Godot API/engine assembly.
    internal static class Time { internal static ulong Now=1000; public static ulong GetTicksMsec()=>Now; }
    internal static class GD { public static void PrintErr(string text)=>throw new InvalidOperationException(text); }
}
namespace Jianxia2.Client.Business
{
    internal sealed class SourceClickGesture { public int CancelCount; public void Cancel()=>CancelCount++; }
    internal sealed class FixtureConnection { public bool Connected=true; }
    internal sealed class FixtureStation { public void Clear(bool value)=>throw new InvalidOperationException("unexpected first entry"); }
    internal sealed class FixtureUi
    {
        public string Page="adventure"; public bool ModalOpen=false;
        public ActiveSkillState? Displayed; public long Remaining; public bool CanCast; public string Feedback="";
        public int ClearCount,ObserveNullCount; public List<string> Notices=[];
        public void UpdateOrdinaryCombatCast(ActiveSkillState? s,long remaining,bool selected,bool canCast,string text)
        { Displayed=s;Remaining=remaining;CanCast=canCast;Feedback=text;if(s is null)ClearCount++; }
        public void UpdateOrdinaryCombatCastFeedback(ActiveSkillState? s,long remaining,bool selected,bool canCast,string text,string second,ActiveSkillTarget? target)
        { Displayed=s;Remaining=remaining;CanCast=canCast;Feedback=text; }
        public void ObserveOrdinaryCombat(OrdinaryCombatState? state){if(state is null)ObserveNullCount++;}
        public void CloseActiveSkills(){}
        public void SetAdventureNotice(string text)=>Notices.Add(text);
        public void ShowActiveSkills(ActiveSkillState? s,string text,bool busy,bool ready)=>throw new InvalidOperationException("nonordinary UI path");
        public void UpdateActiveSkillCooldown(long remain,bool ready)=>throw new InvalidOperationException("nonordinary cooldown path");
        public void ShowAdventureWorld(BusinessActorState state)=>throw new InvalidOperationException("first entry UI");
        public void UpdateAdventureWorld(BusinessActorState state,AdventureMovementState movement){}
    }
    // All visual methods below are observations, never native actor/effect execution.
    internal sealed class AdventureView
    {
        public bool IsReady=true,ActiveSkillReady=true;
        public string ActiveSkillDiagnostic="controlled view";
        public int ClearCount,ApplyCount,SeedCount,SyncCount; public List<ActiveSkillEvent> Applied=[];
        public void ClearActiveSkill(){ClearCount++;}
        public void SetOrdinaryActiveSkillSelection(bool selected){}
        public bool PrepareActiveSkill(ActiveSkillState state,OwnedRabbitTargetRef? target)=>true;
        public void SyncActiveSkillSnapshot(ActiveSkillState state,bool retained)=>SyncCount++;
        public void SeedActiveSkillPending(ActiveSkillEvent start,ActiveSkillEvent[] events)=>SeedCount++;
        public bool ApplyActiveSkillEvent(ActiveSkillEvent e){ApplyCount++;Applied.Add(e);return true;}
        public void Apply(BusinessActorState actor,AdventureMovementState movement,long generation,string epoch)
            =>throw new InvalidOperationException("native view application forbidden");
    }
    public partial class BusinessMain
    {
        private readonly FixtureUi _ui=new();
        private readonly FixtureConnection _connection=new();
        private readonly FixtureStation _station=new();
        private readonly SourceClickGesture _stationClick=new();
        private readonly Dictionary<string,Pending> _pending=[];
        private BusinessActorState? _cachedBusinessState;
        private AdventureWorldState? _adventureWorld=null;
        private FactionTravelState? _travelState=null;
        private object? _pendingStarterStory=null;
        private sealed record QuestPending(ushort Opcode);
        private QuestPending? _pendingQuest283=null;
        private bool _authenticated=true,_leaving=false,_combatTestMode=false,_travelReconnectRunning=false;
        private uint _selected=7;
        private long _connectionGeneration=1,_authenticationGeneration=1;
        private bool LegacyGameplayEnabled=>true;
        private bool CombatTestMutationPending=>false;
        private bool PathConnectionFaulted=>false;
        private bool AdventureGameplayReady=>true;
        private bool QuanzhouGameplayReady=>true;
        private bool TravelGeometrySuppressed=>false;
        private bool WantedEnvelopeProbeOnly=>true;
        private int _nextId;
        private readonly List<(ushort Opcode,Versioned Request)> Sent=[];
        private readonly List<string> Ancillary=[];
        private bool TryPathStop(){Ancillary.Add("TryPathStop:false");return false;}
        private void CancelCombatTestClickAttack(string reason)=>Ancillary.Add("click:"+reason);
        private void CancelCombatTestNpc()=>Ancillary.Add("combatNpc");
        private void CancelFactionTravelNavigation()=>Ancillary.Add("navigation");
        private void CancelNpcApproach()=>Ancillary.Add("npcApproach");
        private void StarterStoryMovementObserved()=>Ancillary.Add("storyMovement");
        private void Quest283MovementObserved()=>Ancillary.Add("questMovement");
        private void StarterTrainingMovementObserved()=>Ancillary.Add("trainingMovement");
        private void NoviceHuntingMovementObserved()=>Ancillary.Add("huntingMovement");
        private static Exception Unexpected(string name)=>new InvalidOperationException("unexpected collaborator:"+name);
        private void CloseStarterStory()=>throw Unexpected("Move-only story");
        private void InvalidateStarterTraining()=>throw Unexpected("Move-only training");
        private void InvalidateNoviceHunting()=>throw Unexpected("Move-only hunting");
        private bool NoviceHuntingOwnerCurrent(NoviceHuntingPending p)=>throw Unexpected("rabbit projection");
        private bool CurrentStarterMenuMatches(StarterStoryMenu menu)=>throw Unexpected("lesson");
        private void RefreshOrdinaryCombatLesson(string message)=>throw Unexpected("lesson refresh");
        private void RetireWanted()=>throw Unexpected("first entry wanted");
        private void RetireTraining()=>throw Unexpected("first entry training");
        private void OrdinaryGrowthActorObserved(BusinessActorState actor)=>throw Unexpected("first entry growth");
        private void RequestAdventureWorld()=>throw Unexpected("first entry world");
        private void RequestFactionTravelState()=>throw Unexpected("first entry travel");
        private bool ProcessOrdinarySkillWait()
        {
            if(_ordinarySkillRecovery is not null||_ordinarySkillRetired is not null)throw Unexpected("recovery watchdog");
            return false;
        }
        // Bounded transport double, NOT production Send or a socket. Crucially
        // request admission/tracking below still uses the selected real methods.
        private void Send(ushort opcode,Versioned request)
        {
            bool allowed=opcode switch {
                AdventureMovementOp.Stop=>CanSendAdventureMovement(opcode),
                ActiveSkillOp.Cast or ActiveSkillOp.StateRequest=>CanSendActiveSkill(opcode),
                OrdinaryCombatOp.StateRequest=>CanSendOrdinaryCombat(opcode),
                _=>throw Unexpected("send opcode "+opcode)
            };
            if(!allowed)return;
            string id="fixture-"+(++_nextId);
            request=request with{RequestId=id};
            _pending.Add(id,new(opcode,_connectionGeneration,_authenticationGeneration,_selected));
            TrackAdventureMovementRequest(id,opcode);
            TrackActiveSkillRequest(id,opcode);
            TrackOrdinaryCombatRequest(id,opcode);
            Sent.Add((opcode,request));
        }
    }
}
