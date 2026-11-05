using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private CombatTestState? _combatStatusState;
    private uint _combatStatusOwner;
    private int _combatStatusGeneration;
    private long _combatStatusActorRevision,_combatStatusPlayerRevision;
    private void RememberCombatTestHudActor(BusinessActorState actor)
    {
        if(_combatStatusOwner!=actor.CharacterId||_combatStatusGeneration!=actor.Generation)
        {
            ResetCombatTestStatus();_combatStatusOwner=actor.CharacterId;_combatStatusGeneration=actor.Generation;
        }
        _combatStatusActorRevision=Math.Max(_combatStatusActorRevision,actor.Revision);
        if(actor.Adventure is{} player)RememberCombatTestHudPlayer(player);
    }
    private void RememberCombatTestHudPlayer(AdventurePlayerSummary player)
    {
        if(player.CharacterId==_combatStatusOwner&&player.CharacterGeneration==_combatStatusGeneration)
            _combatStatusPlayerRevision=Math.Max(_combatStatusPlayerRevision,player.Revision);
    }
    public void ObserveCombatTestStatus(CombatTestState state,bool saved)
    {
        // The authenticated transport owns the session. This second gate owns
        // only the currently displayed actor and explicit Saved projection.
        if(!saved||!state.Enabled||state.PolicyId!=CombatTestContract.Policy||state.CharacterId!=_combatStatusOwner||
            state.Generation!=_combatStatusGeneration||state.Level<1||state.MaxHp<=0||state.MaxMana<0||state.MaxStamina<0||
            state.Hp<0||state.Hp>state.MaxHp||state.Mana<0||state.Mana>state.MaxMana||state.Stamina<0||state.Stamina>state.MaxStamina)return;
        if(_combatStatusState is{} old&&(state.Revision<old.Revision||state.ActorRevision<old.ActorRevision||state.PlayerRevision<old.PlayerRevision))return;
        _combatStatusState=state;ApplyCombatTestStatus();
    }
    private void ApplyCombatTestStatus()
    {
        if(Page!="adventure"||_adventureHud is null||_combatStatusState is not{} state)return;
        if(state.ActorRevision<_combatStatusActorRevision||state.PlayerRevision<_combatStatusPlayerRevision)
        {
            _adventureHud.SetText("$mpLbl","内力同步中");_adventureHud.SetText("$JlLbl","体力同步中");
            _adventureHud.SetFill("$myMpSlider/fg",0);_adventureHud.SetFill("$myJlSlider/fg",0);return;
        }
        _adventureHud.SetText("$HeroLevel",state.Level.ToString());
        _adventureHud.SetText("$hpLbl",$"{state.Hp}/{state.MaxHp}");_adventureHud.SetFill("$myHpSlider/fg",state.Hp/(double)state.MaxHp);
        _adventureHud.SetText("$mpLbl",$"内力 {state.Mana}/{state.MaxMana}");_adventureHud.SetFill("$myMpSlider/fg",state.MaxMana==0?0:state.Mana/(double)state.MaxMana);
        _adventureHud.SetText("$JlLbl",$"体力 {state.Stamina}/{state.MaxStamina}");_adventureHud.SetFill("$myJlSlider/fg",state.MaxStamina==0?0:state.Stamina/(double)state.MaxStamina);
        foreach(string name in new[]{"$mpLbl","$JlLbl"})
            if(_adventureHud.Component<Label>(name) is{} label)label.TooltipText="服务器已保存的 NEW 测试资源；体力不宣称原版精力规则";
    }
    public void ResetCombatTestStatus()
    {
        ResetCombatTestRules();_combatStatusState=null;_combatStatusOwner=0;_combatStatusGeneration=0;_combatStatusActorRevision=_combatStatusPlayerRevision=0;
        if(Page!="adventure"||_adventureHud is null)return;
        _adventureHud.SetText("$mpLbl","内力未开放");_adventureHud.SetText("$JlLbl","精力未开放");
        _adventureHud.SetFill("$myMpSlider/fg",0);_adventureHud.SetFill("$myJlSlider/fg",0);
    }
}
