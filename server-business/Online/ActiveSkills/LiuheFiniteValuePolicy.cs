using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Explicit NEW finite policy adapter, separate from the strict provider.
// Does not grant skills or create activation/save markers on its own.
internal static class LiuheFiniteValuePolicy
{
    // Source39 adapter explicitly admits each existing exact world marker. It never
    // relabels a standard capture as field or merely trusts a receiver mode.
    internal static bool WorldAllowed(OnlineState s)=>
        MobileBladeRootCombatPolicy.SingleWorldEnabled(s)||
        MobileBladeRootCombatPolicy.FieldWorldEnabled(s)||
        MobileBladeRootCombatPolicy.EnduranceWorldEnabled(s);
    internal static LiuheAttributeWitness Produce(OnlineState s,uint id)
    {
        if(!WorldAllowed(s)||s.MobileTumoWorld is not{} world||
            !s.AdventurePlayers.TryGetValue(id,out var player)||!s.Gameplay.Actors.TryGetValue(id,out var actor)||
            actor.Level!=1||player.Route!=0||MobileTumoEquipmentPolicy.Find(s,id) is not{} owner)
            throw new InvalidDataException("liuhe_finite_value_policy_domain");
        MobileTumoEquipmentPolicy.ValidatePlayer(s,id);
        return new(1,MobileLiuheRootContract.AttributeProducerId,MobileLiuheRootContract.AttributeProducerSha256,
            world.Version,world.Policy,world.Sha256,id,player.CharacterGeneration,actor.Level,player.Route,
            actor.Revision,player.Revision,owner.Revision,10,10,10,10,10);
    }
    internal static LiuheRootSnapshot Capture(OnlineState s,uint id)
        =>LiuheRootCombatArithmetic.Capture(s,id,Produce(s,id));
    internal static void ValidateHistorical(OnlineState s,uint id,LiuheRootSnapshot? snapshot)
    {
        LiuheRootCombatArithmetic.ValidateSnapshot(s,id,snapshot);
        var now=Produce(s,id);var a=snapshot!.Attributes;
        if(a.ActorRevision>now.ActorRevision||a.PlayerRevision>now.PlayerRevision||a.WeaponOwnerRevision>now.WeaponOwnerRevision)
            throw new InvalidDataException("liuhe_finite_revision_rollback");
        LiuheRootCombatArithmetic.ValidateProducerReplay(snapshot,now with
            {ActorRevision=a.ActorRevision,PlayerRevision=a.PlayerRevision,WeaponOwnerRevision=a.WeaponOwnerRevision});
    }
}
