using Jianxia2.Shared;
namespace Jianxia2.Server;
public sealed partial class GameServer
{
    private SkillState SkillInfo(CharacterRecord c,SkillRule s)
    {
        int rank=SkillRank(c,s.Id),cost=(rank+1)*_economy.SkillGoldPerRank,required=2*(rank+1)-1;
        return new(){Id=s.Id,Name=s.Name,MpCost=s.MpCost,Range=s.Range,CastTimeMs=s.CastTimeMs,InterruptOnMove=s.InterruptOnMove,InterruptOnDamage=s.InterruptOnDamage,ReadyAtUnixMs=c.Cooldowns.GetValueOrDefault(s.Id),Rank=rank,UpgradeGoldCost=rank<_economy.MaxSkillRank?cost:0,RequiredLevelForNextRank=rank<_economy.MaxSkillRank?required:0,CanUpgrade=rank<_economy.MaxSkillRank&&c.Level>=required&&c.Gold>=cost};
    }
    private void AwardExperience(CharacterRecord c,int experience)
    {
        c.Experience=checked(c.Experience+experience);
        while(c.Level<100&&c.Experience>=c.Level*30){c.Experience-=c.Level*30;c.Level++;c.Hp=MaxHp(c);c.Mp=MaxMp(c);}
    }
    private QuestState HuntQuest(CharacterRecord c,uint mapId)
    {
        var map=_worldZones[mapId].Summary;string id="hunt:"+mapId;var state=c.Quests.GetValueOrDefault(id)??new();int level=map.RecommendedLevel;
        return new(){Id=id,Name=map.Name+"·清剿委托",Description="击败本地图的游匪与精英，完成后领取一次性侠义奖励。",MapId=mapId,RequiredLevel=1,Accepted=state.Accepted,Progress=state.Progress,Claimed=state.Claimed,Required=4+level/5,RewardGold=40+level*10,RewardExperience=30+level*15};
    }
    private List<QuestState> VisibleQuests(CharacterRecord c)
    {
        // Persistent history spans all maps; only the current local commission and
        // training quest are sent every tick, preventing an ever-growing state frame.
        var quests=new List<QuestState>{QuestInfo(c)};if(_worldZones.ContainsKey(c.MapId))quests.Add(HuntQuest(c,c.MapId));return quests;
    }
    private void HuntQuestCommand(Peer peer,RuntimePlayer player,QuestRequest request)
    {
        var c=player.Record;
        if(request.QuestId==null||!request.QuestId.StartsWith("hunt:",StringComparison.Ordinal)||!uint.TryParse(request.QuestId.AsSpan(5),out uint mapId)||!_worldZones.ContainsKey(mapId))
        {Reply(peer,Op.Quest,false,"unknown_quest",request.RequestId);return;}
        if(mapId!=c.MapId){Reply(peer,Op.Quest,false,"wrong_map",request.RequestId);return;}
        if(c.Hp<=0){Reply(peer,Op.Quest,false,"dead",request.RequestId);return;}
        var quest=HuntQuest(c,mapId);var progress=c.Quests.GetValueOrDefault(quest.Id)??new QuestProgressRecord();
        if(request.Action=="accept")
        {
            if(progress.Accepted||progress.Claimed){Reply(peer,Op.Quest,false,"quest_already_accepted",request.RequestId);return;}progress.Accepted=true;c.Quests[quest.Id]=progress;
        }
        else if(request.Action=="claim")
        {
            if(!progress.Accepted||progress.Claimed||progress.Progress<quest.Required){Reply(peer,Op.Quest,false,"quest_not_ready",request.RequestId);return;}
            int gold=checked(c.Gold+quest.RewardGold);progress.Claimed=true;c.Gold=gold;AwardExperience(c,quest.RewardExperience);
        }
        else{Reply(peer,Op.Quest,false,"unknown_quest_action",request.RequestId);return;}
        SavePersistentState();Reply(peer,Op.Quest,true,"",request.RequestId);SendSnapshot(peer);
    }
    private void RecordMonsterKill(CharacterRecord c,RuntimeMonster target)
    {
        if(_contextZone.Dungeon is { } run)
        {
            foreach(var member in _players.Values.Where(p=>InCurrentZone(p)&&p.Record.Hp>0&&run.Members.Contains(p.Record.Id)))
            {
                var record=member.Record;if(record.QuestAccepted&&!record.QuestClaimed)record.QuestProgress=Math.Min(Rules.QuestKills,record.QuestProgress+1);AwardExperience(record,target.Experience);
            }
            return;
        }
        if(c.QuestAccepted&&!c.QuestClaimed)c.QuestProgress=Math.Min(Rules.QuestKills,c.QuestProgress+1);
        string questId="hunt:"+c.MapId;
        if(_contextZone.Id.StartsWith("world:",StringComparison.Ordinal)&&c.Quests.TryGetValue(questId,out var quest)&&quest.Accepted&&!quest.Claimed)quest.Progress=Math.Min(HuntQuest(c,c.MapId).Required,quest.Progress+1);
        AwardExperience(c,target.Experience);
    }
}
