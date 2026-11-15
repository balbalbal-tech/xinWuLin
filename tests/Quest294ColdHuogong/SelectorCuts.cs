using System; using System.Linq; using Jianxia2.Shared;
internal static class SelectorCuts {
// Only admission-prefix evaluation, not full BusinessMain or sending.
static void RetireQuest294NpcRead(){}
internal static bool Before(string key,OrdinaryQuest294State? _quest294State,uint _selected,int generation,AdventureWorldState? _adventureWorld){
var _cachedBusinessState=new {Generation=generation};
        if(key is not (FactionTravelAssets.XuanmingKey or FactionTravelAssets.HuogongKey))
        {RetireQuest294NpcRead();return false;}
        if(_quest294State is not {Saved:true,Identity:not null} saved||saved.CharacterId!=_selected||saved.Generation!=_cachedBusinessState?.Generation)return false;
        // Presence-only/disabled projection follows the original path unchanged.
        if(_adventureWorld?.Npcs.SingleOrDefault(n=>n.Key==key) is not {InteractionImplemented:true} npc)return false;
return true;
}
internal static bool After(string key,OrdinaryQuest294State? _quest294State,uint _selected,int generation,AdventureWorldState? _adventureWorld){
var _cachedBusinessState=new {Generation=generation};
        if(key is not (FactionTravelAssets.XuanmingKey or FactionTravelAssets.HuogongKey))
        {RetireQuest294NpcRead();return false;}
        bool knownState=_quest294State is {Saved:true,Identity:not null} saved&&saved.CharacterId==_selected&&saved.Generation==_cachedBusinessState?.Generation;
        // A real advertised Huogong contact can explicitly reopen its read-only
        // continuation after reconnect. Do not steal Xuanming's earlier293 route.
        if(!knownState&&key!=FactionTravelAssets.HuogongKey)return false;
        // Presence-only/disabled projection follows the original path unchanged.
        if(_adventureWorld?.Npcs.SingleOrDefault(n=>n.Key==key) is not {InteractionImplemented:true} npc)return false;
return true;
}
}
internal static class FactionTravelAssets { public const string XuanmingKey="xuan-ming",HuogongKey="huo-gong-tou"; }
