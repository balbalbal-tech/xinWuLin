using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// One transient selection for the existing NEW ordinary attack. Not a learned skill,
// equipment state, queue, damage authority or persistent character property.
internal sealed class NewConfiguredBasicAttackSelection
{
    private sealed record Target(long Connection,uint Map,uint RuntimeMap,long Epoch,string Instance,uint Entity,long Generation);
    private Target? target;
    internal bool HasSelection=>target is not null;
    internal void Clear()=>target=null;
    internal void CaptureIssued(NewAll31ClientScope owner,string instance,NewConfiguredAll31Attack issued)
    {
        if(owner.ConnectionGeneration<1||owner.MapId==0||owner.RuntimeMapId==0||owner.MapEpoch<1||instance.Length!=32||instance.Any(c=>c is not (>= '0' and <= '9' or >= 'a' and <= 'f'))||
            owner.ExpectedInstanceId.Length>0&&owner.ExpectedInstanceId!=instance||
            issued.Version!=1||issued.RequestSequence<1||issued.MapId!=owner.MapId||issued.MapEpoch!=owner.MapEpoch||issued.WorldRevision<owner.EntryWorldRevision||
            issued.EntityId==0||issued.Generation<1||issued.TargetRevision<1)throw new InvalidDataException("basic_attack_issued_owner");
        target=new(owner.ConnectionGeneration,owner.MapId,owner.RuntimeMapId,owner.MapEpoch,instance,issued.EntityId,issued.Generation);
    }
    // Isolated candidate: current publication is supplied by the existing admitted owner.
    // Source-registry membership remains the caller's selection boundary. No attack DTO is built.
    internal bool TryCaptureSelection(NewAll31ClientScope? owner,string instance,IReadOnlyDictionary<uint,NewConfiguredAll31HealthRow> published,uint entity,long generation)
    {
        if(owner is null||owner.ConnectionGeneration<1||owner.MapId==0||owner.RuntimeMapId==0||owner.MapEpoch<1||owner.EntryWorldRevision<1||
            instance.Length!=32||instance.Any(c=>c is not (>= '0' and <= '9' or >= 'a' and <= 'f'))||
            owner.ExpectedInstanceId.Length>0&&owner.ExpectedInstanceId!=instance||entity==0||generation<1||
            !published.TryGetValue(entity,out var row)||row.EntityId!=entity||row.Generation!=generation||row.TargetRevision<1||
            row.Hp<=0||row.MaxHp<=0||row.Hp>row.MaxHp||row.LifeId!=$"{instance}:{entity}:{generation}")return false;
        target=new(owner.ConnectionGeneration,owner.MapId,owner.RuntimeMapId,owner.MapEpoch,instance,entity,generation);return true;
    }
    internal bool TryResolve(NewAll31ClientScope? owner,string instance,IReadOnlyDictionary<uint,NewConfiguredAll31HealthRow> published,bool connected,bool playerAlive,out uint entity)
    {
        entity=0;if(target is not{} selected)return false;
        if(!connected||!playerAlive||owner is null||owner.ConnectionGeneration!=selected.Connection||owner.MapId!=selected.Map||owner.RuntimeMapId!=selected.RuntimeMap||owner.MapEpoch!=selected.Epoch||instance!=selected.Instance||
            !published.TryGetValue(selected.Entity,out var current)||current.EntityId!=selected.Entity||current.Generation!=selected.Generation||current.LifeId!=$"{selected.Instance}:{selected.Entity}:{selected.Generation}"||current.Hp<=0)
        {Clear();return false;}
        // Never retain WorldRevision, TargetRevision or RuntimePoseRevision here.
        // Existing TryAttack/FieldAiAttackPose fetch those from the current owner when clicked.
        entity=selected.Entity;return true;
    }
}

// A pure view of existing gates. False means known-unsent: no queued action or retry.
internal readonly record struct NewConfiguredBasicAttackGate(bool All31,bool Connected,bool Ready,bool PlayerMayAct,bool CurrentWorld,bool TargetAdmitted,bool CombatReady,bool TextFocused,bool MovingOrTraveling,bool ModalOpen,bool NpcPending,bool PoseCurrent)
{
    internal bool Allows=>All31&&Connected&&Ready&&PlayerMayAct&&CurrentWorld&&TargetAdmitted&&CombatReady&&!TextFocused&&!MovingOrTraveling&&!ModalOpen&&!NpcPending&&PoseCurrent;
}
