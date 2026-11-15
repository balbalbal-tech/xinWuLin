using Jianxia2.BusinessHost.OrdinaryPractice;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;
internal sealed partial class ActiveSkillService
{
    private static void ValidatePracticeCastIdentity(OnlineState state,uint id,StoredActiveSkillOwner owner,StoredLuohanCast cast)
    {
        var p=state.AdventurePlayers[id];var intent=cast.Intent;var reference=intent.PracticeTarget!;
        var round=OrdinaryPracticeSkillPolicy.Resolve(p,reference);
        RequireWhole(PracticeSkillOwner(state,id,false)&&intent.RabbitTarget is null&&intent.SkillId is 35 or 36&&
            intent.SkillLevel==OrdinaryCombat.Ordinary35UpgradePolicy.LevelAt(owner,intent.SkillId,intent.CastSequence)&&p.Ordinary35Upgrade is{} upgrade&&
            round.ExpectedPlayerRevision>upgrade.ExpectedPlayerRevision&&intent.PositionRevision>round.ExpectedPlayerRevision&&
            intent.PositionRevision<p.Revision&&cast.PracticeAdmissionActorRevision>round.ExpectedActorRevision&&
            cast.PracticeAdmissionActorRevision<=state.Gameplay.Actors[id].Revision&&cast.AcceptedMs>=round.StartedUnixMs&&
            (round.CompletedUnixMs==0||cast.AcceptedMs<=round.CompletedUnixMs),"practice_cast_admission");
        var impacts=round.SkillTimeline!.Impacts.Where(x=>x.SkillSource?.CastId==cast.CastId).ToArray();
        RequireWhole(impacts.Length==cast.Slots.Count(s=>s.Status=="resolved"),"practice_resolved_bijection");
        foreach(var slot in cast.Slots.Where(s=>s.Status=="resolved"))
        {
            var hits=impacts.Where(x=>x.SkillSource!.Slot==slot.Slot).ToArray();
            RequireWhole(hits.Length==1,"practice_slot_receipt");var hit=hits[0];var source=hit.SkillSource!;
            RequireWhole(hit.Target==reference&&hit.BasicSource is null&&hit.RequestId==cast.CastId&&hit.RequestSha256==cast.IntentSha256&&
                source.CastSequence==intent.CastSequence&&source.CombatRevisionBefore>intent.ExpectedRevision&&source.CombatRevisionBefore<owner.Revision&&
                hit.ExpectedPlayerRevision>=intent.PositionRevision+1&&hit.ExpectedActorRevision>=cast.PracticeAdmissionActorRevision&&
                hit.UnixMs==slot.ResolvedMs&&hit.HpBefore==(slot.Impact?.Damage?.HpBefore??hit.HpAfter)&&
                hit.HpAfter==(slot.Impact?.Damage?.HpAfter??hit.HpBefore),"practice_source_link");
            var events=cast.Events.Where(e=>e.StageSlot==slot.Slot&&e.Kind!="FetterExpired").ToArray();
            RequireWhole(events.Length>0&&events.All(e=>e.PracticeTarget==reference&&e.PlayerRevision==hit.ExpectedPlayerRevision+1&&e.Revision==source.CombatRevisionBefore+1),"practice_stage_revision");
        }
        RequireWhole(cast.Events[0].PlayerRevision==intent.PositionRevision+1&&cast.Events[0].Revision==intent.ExpectedRevision+1,"practice_admission_event");
    }
}
