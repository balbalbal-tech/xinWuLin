using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

internal partial class SourceRolePreview
{
    private (uint Character,int Generation,uint Appearance,string Gender)? _combatPreviewOwner;
    private CombatTestState? _combatPreviewState;
    internal string CombatEquipmentPreviewDiagnostic { get; private set; } = "combat_preview_not_ready";
    internal bool ApplyCombatEquipmentAppearance(CombatTestState state,AdventurePlayerSummary hero)
    {
        if(_released||_actor is null)return false;
        try
        {
            var owner=(state.CharacterId,state.Generation,hero.AppearanceId,hero.Gender);
            if(!CombatTestItemGate.ValidInventory(state)||state.CharacterId!=hero.CharacterId||state.Generation!=hero.CharacterGeneration||
                state.Hp<=0||state.ActorRevision<1||state.PlayerRevision<1||state.Revision<0||
                !AdventureAvatarAssets.Supports(hero.AppearanceId,hero.Gender)||_actor.ModelPath!=AdventureAvatarAssets.Model(hero.AppearanceId,hero.Gender)||
                _combatPreviewOwner is{} previousOwner&&previousOwner!=owner)
                throw new InvalidDataException("combat_preview_owner_mismatch");
            var equipped=state.Items.Where(i=>i.EquipmentSlot>0).OrderBy(i=>i.EquipmentSlot).ToArray();
            var weapon=equipped.SingleOrDefault(i=>i.EquipmentSlot==2);
            if(state.EquippedWeaponType!=(weapon?.WeaponType??-1)||weapon is not null&&(weapon.Genre!=0||weapon.WeaponType!=weapon.Detail))
                throw new InvalidDataException("combat_preview_weapon_type_conflict");
            if(_combatPreviewState is{} old&&(state.Revision<old.Revision||state.ActorRevision<old.ActorRevision||state.PlayerRevision<old.PlayerRevision||
                (state.Revision==old.Revision||state.PlayerRevision==old.PlayerRevision)&&!equipped.SequenceEqual(old.Items.Where(i=>i.EquipmentSlot>0).OrderBy(i=>i.EquipmentSlot))))
                throw new InvalidDataException("combat_preview_revision_conflict");
            var exact=CombatTestEquipmentAppearance.Find(weapon);
            var fallback=exact is null?CombatTestEquipmentAppearance.FallbackDisplay(weapon):null;
            var upper=CombatTestClothingAppearance.Find(equipped.SingleOrDefault(i=>i.EquipmentSlot==1));
            _actor.SetCombatTestEquipmentDisplay(exact,fallback,weapon?.WeaponType??-1);
            _actor.SetCombatTestClothingAppearance(upper);
            _actor.UpdateState(Vector3.Zero,moving:false,dead:false,snap:true);
            _combatPreviewOwner=owner;_combatPreviewState=state;
            CombatEquipmentPreviewDiagnostic=(weapon is null?"未持武器":exact is not null?"原武器模型":fallback is not null?"NEW替代武器模型":"该武器无对应模型")+
                (equipped.Any(i=>i.EquipmentSlot is 1 or 3 or 4&&CombatTestClothingAppearance.Find(i) is null)?"；部分衣装仍为角色基础外观":"");
            return true;
        }
        catch(Exception error)
        {
            CombatEquipmentPreviewDiagnostic=error is InvalidDataException?error.Message:error.GetType().Name;
            GD.PushWarning("COMBAT_ROLE_PREVIEW_FAILED "+CombatEquipmentPreviewDiagnostic);
            Release();Visible=false;return false;
        }
    }
}
