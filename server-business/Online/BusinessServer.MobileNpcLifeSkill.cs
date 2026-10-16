using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // Explicit NEW finite mapping from the actual persisted learning authority
    // to the original U8 read address. This is not a recovered SkillManager load.
    internal int ReadMobileNpcTalkLifeSkillLevel(IsolatePreExportScope scope,
        MobilePlayerSenderLease lease,int category,int skill)
    {
        lock(_gate)
        {
            if(_mobileOptions?.EnableNpcDialogueTest!=true||!MobileBoundedPortalLifetimeEnabled)
                throw new NotSupportedException("npc_life_skill_bounded_domain_required");
            if(!ReferenceEquals(scope,_mobileTaskEventScope))
                throw new InvalidOperationException("npc_life_skill_foreign_scope");
            if(category!=0||skill!=3)throw new NotSupportedException("npc_life_skill_index_domain");
            _=ValidateMobilePlayerSender(lease);
            int index=lease.Registry.InspectPlayerBacking(lease.Runtime).PlayerPoolIndex;
            _=scope.RequireNpcTalkPlayer(index,NpcTalkPhase.TargetMain,0);
            var token=new ActorToken(lease.Character,_store.State.Gameplay.Actors[lease.Character].Generation);
            var before=_npc.ActorSnapshot(token);
            int ReadLevel(LearningActor actor)
            {
                if(actor.Id!=lease.Character||actor.Generation!=token.Generation||
                    actor.Generation!=lease.CharacterGeneration||actor.Revision<1||actor.Skills is null)
                    throw new InvalidOperationException("npc_life_skill_authority_identity");
                if(!actor.Skills.TryGetValue(3,out var value))return 0;
                if(value is null||value.Id!=3||value.Level is <0 or >255)
                    throw new NotSupportedException("npc_life_skill_authority_level_domain");
                return value.Level;
            }
            int level=ReadLevel(before);
            _=ValidateMobilePlayerSender(lease);
            int result=lease.Registry.ProjectBoundedPlayerLifeSkillLevel(lease.Runtime,lease.Character,
                before.Generation,before.Revision,category,skill,level);
            var after=_npc.ActorSnapshot(token);
            if(after.Revision!=before.Revision||ReadLevel(after)!=level||
                _store.State.Gameplay.Actors[lease.Character].Generation!=token.Generation||result!=level)
                throw new InvalidOperationException("npc_life_skill_authority_changed");
            _=ValidateMobilePlayerSender(lease);
            _=scope.RequireNpcTalkPlayer(index,NpcTalkPhase.TargetMain,0);
            return result;
        }
    }
}
