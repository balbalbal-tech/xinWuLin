using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.HeadgearFocus;
namespace Jianxia2.BusinessHost.ActiveSkills;

// NEW attack-input addition only. The profile's FixedDefense is the TARGET's
// defense: the cap's displayed defense 4 must never be added to it.
internal static class OrdinaryHeadgearDamage
{
    internal static HeadgearCombatSnapshot? Capture(OnlineState state,uint id,StoredActiveSkillOwner owner,long now)
    {
        var p=state.AdventurePlayers[id];
        if(p.HeadgearFocusBirth is null)return null;
        if(!ReferenceEquals(state.ActiveSkills.GetValueOrDefault(id),owner)||owner.CharacterId!=id||owner.Generation!=p.CharacterGeneration||owner.OrdinaryTraining is null||!HeadgearBirthPolicy.Authorised(state,p))throw Bad("owner");
        var a=state.Gameplay.Actors[id];HeadgearFocusHistory.Validate(p,a.Revision);
        var captured=HeadgearFocusHistory.At(p,a.Revision,p.Revision);
        ValidateCut(p,captured,a.Revision,p.Revision,now);return captured;
    }
    internal static LuohanQaProfile Profile(LuohanQaProfile original,HeadgearCombatSnapshot? captured)=>
        captured?.Equipped==true ? original with{Attack=checked(original.Attack+HeadgearFocusHistory.AttackInputBonus(captured))}:original;
    // The already-promoted rabbit basic path has a flat attack input followed by
    // the existing HP clamp. Legacy v1 hits never call this helper.
    internal static int BasicInput(int original,HeadgearCombatSnapshot? captured)=>checked(original+HeadgearFocusHistory.AttackInputBonus(captured));
    internal static void ValidateCut(StoredAdventurePlayer p,HeadgearCombatSnapshot? captured,long actorCut,long playerCut,long actionTime)
    {
        if(p.HeadgearFocusBirth is null)
        {if(captured is not null)throw Bad("legacy_snapshot");return;}
        if(captured is null||!HeadgearFocusHistory.Matches(p,captured,actorCut,playerCut))throw Bad("history_cut");
        if(actionTime<p.HeadgearFocusBirth.CreatedUtc.ToUnixTimeMilliseconds()||
            (p.HeadgearFocus?.Receipts??[]).Any(x=>x.Sequence<=captured.LocationSequence&&x.UnixMs>actionTime))throw Bad("history_clock");
    }
    internal static void ValidateCast(OnlineState state,uint id,StoredActiveSkillOwner owner,StoredLuohanCast cast)
    {
        var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];
        if(p.HeadgearFocusBirth is null){ValidateCut(p,cast.HeadgearFocus,0,0,cast.AcceptedMs);return;}
        if(!ReferenceEquals(state.ActiveSkills.GetValueOrDefault(id),owner)||owner.CharacterId!=id||owner.Generation!=p.CharacterGeneration||owner.OrdinaryTraining is null||!HeadgearBirthPolicy.Authorised(state,p)||cast.HeadgearFocus is not{} snap||
            snap.ActorRevision<=owner.OrdinaryTraining.ExpectedActorRevision||snap.ActorRevision>=a.Revision||
            snap.PlayerRevision!=cast.Intent.PositionRevision||snap.PlayerRevision>=p.Revision||
            cast.Intent.RabbitTarget is not null&&snap.ActorRevision+1!=cast.RabbitAdmissionActorRevision||
            cast.Intent.PracticeTarget is not null&&snap.ActorRevision+1!=cast.PracticeAdmissionActorRevision||
            (p.HeadgearFocus?.Receipts??[]).Any(x=>x.ActorRevisionAfter==snap.ActorRevision+1||x.PlayerRevisionAfter==snap.PlayerRevision+1))throw Bad("cast_fence");
        ValidateCut(p,snap,snap.ActorRevision,cast.Intent.PositionRevision,cast.AcceptedMs);
    }
    private static InvalidDataException Bad(string code)=>new("headgear_damage_"+code);
}
