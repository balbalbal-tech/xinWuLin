using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost.StarterStory;

// NEW Host-created, synchronous, nonserializable contact. Never stored on a player,
// menu or service. The callback resolves CURRENT native membership under the Host gate.
internal sealed class StarterStoryFixedContactProof
{
    internal enum Purpose { View, Accept, Finish, Equip, Unequip }
    private readonly StarterStoryCaller caller;
    private readonly string catalog,role;
    private readonly long revision;
    private readonly Purpose purpose;
    private readonly int task;
    private readonly Func<bool> current;
    private bool entered;
    internal StarterStoryFixedContactProof(StarterStoryCaller caller,string catalog,string role,long revision,
        Purpose purpose,int task,Func<bool> current)
    {this.caller=caller;this.catalog=catalog;this.role=role;this.revision=revision;this.purpose=purpose;this.task=task;this.current=current;}
    internal bool Enter(StarterStoryCaller actor,Purpose requested,int requestedTask,long expectedRevision)
    {
        if(entered)return false;
        entered=true; // Even refused invocation consumes this proof; a new live resolution is required.
        return caller==actor&&purpose==requested&&task==requestedTask&&revision==expectedRevision&&current();
    }
    internal bool OwnerCurrent(StoredAdventurePlayer p,string identity)=>entered&&p.CharacterId==caller.CharacterId&&
        p.CharacterGeneration==caller.Generation&&p.Revision==revision&&identity==catalog&&current();
    internal string Contact(StoredAdventurePlayer p,string identity,string actual,string expected,int id,bool finish)
    {
        if(!entered||p.CharacterId!=caller.CharacterId||p.CharacterGeneration!=caller.Generation||
            p.Revision!=revision||identity!=catalog||!current())return "fixed_task_contact_stale";
        if(actual!=role||expected!=role)return "starter_wrong_npc";
        if(id is <261 or >263)return "fixed_task_scope";
        if(purpose!=Purpose.View&&(task!=id||finish!=(purpose==Purpose.Finish)))return "fixed_task_proof_purpose";
        return "";
    }
}
internal sealed partial class StarterStoryService
{
    internal StarterStoryView? ViewFixedContact(StarterStoryCaller caller,string npc,long revision,StarterStoryFixedContactProof proof)
    {
        if(!proof.Enter(caller,StarterStoryFixedContactProof.Purpose.View,0,revision)||
            !TryContext(caller,out var player,out var actor,out _)||player.Revision!=revision)return null;
        return Project(player,actor,npc,proof);
    }
    internal StarterStoryReply EquipFixedContact(StarterStoryCaller caller,long instance,int generation,bool equip,long revision,string requestId,StarterStoryFixedContactProof proof)
    {
        if(!proof.Enter(caller,equip?StarterStoryFixedContactProof.Purpose.Equip:StarterStoryFixedContactProof.Purpose.Unequip,0,revision))return Rejected("fixed_task_contact_stale");
        return Execute(caller,revision,(p,a)=>{
            if(mobileTaskFlow is null||!proof.OwnerCurrent(p,mobileTaskFlow.Identity))return "fixed_task_contact_stale";
            try{_=MobileTaskEquipmentPolicy.Prepare(mobileTaskFlow,p,a.Level,instance,generation,equip,time.GetUtcNow().ToUnixTimeMilliseconds(),requestId);return "";}
            catch(Exception ex)when(ex is InvalidDataException or InvalidOperationException or OverflowException){return ex.Message;}
        },(next,p,a,effects)=>{
            var r=MobileTaskEquipmentPolicy.Prepare(mobileTaskFlow!,p,a.Level,instance,generation,equip,time.GetUtcNow().ToUnixTimeMilliseconds(),requestId);
            MobileTaskEquipmentPolicy.Apply(p,r);effects.Add(new("task-equipment-location",0,r.Equip?r.BagCell:r.EquipmentSlot,r.Equip?r.EquipmentSlot:r.BagCell,r.DefinitionIdentity));
        });
    }
    internal StarterStoryReply ExecuteFixedContact(StarterStoryCaller caller,string npc,int task,long revision,
        bool finish,StarterStoryFixedContactProof proof)
    {
        if(!proof.Enter(caller,finish?StarterStoryFixedContactProof.Purpose.Finish:StarterStoryFixedContactProof.Purpose.Accept,task,revision))
            return Rejected("fixed_task_contact_stale");
        if(!IsMobileV2(caller))return Rejected("mobile_task_v2_disabled");
        return ExecuteMobileV2(caller,npc,task,revision,finish,proof);
    }
}
