using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    // NEW, explicitly enabled, non-persistent V1 same-life intent. Never a server cancellation.
    private sealed class PracticeRepeat(PracticeBasicSelection selection,long connection,long authentication,long epoch,long navigation,Vec3 position,Vec3 targetPosition)
    {
        internal readonly PracticeBasicSelection Selection=selection;
        internal readonly long Connection=connection,Authentication=authentication,Epoch=epoch,Navigation=navigation;
        internal readonly Vec3 Position=position,TargetPosition=targetPosition;
        internal NoviceHuntingPending? Pending;
        internal ulong Due;
        internal long Admissions;
    }
    private PracticeRepeat? _practiceRepeat,_practiceRepeatSending;
    private void StopPracticeRepeat(PracticeRepeat? expected=null)
    {
        if(_practiceRepeat is null||expected is not null&&!ReferenceEquals(expected,_practiceRepeat))return;
        _practiceRepeat=null; // Retire before UI; accepted/pending attacks remain untouched.
        _ui.SetPracticeRepeatRunning(false);
    }
    private bool PracticeRepeatCurrent(PracticeRepeat loop)=>ReferenceEquals(loop,_practiceRepeat)&&
        ReferenceEquals(loop.Selection,_practiceBasicSelection)&&loop.Connection==_connectionGeneration&&loop.Authentication==_authenticationGeneration&&
        loop.Epoch==_rabbitTrainingEpoch&&loop.Navigation==_ui.CombatTestNavigationRevision&&
        !_combatTestMode&&!MobileBootstrapEnabled&&!_configuredWorldEntry&&MobileCombatWindowFocused&&OrdinaryCombatOwner&&!OrdinaryCombatDeathBlocked&&
        _authenticated&&_connection.Connected&&!_leaving&&!_ui.ModalOpen&&!_ui.TextFocused&&_ui.PracticeRepeatSurfaceCurrent&&
        _adventureMovement is{Moving:false,Saved:true,GsMap:100,ClientMap:10025} movement&&movement.Position==loop.Position&&
        movement.Session==loop.Selection.MovementSession&&movement.CharacterId==loop.Selection.Character&&movement.CharacterGeneration==loop.Selection.CharacterGeneration&&
        _pendingAdventureMovement is null&&_rabbitTrainingState is{Adopted:true,Practice.Version:1,Practice.Generation:>1} state&&
        state.CharacterId==loop.Selection.Character&&state.CharacterGeneration==loop.Selection.CharacterGeneration&&
        state.MovementSession==loop.Selection.MovementSession&&state.Practice.Generation==loop.Selection.Round&&
        state.Session.Length==64&&state.SessionExpiresUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()&&
        state.Targets.SingleOrDefault(t=>t.TargetId==loop.Selection.Target&&t.Generation==loop.Selection.Round) is{Hp:>0,LootAvailable:false,PracticeTarget:null} target&&
        target.GsMap==100&&target.ClientMap==10025&&target.Position.IsFinite&&target.Position==loop.TargetPosition&&Vec3.Distance(movement.Position,target.Position)<=state.AttackRange;
    private bool SchedulePracticeRepeat(PracticeRepeat loop,NoviceHuntingState state)
    {
        // Use the server's relative interval, not a comparison of two machines' wall clocks.
        if(state.ServerUnixMs<0||state.NextAttackUnixMs<0||state.AttackCooldownMs is <1 or >10000)return false;
        long remaining=state.NextAttackUnixMs>state.ServerUnixMs?state.NextAttackUnixMs-state.ServerUnixMs:0;
        if(remaining>10000)return false;
        loop.Due=Time.GetTicksMsec()+(ulong)Math.Max(remaining,state.AttackCooldownMs);return true;
    }
    private void TogglePracticeRepeat(NoviceHuntingState shown)
    {
        if(_practiceRepeat is not null){StopPracticeRepeat();return;}
        if(!ReferenceEquals(shown,_rabbitTrainingState)||_practiceBasicSelection is not{} selected||
            !CanSendNoviceHunting(NoviceHuntingOp.Attack)||_pendingOrdinaryCombat is not null||_pendingActiveSkill is not null||
            _ordinaryCombatState?.Combat is{PendingCastId.Length:>0}||_adventureMovement is not{} movement)return;
        var target=shown.Targets.SingleOrDefault(t=>t.TargetId==selected.Target&&t.Generation==selected.Round);
        if(target is null)return;
        var loop=new PracticeRepeat(selected,_connectionGeneration,_authenticationGeneration,_rabbitTrainingEpoch,_ui.CombatTestNavigationRevision,movement.Position,target.Position);
        _practiceRepeat=loop;_ui.SetPracticeRepeatRunning(true);
        if(!PracticeRepeatCurrent(loop)||!SchedulePracticeRepeat(loop,shown))StopPracticeRepeat(loop);
    }
    private void ObservePracticeRepeatInput(InputEvent input)
    {
        if(_practiceRepeat is null)return;
        if((input is InputEventKey{Pressed:true}||input is InputEventMouseButton{Pressed:true})&&!_ui.PracticeRepeatOwnsActivation(input))StopPracticeRepeat();
    }
    private void TrackPracticeRepeat(string id,ushort opcode)
    {
        if(_practiceRepeatSending is not{} loop||!ReferenceEquals(loop,_practiceRepeat))return;
        if(opcode!=NoviceHuntingOp.Attack||!PracticeRepeatCurrent(loop)||_pendingNoviceHunting is not{} pending||pending.Id!=id||
            pending.TargetId!=loop.Selection.Target||pending.TargetGeneration!=loop.Selection.Round||!NoviceHuntingOwnerCurrent(pending)||
            !Match(id,opcode,out var owner)||owner.Character!=loop.Selection.Character){StopPracticeRepeat(loop);return;}
        loop.Pending=pending;loop.Admissions++;
    }
    private void ObservePracticeRepeatReply(NoviceHuntingReply reply,NoviceHuntingPending? pending,bool changed)
    {
        if(_practiceRepeat is not{} loop||loop.Pending is null||changed||!ReferenceEquals(loop.Pending,pending))return;
        if(reply.RequestId!=loop.Pending.Id||reply.RequestOpcode!=NoviceHuntingOp.Attack||!reply.Accepted||!reply.Saved||reply.WasReplay||
            reply.State is not{} state||!ReferenceEquals(state,_rabbitTrainingState)||!PracticeRepeatCurrent(loop)||
            !SchedulePracticeRepeat(loop,state)){StopPracticeRepeat(loop);return;}
        loop.Pending=null; // Only this fully admitted fresh reply can schedule a new request ID.
    }
    private void ProcessPracticeRepeat()
    {
        if(_practiceRepeat is not{} loop)return;
        if(!PracticeRepeatCurrent(loop)){StopPracticeRepeat(loop);return;}
        if(loop.Pending is{} pending)
        {
            if(!ReferenceEquals(pending,_pendingNoviceHunting)||!NoviceHuntingOwnerCurrent(pending))StopPracticeRepeat(loop);
            return;
        }
        if(Time.GetTicksMsec()<loop.Due)return;
        if(!CanSendNoviceHunting(NoviceHuntingOp.Attack)||_pendingOrdinaryCombat is not null||_pendingActiveSkill is not null||
            _ordinaryCombatState?.Combat is{PendingCastId.Length:>0}){StopPracticeRepeat(loop);return;}
        long admitted=loop.Admissions;_practiceRepeatSending=loop;
        try{AttackNoviceHuntingTarget(loop.Selection.Target);}
        catch{StopPracticeRepeat(loop);throw;}
        finally{if(ReferenceEquals(_practiceRepeatSending,loop))_practiceRepeatSending=null;}
        if(ReferenceEquals(loop,_practiceRepeat)&&loop.Admissions==admitted)StopPracticeRepeat(loop);
    }
}
