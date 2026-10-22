namespace Jianxia2.BusinessHost.StarterStory;
internal sealed partial class StarterStoryService
{
    internal StarterStoryReply EquipMobileTask(StarterStoryCaller caller,long instance,int generation,bool equip,long revision,string requestId)=>
        Execute(caller,revision,(p,a)=>{
            try{if(mobileTaskFlow is null)return "task_equipment_disabled";_=MobileTaskEquipmentPolicy.Prepare(mobileTaskFlow,p,a.Level,instance,generation,equip,time.GetUtcNow().ToUnixTimeMilliseconds(),requestId);return "";}
            catch(Exception ex)when(ex is InvalidDataException or InvalidOperationException or OverflowException){return ex.Message;}
        },(next,p,a,effects)=>{
            var r=MobileTaskEquipmentPolicy.Prepare(mobileTaskFlow!,p,a.Level,instance,generation,equip,time.GetUtcNow().ToUnixTimeMilliseconds(),requestId);
            MobileTaskEquipmentPolicy.Apply(p,r);effects.Add(new("task-equipment-location",0,r.Equip?r.BagCell:r.EquipmentSlot,r.Equip?r.EquipmentSlot:r.BagCell,r.DefinitionIdentity));
        });
}
