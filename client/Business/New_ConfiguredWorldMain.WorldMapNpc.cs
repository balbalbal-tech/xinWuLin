using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private NewConfiguredNpcApproachOwner? worldMapNpcOwner;
 private NewConfiguredEntityState[] worldMapNpcRoster=[];
 private void ConfigureWorldMapNpcEntry()
 {
  worldMap.OpenChanged+=open=>
  {
   worldMapNpcOwner=open&&NpcApproachAdmitted?CurrentNpcApproachOwner():null;
   worldMapNpcRoster=worldMapNpcOwner is not null?roster.ToArray():[];
  };
  worldMap.NpcWalkRequested+=SelectWorldMapNpc;
 }
 private void SelectWorldMapNpc(WorldMapNpcWalkSelection selection)
 {
  if(!worldMap.CurrentNpcRequest(selection))return;
  var target=NewWorldMapNpcAdmission.Resolve(selection,position,worldMapNpcRoster,roster,
   worldMapNpcOwner is not null&&worldMapNpcOwner==CurrentNpcApproachOwner(),NpcApproachAdmitted);
  if(target is null){status.Text="NPC列表范围已失效；请关闭后重开地图重新核验。";return;}
  if(DefaultGenericMutationUnknown||commandRevision is not null||queuedMove is not null||travelSent)
  {status.Text="等待当前请求确认后再选择NPC；不会重发未知任务操作。";return;}
  // Actual death/connection/map transitions already close worldMap and retire its
  // generation. This uses the existing single approach intent and normal Move.
  worldMap.Close();CancelClickAttack();RequestNpcInteraction(target.Entity.EntityId);
 }
}
