using Godot;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
    // Explicit Q only. No queued intent, nearest-target persistence, approach or repeat timer.
    private bool HandleNearestBasicAttackShortcut(InputEvent input)
    {
        if(options?.All31CombatEnabled!=true||input is not InputEventKey{Pressed:true,Echo:false,Keycode:Key.Q} key||
            key.CtrlPressed||key.AltPressed||key.MetaPressed||key.ShiftPressed||BasicAttackTextFocused||BasicAttackModalOpen)return false;
        GetViewport().SetInputAsHandled();
        if(!ClickAttackAdmitted||BasicAttackOwner is null||ClickAttackOwner is null||!all31Client.Ready||
            commandRevision is not null||queuedMove is not null||position is not{} p)return true;
        if(!GuideDestinationMotionSettled(p)){status.Text="NEW近身索敌：位置尚未确认静止；未发送攻击";return true;}
        // _Input normally cancels the old click loop before this handler. Explicitly retire it too.
        CancelClickAttack();
        IEnumerable<NewNearestAttackCandidate> Candidates()
        {
            foreach(var pair in all31Client.Published)
            {
                var hp=pair.Value;
                if(hp.Hp<=0||!BasicAttackInputAllowed(pair.Key)||
                    !ClickAttackTargetPosition(pair.Key,hp,out double x,out double z)||
                    map is null||!map.IsNativeOrdinarySegment(p.X,p.Z,x,z))continue;
                yield return new(pair.Key,hp.Generation,hp.TargetRevision,hp.Hp,x,z);
            }
        }
        if(!NewConfiguredNearestAttack.Dispatch(true,p.X,p.Z,Candidates(),AttackAll31Monster))
            status.Text="NEW近身索敌：没有已确认可普攻的近身目标；未移动或发送攻击";
        RefreshBasicAttackBar();return true;
    }
}
