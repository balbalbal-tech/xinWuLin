using Jianxia2.Shared;
namespace Jianxia2.Server;
public sealed partial class GameServer
{
    private List<NpcState> UnityZoneNpcs()=>_nativeNpcs.Values.Where(n=>n.MapId==ZoneRules.MapId).OrderBy(n=>n.Id).ToList();
    private NpcState? UnityNpcInRange(CharacterRecord c,uint id,out string error)
    {
        if(c.Hp<=0){error="dead";return null;}
        if(!_nativeNpcs.TryGetValue(id,out var npc)){error="npc_missing";return null;}
        if(npc.MapId!=c.MapId){error="npc_wrong_map";return null;}
        if(Vec3.Distance(c.Position,npc.Position)>npc.InteractionRadius){error="out_of_range";return null;}
        error="";return npc;
    }
    private void InteractUnityNpc(Peer peer,RuntimePlayer player,InteractRequest request)
    {
        var npc=UnityNpcInRange(player.Record,request.NpcId,out string error);
        if(npc==null){Reply(peer,Op.Interact,false,error,request.RequestId);return;}
        SendUnityDialogue(peer,player,npc,request.RequestId);
    }
}
