using Jianxia2.Shared;
namespace Jianxia2.Server;
public sealed partial class GameServer
{
    private List<NpcState> UnityZoneNpcs()=>_nativeNpcs.Values.Where(n=>n.MapId==ZoneRules.MapId).OrderBy(n=>n.Id).ToList();
    private NpcState? UnityNpcInRange(CharacterRecord c,uint id,out string error)
    {
        if(!_nativeNpcs.TryGetValue(id,out var npc)){error="npc_missing";return null;}
        if(npc.MapId!=c.MapId){error="npc_wrong_map";return null;}
        if(Vec3.Distance(c.Position,npc.Position)>npc.InteractionRadius){error="out_of_range";return null;}
        error="";return npc;
    }
    private void InteractUnityNpc(Peer peer,RuntimePlayer player,InteractRequest request)
    {
        var npc=UnityNpcInRange(player.Record,request.NpcId,out string error);
        if(npc==null){Reply(peer,Op.Interact,false,error,request.RequestId);return;}
        Send(peer,Op.NpcDialogue,new NpcDialogue{NpcId=npc.Id,Title=npc.Name,Text=npc.Functions.Count>0?"原始 NPC 服务记录已恢复；对应服务端功能尚未接入。":"原始 NPC 已恢复；任务服务正在接入。",RequestId=request.RequestId,Quest=new(){Id="",Name="",Required=0,RewardGold=0}});
    }
}
