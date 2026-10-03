using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Server;

public sealed partial class GameServer
{
    private readonly Dictionary<uint,JsonElement> _nativeQuests=[];
    private bool _nativeStorageWarning;
    private void SavePeriodicState()
    {
        try{SavePersistentState();_nativeStorageWarning=false;}
        catch(Exception ex)when(_options.UnityRuntime&&(ex is IOException or UnauthorizedAccessException))
        {
            // A failed native command is rolled back independently. Keep the transport and
            // simulation alive so storage can recover and the player can retry the command.
            if(!_nativeStorageWarning)Console.Error.WriteLine("Native periodic save unavailable; durable commands will fail until storage recovers.");
            _nativeStorageWarning=true;
        }
    }
    private sealed record UnityTalkChallenge(uint QuestId,uint NpcId,string Token,long ExpiresAt);
    private void LoadUnityQuests()
    {
        foreach(var row in ReadUnityData("unity_quests.json").GetProperty("quests").EnumerateArray())
        {
            var native=row.GetProperty("native");uint id=U(native,"questTypeID");
            if(id is not (1201 or 1202 or 1203)||native.GetProperty("questConditions").GetArrayLength()!=1||!_nativeQuests.TryAdd(id,row))throw new InvalidDataException("native_quest_scope_invalid");
            foreach(string actor in new[]{"questPublisher","questVerifier"})
            {
                var key=native.GetProperty(actor);
                if(U(key,"objType")!=2||!_nativeNpcs.ContainsKey(U(key,"objID")))throw new InvalidDataException("native_quest_npc_unresolved");
            }
        }
        if(_nativeQuests.Count!=3)throw new InvalidDataException("native_quest_scope_invalid");
    }
    private static string UnityQuestKey(uint id)=>"unity:"+id;
    private QuestProgressRecord UnityQuestProgress(CharacterRecord c,uint id)=>c.Quests.GetValueOrDefault(UnityQuestKey(id))??new();
    private static int ConditionRequired(JsonElement condition)=>checked((int)condition.GetProperty("conditionNum").GetUInt64());
    private string ConditionBlock(JsonElement condition)=>U(condition,"conditionType") switch{1=>"",2=>_options.UnityCombat?"":"native_combat_host_unavailable",8=>"native_condition_8_unresolved",_=>"native_condition_unresolved"};
    private string UnityQuestRequirements(CharacterRecord c,JsonElement native)
    {
        if(c.NativeRoleId!=1011)return "native_role_not_enabled";
        uint career=U(_nativeRole.GetProperty("native"),"genreId"),mask=U(native,"questReqCareer");
        // Native bit-mask convention: Item.IsPassUseLimit + Utils.BIT_ISSET; only role1011 is enabled.
        if(mask!=0&&(career>=32||(mask&(1u<<(int)career))==0))return "quest_career_required";
        uint min=U(native,"questReqMinLv"),max=U(native,"questReqMaxLv");
        if(c.Level<min||(max>0&&c.Level>max))return "level_required";
        foreach(uint prior in UInts(native,"questReqQuests"))if(!UnityQuestProgress(c,prior).Claimed)return "quest_prerequisite_required";
        return "";
    }
    private static long UnityQuestReward(JsonElement native)
    {
        foreach(string key in new[]{"questRewardItems","questInitCheques","questInitItems","questReqCheques","questReqItems"})
            if(native.GetProperty(key).ValueKind==JsonValueKind.Array&&native.GetProperty(key).GetArrayLength()>0)throw new InvalidDataException("native_reward_or_requirement_host_unavailable");
        foreach(string key in new[]{"questReqExtra","questInitExtra","questRewardExtra","questSubmitTest","questSubmitRevise","questWatchPlay"})
            if(native.GetProperty(key).GetProperty("scriptIDs").ValueKind==JsonValueKind.Array&&native.GetProperty(key).GetProperty("scriptIDs").GetArrayLength()>0)throw new InvalidDataException("native_script_host_unavailable");
        foreach(var script in native.GetProperty("questScripts").EnumerateArray())
            if(script.GetProperty("scriptIDs").ValueKind==JsonValueKind.Array&&script.GetProperty("scriptIDs").GetArrayLength()>0)throw new InvalidDataException("native_script_host_unavailable");
        long reward=0;
        foreach(var cheque in native.GetProperty("questRewardCheques").EnumerateArray())
        {
            if(U(cheque,"chequeType")!=1||cheque.GetProperty("isExtra").GetBoolean()||cheque.GetProperty("chance").GetDouble()!=0)throw new InvalidDataException("native_cheque_reward_unresolved");
            long amount=cheque.GetProperty("chequeValue").GetInt64();if(amount<0)throw new InvalidDataException("native_cheque_reward_invalid");reward=checked(reward+amount);
        }
        return reward;
    }
    private QuestState UnityQuestInfo(CharacterRecord c,uint id)
    {
        var row=_nativeQuests[id];var n=row.GetProperty("native");var condition=n.GetProperty("questConditions")[0];var progress=UnityQuestProgress(c,id);
        uint publisher=U(n.GetProperty("questPublisher"),"objID"),verifier=U(n.GetProperty("questVerifier"),"objID");int required=ConditionRequired(condition);
        string block=ConditionBlock(condition),requirements=UnityQuestRequirements(c,n);
        if(block.Length==0)block=requirements;
        bool ready=progress.Accepted&&!progress.Claimed&&progress.Progress>=required&&block.Length==0;
        return new(){Id=id.ToString(System.Globalization.CultureInfo.InvariantCulture),NativeQuestId=id,Name=S(row,"name"),MapId=_nativeNpcs[publisher].MapId,RequiredLevel=(int)U(n,"questReqMinLv"),Accepted=progress.Accepted,Claimed=progress.Claimed,Progress=progress.Progress,Required=required,RewardGold=0,RewardExperience=checked((int)UnityQuestReward(n)),
            PublisherNpcId=publisher,VerifierNpcId=verifier,PublisherName=_nativeNpcs[publisher].Name,VerifierName=_nativeNpcs[verifier].Name,
            Status=progress.Claimed?"claimed":block.Length>0?"blocked":ready?"ready":progress.Accepted?"active":"available",BlockedReason=progress.Claimed?"":block,
            CanAccept=!progress.Accepted&&!progress.Claimed&&requirements.Length==0&&U(condition,"conditionType") is 1 or 2&&UnityNpcInRange(c,publisher,out _)!=null,
            CanClaim=ready&&UnityNpcInRange(c,verifier,out _)!=null,
            Conditions=[new(){Type=U(condition,"conditionType"),TargetIds=UInts(condition,"conditionIds"),Required=required,Progress=progress.Progress,Supported=U(condition,"conditionType")==1||(_options.UnityCombat&&U(condition,"conditionType")==2)}]};
    }
    private List<QuestState> UnityVisibleQuests(CharacterRecord c)=>_nativeQuests.Keys.OrderBy(id=>id).Select(id=>UnityQuestInfo(c,id)).ToList();
    private void SendUnityDialogue(Peer peer,RuntimePlayer player,NpcState npc,string requestId)
    {
        var c=player.Record;var quests=UnityVisibleQuests(c).Where(q=>q.PublisherNpcId==npc.Id||q.VerifierNpcId==npc.Id).ToList();
        List<NativeDialogueLine> lines=[];string token="";uint talk=0;player.NativeTalk=null;
        foreach(var row in _nativeQuests.Values.OrderBy(q=>U(q.GetProperty("native"),"questTypeID")))
        {
            var native=row.GetProperty("native");uint id=U(native,"questTypeID");var progress=UnityQuestProgress(c,id);var condition=native.GetProperty("questConditions")[0];
            if(progress.Accepted&&!progress.Claimed&&progress.Progress<ConditionRequired(condition)&&U(condition,"conditionType")==1&&UInts(condition,"conditionIds").Contains(npc.SourceEntryId)&&UnityQuestRequirements(c,native).Length==0)
            {
                var args=UInts(condition,"conditionArgs");if(args.Count<2)throw new InvalidDataException("native_talk_dialogue_missing");
                lines=UnityDialogueLines(row,args[1]);
                if(lines.Count==0)throw new InvalidDataException("native_talk_dialogue_missing");
                token=Convert.ToHexString(RandomNumberGenerator.GetBytes(16));talk=id;player.NativeTalk=new(id,npc.Id,token,Now+120000);break;
            }
        }
        if(lines.Count==0)
        {
            var candidate=quests.FirstOrDefault(q=>!q.Claimed&&q.PublisherNpcId==npc.Id&&UnityQuestRequirements(c,_nativeQuests[q.NativeQuestId].GetProperty("native")).Length==0);
            if(candidate!=null)
            {
                var row=_nativeQuests[candidate.NativeQuestId];var before=UInts(row.GetProperty("native"),"questBeforeDialogues");if(before.Count>0&&before[0]!=0)lines=UnityDialogueLines(row,before[0]);
            }
        }
        Send(peer,Op.NpcDialogue,new NpcDialogue{NpcId=npc.Id,Title=npc.Name,Lines=lines,Text=lines.Count>0?string.Join("\n",lines.Select(x=>x.Text)):npc.Functions.Count>0?"原始 NPC 服务记录已恢复；对应服务端功能尚未接入。":"原始 NPC 已恢复。",Quests=quests,Quest=quests.FirstOrDefault()??new(){Id="",Name="",Required=0,RewardGold=0},TalkQuestId=talk,DialogueToken=token,RequestId=requestId});
    }
    private static List<NativeDialogueLine> UnityDialogueLines(JsonElement row,uint group)=>row.GetProperty("dialogues").EnumerateArray().Where(d=>U(d.GetProperty("native"),"groupId")==group).OrderBy(d=>U(d.GetProperty("native"),"dialogueId")).Select(d=>new NativeDialogueLine{Id=U(d.GetProperty("native"),"dialogueId"),GroupId=group,Text=S(d.GetProperty("text"),"stringCN")}).ToList();
    private void UnityQuest(Peer peer,RuntimePlayer player,QuestRequest request)
    {
        var c=player.Record;
        if(!uint.TryParse(request.QuestId,out uint id)||!_nativeQuests.TryGetValue(id,out var row)){Reply(peer,Op.Quest,false,"unknown_quest",request.RequestId);return;}
        if(request.Action is not ("accept" or "talk" or "claim")){Reply(peer,Op.Quest,false,"unknown_quest_action",request.RequestId);return;}
        var native=row.GetProperty("native");var condition=native.GetProperty("questConditions")[0];string block=ConditionBlock(condition);
        if(U(condition,"conditionType") is not (1 or 2)){Reply(peer,Op.Quest,false,block,request.RequestId);return;}
        string requirement=UnityQuestRequirements(c,native);if(requirement.Length>0){Reply(peer,Op.Quest,false,requirement,request.RequestId);return;}
        var npc=UnityNpcInRange(c,request.NpcId,out string npcError);if(npc==null){Reply(peer,Op.Quest,false,npcError,request.RequestId);return;}
        var previous=UnityQuestProgress(c,id);var next=new QuestProgressRecord{Accepted=previous.Accepted,Progress=previous.Progress,Claimed=previous.Claimed};long nextExperience=c.NativeExperience;
        if(request.Action=="accept")
        {
            if(request.NpcId!=U(native.GetProperty("questPublisher"),"objID")){Reply(peer,Op.Quest,false,"wrong_quest_publisher",request.RequestId);return;}
            if(next.Accepted||next.Claimed){Reply(peer,Op.Quest,false,"quest_already_accepted",request.RequestId);return;}
            next.Accepted=true;
        }
        else if(request.Action=="talk")
        {
            if(U(condition,"conditionType")!=1){Reply(peer,Op.Quest,false,"native_combat_host_unavailable",request.RequestId);return;}
            if(!next.Accepted||next.Claimed){Reply(peer,Op.Quest,false,"quest_not_active",request.RequestId);return;}
            if(!UInts(condition,"conditionIds").Contains(npc.SourceEntryId)){Reply(peer,Op.Quest,false,"wrong_quest_talk_target",request.RequestId);return;}
            var challenge=player.NativeTalk;
            if(challenge==null||challenge.QuestId!=id||challenge.NpcId!=request.NpcId||challenge.ExpiresAt<Now||request.DialogueToken!=challenge.Token){Reply(peer,Op.Quest,false,"invalid_dialogue_token",request.RequestId);return;}
            next.Progress=ConditionRequired(condition);
        }
        else
        {
            if(request.NpcId!=U(native.GetProperty("questVerifier"),"objID")){Reply(peer,Op.Quest,false,"wrong_quest_verifier",request.RequestId);return;}
            if(next.Claimed){Reply(peer,Op.Quest,false,"quest_already_claimed",request.RequestId);return;}
            if(block.Length>0){Reply(peer,Op.Quest,false,block,request.RequestId);return;}
            if(!next.Accepted||next.Progress<ConditionRequired(condition)){Reply(peer,Op.Quest,false,"quest_not_ready",request.RequestId);return;}
            try{nextExperience=checked(c.NativeExperience+UnityQuestReward(native));}
            catch(OverflowException){Reply(peer,Op.Quest,false,"native_experience_overflow",request.RequestId);return;}
            next.Claimed=true;
        }
        string key=UnityQuestKey(id);bool existed=c.Quests.ContainsKey(key);long oldExperience=c.NativeExperience;
        c.Quests[key]=next;c.NativeExperience=nextExperience;
        try{SavePersistentState();}
        catch(Exception ex)when(ex is IOException or UnauthorizedAccessException)
        {
            if(existed)c.Quests[key]=previous;else c.Quests.Remove(key);c.NativeExperience=oldExperience;
            Reply(peer,Op.Quest,false,"storage_failed",request.RequestId);return;
        }
        if(request.Action=="talk")player.NativeTalk=null;
        Reply(peer,Op.Quest,true,"",request.RequestId);SendSnapshot(peer);
    }
}
