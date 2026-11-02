using Godot;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private NewGenericTalk1204Client genericTalk=null!;
 private NewGenericTalk1204BindingInput? genericTalkBinding;
 private bool GenericTalkOpen=>defaultGuide1206View?.IsOpen==true||defaultGenericView?.IsOpen==true||defaultKillView?.IsOpen==true||genericTalk?.IsOpen==true||talkFamilyView?.IsOpen==true||killTaskView?.IsOpen==true;
 private NewGenericTalk1204ClientContext? GenericTalkContext=>options?.GenericTalkEnabled==true&&connection.Connected&&combatJoined&&guideServerGeneration>0&&ready&&!travelSent&&position is not null?new(generation,guideServerGeneration,position):null;
 private bool GenericTalkAllowed()=>GenericTalkContext is not null&&PlayerHealthAllowsAction&&commandRevision is null&&queuedMove is null&&!worldMap.IsOpen&&!npcView.IsOpen&&npcClient.Pending is null&&!questClient.IsOpen&&!quest1202.IsOpen&&!guide1203.IsOpen&&!manualLevel.IsOpen;
 private void CreateGenericTalk1204(CanvasLayer canvas)
 {genericTalk=new();canvas.AddChild(genericTalk);genericTalk.Configure(r=>GuardBusinessSend(()=>connection.SendAsync(NewGenericTalk1204Protocol.Request,r)),()=>GenericTalkContext,id=>roster.SingleOrDefault(x=>x.Entity.EntityId==id&&x.Entity.IsNpc),GenericTalkAllowed,message=>status.Text=message);}
 private void BindGenericTalk1204(NewGenericTalk1204BindingInput? binding){genericTalkBinding=binding;genericTalk.Bind(binding);}
 private void AdmitGenericTalk1204Join(NewConfiguredWorldJoinResult join)
 {if(options?.KillTaskEnabled==true){AdmitKillTaskJoin(join);return;}if(options?.TalkFamilyEnabled==true){AdmitTalkFamilyJoin(join);return;}if((join.GenericTalkMode??"")!=(options?.GenericTalkEnabled==true?NewGenericTalk1204Protocol.Mode:"")||(join.GenericTalkBindingIdentity??"")!=(genericTalkBinding?.Identity??""))throw new InvalidDataException("generic1204_join_source_binding");}
}
