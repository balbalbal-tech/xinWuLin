using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.UI;
using Jianxia2.MobileWorldProtocol;
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
MobileEquipmentState NewState()
{
    uint[] types=[1001,1010,2249,2171,2177,7595];
    var body=new HeroCreateBody{Hero=new(){Inventory=new(){BagCapacity=64,
        Bag=types.Select((type,i)=>new ItemInSlot{Slot=(uint)i,Item=new(){Guid=(uint)(i+1),SerialNumber=(uint)(i+1),TypeId=type,Owner=77,Creator=77,Count=1}}).ToList()}}};
    return new(ObjGuid.Create(77,11),body);
}
void Complete(MobileEquipmentState state,bool equip,uint source,uint target)
{state.ApplySwap(new(equip?1:0,source,equip?0:1,target));state.Acknowledge(new(equip?(ushort)99:(ushort)101,[]));state.CheckVisible(state.Equipment);}
var view=new MobileEquipmentFeedback();var state=NewState();var knife=state.Items.Single(x=>x.TypeId==1001);
Check(view.Observe(state) is null,"initial inventory does not fabricate an operation completion");
Check(view.Dispatched(state,knife,false)==MobileEquipmentFeedback.NotSubmitted&&!state.Busy,"local unsent request is visible and does not mutate busy");
Check(state.Begin(knife).Opcode==98&&view.Dispatched(state,knife,true) is null,"record actual equip begin without premature success");
Check(view.Observe(state) is null,"waiting remains silent without repeated notices");
state.ApplySwap(new(1,0,0,10));Check(view.Observe(state) is null&&state.Busy,"106 inventory update alone is not completion");
bool rejected=false;try{state.CheckVisible(state.Equipment);}catch(InvalidDataException){rejected=true;}
Check(rejected&&state.Busy&&view.Observe(state) is null,"original417-before-ACK gate retained");
state.Acknowledge(new(99,[]));Check(view.Observe(state) is null&&state.Busy,"99 ACK alone is not completion");
state.CheckVisible(state.Equipment);Check(view.Observe(state)=="服务器已确认装备：戒刀（武器位）。","99 plus validated417 and exact instance location confirms equip");
Check(Enumerable.Range(0,100).All(_=>view.Observe(state) is null),"confirmed operation never repeats across100 observations");
knife=state.Items.Single(x=>x.TypeId==1001);Check(state.Begin(knife).Opcode==100&&view.Dispatched(state,knife,true) is null,"actual unequip direction captured");
Check(view.Dispatched(state,knife,false)==MobileEquipmentFeedback.NotSubmitted,"later unsent action cannot erase outstanding confirmation");
Complete(state,false,10,0);Check(view.Observe(state)=="服务器已确认卸下：戒刀，位于背包第1格。","101 plus417 names actual destination bag cell");
var armor=state.Items.Single(x=>x.TypeId==7595);state.Begin(armor);view.Dispatched(state,armor,true);Complete(state,true,5,2);
Check(view.Observe(state)=="服务器已确认装备：蓝鲸皮甲（护甲位）。","same observer uses admitted armor slot without weapon guess");
var retired=NewState();var a=retired.Items[0];retired.Begin(a);view.Dispatched(retired,a,true);retired.Retire();
Check(view.Observe(retired) is null&&!retired.Active,"retirement clearing Busy never announces success");
var old=NewState();a=old.Items[0];old.Begin(a);view.Dispatched(old,a,true);
Check(view.Observe(NewState()) is null,"new owner with same hero and GUID clears old presentation intent");
Complete(old,true,0,10);Check(view.Observe(old) is null,"late prior-owner completion cannot revive old notice");
var mismatch=NewState();a=mismatch.Items[0];mismatch.Begin(a);view.Dispatched(mismatch,a,true);Complete(mismatch,true,1,10);
Check(view.Observe(mismatch)==MobileEquipmentFeedback.Unconfirmed,"ACK plus417 for a different actual GUID cannot claim requested success");
Check(view.Observe(mismatch) is null,"unconfirmed result is displayed once without claiming rollback");
var closed=NewState();a=closed.Items[0];closed.Begin(a);view.Dispatched(closed,a,true);view.Reset();Complete(closed,true,0,10);
Check(view.Observe(closed) is null,"closing presentation clears only observer and does not release original network fence");
Console.WriteLine($"FINALPASS {checks} production equipment-state observer checks; synthetic direct106/99/101/417 transitions, no Host/TCP/visual claim");
