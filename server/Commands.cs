using System.Security.Cryptography;
using System.Text;
using Jianxia2.Shared;
namespace Jianxia2.Server;
public sealed partial class GameServer
{
    private void Authenticate(Peer peer,AuthRequest request,bool register,long now)
    {
        if(now-peer.AuthWindow>60000){peer.AuthWindow=now;peer.AuthAttempts=0;}
        if(++peer.AuthAttempts>10){Send(peer,Op.AuthResult,new AuthResult{Configuration=_options.UnityRuntime?_runtimeConfiguration:null,RuntimeMode=_options.UnityRuntime?"unity-source":"demo-fixture",Error="auth_rate_limited",RequestId=request.RequestId});return;}
        string username=(request.Username??"").Trim().ToLowerInvariant();string password=request.Password??"";
        if(username.Length is <3 or >32||username.Any(c=>!char.IsAsciiLetterOrDigit(c)&&c!='_'&&c!='-'&&c!='.')||password.Length is <8 or >128)
        {Send(peer,Op.AuthResult,new AuthResult{Configuration=_options.UnityRuntime?_runtimeConfiguration:null,RuntimeMode=_options.UnityRuntime?"unity-source":"demo-fixture",Error="invalid_credentials_format",RequestId=request.RequestId});return;}
        bool exists=_store.State.Accounts.TryGetValue(username,out var account);
        if(register)
        {
            if(exists){Send(peer,Op.AuthResult,new AuthResult{Configuration=_options.UnityRuntime?_runtimeConfiguration:null,RuntimeMode=_options.UnityRuntime?"unity-source":"demo-fixture",Error="account_exists",RequestId=request.RequestId});return;}
            if(_store.State.Accounts.Count>=1000){Send(peer,Op.AuthResult,new AuthResult{Configuration=_options.UnityRuntime?_runtimeConfiguration:null,RuntimeMode=_options.UnityRuntime?"unity-source":"demo-fixture",Error="account_limit",RequestId=request.RequestId});return;}
            account=StateStore.CreateAccount(username,password);_store.State.Accounts.Add(username,account);SavePersistentState();
        }
        else if(!exists||!StateStore.Verify(account!,password))
        {Send(peer,Op.AuthResult,new AuthResult{Configuration=_options.UnityRuntime?_runtimeConfiguration:null,RuntimeMode=_options.UnityRuntime?"unity-source":"demo-fixture",Error="invalid_credentials",RequestId=request.RequestId});return;}
        RemovePlayer(peer);peer.Replies.Clear();peer.Account=username;
        string token=Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));string tokenHash=HashToken(token);
        if(peer.TokenHash!=null)_tickets.Remove(peer.TokenHash);
        _tickets[tokenHash]=new(username,now+2*60*60*1000);peer.TokenHash=tokenHash;
        Send(peer,Op.AuthResult,new AuthResult{Configuration=_options.UnityRuntime?_runtimeConfiguration:null,RuntimeMode=_options.UnityRuntime?"unity-source":"demo-fixture",Success=true,Username=username,Token=token,Characters=Characters(username),ArchivedCharacters=Characters(username,true),RequestId=request.RequestId});
    }
    private void Resume(Peer peer,ResumeRequest request,long now)
    {
        if(request.Token is not {Length:>=20 and <=128}){Send(peer,Op.AuthResult,new AuthResult{Configuration=_options.UnityRuntime?_runtimeConfiguration:null,RuntimeMode=_options.UnityRuntime?"unity-source":"demo-fixture",Error="invalid_session",RequestId=request.RequestId});return;}
        string hash=HashToken(request.Token);
        if(!_tickets.TryGetValue(hash,out var ticket)||ticket.ExpiresAt<=now){_tickets.Remove(hash);Send(peer,Op.AuthResult,new AuthResult{Configuration=_options.UnityRuntime?_runtimeConfiguration:null,RuntimeMode=_options.UnityRuntime?"unity-source":"demo-fixture",Error="invalid_session",RequestId=request.RequestId});return;}
        RemovePlayer(peer);peer.Replies.Clear();peer.Account=ticket.Account;peer.TokenHash=hash;
        Send(peer,Op.AuthResult,new AuthResult{Configuration=_options.UnityRuntime?_runtimeConfiguration:null,RuntimeMode=_options.UnityRuntime?"unity-source":"demo-fixture",Success=true,Username=ticket.Account,Token=request.Token,Characters=Characters(ticket.Account),ArchivedCharacters=Characters(ticket.Account,true),RequestId=request.RequestId});
    }
    private static string HashToken(string token)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    private void Logout(Peer peer,string requestId)
    {
        RemovePlayer(peer);if(peer.TokenHash!=null)_tickets.Remove(peer.TokenHash);peer.TokenHash=null;peer.Account=null;peer.Replies.Clear();
        SavePersistentState();Reply(peer,Op.Logout,true,"",requestId);
    }
    private List<CharacterSummary> Characters(string account,bool archived=false)=>_store.State.Accounts[account].CharacterIds.Select(id=>_store.State.Characters[id]).Where(c=>c.Archived==archived).Select(c=>new CharacterSummary{Id=c.Id,Name=c.Name,Level=c.Level,AppearanceId=c.AppearanceId,MapId=c.MapId,Archetype=c.Archetype,Gender=c.Gender,Archived=c.Archived}).ToList();
    private void SendCharacters(Peer peer,string requestId)=>Send(peer,Op.CharacterListResult,new CharacterListResult{Characters=Characters(peer.Account!),ArchivedCharacters=Characters(peer.Account!,true),RequestId=requestId});
    private void CreateCharacter(Peer peer,CharacterCreateRequest request)
    {
        if(_options.UnityRuntime){CreateUnityCharacter(peer,request);return;}
        using var zoneScope=EnterZone(HomeZone);
        string name=(request.Name??"").Trim();
        if(name.Length is <2 or >20||name.Any(char.IsControl)||request.Archetype is not ("sword" or "blade" or "spirit")||request.Gender is not ("male" or "female"))
        {Reply(peer,Op.CharacterCreate,false,"invalid_character",request.RequestId);return;}
        bool appearance=request.Gender=="male"?request.AppearanceId is 1011 or 1012:request.AppearanceId is 2011 or 2012;
        if(!appearance){Reply(peer,Op.CharacterCreate,false,"invalid_appearance",request.RequestId);return;}
        var account=_store.State.Accounts[peer.Account!];
        if(account.CharacterIds.Count(id=>!_store.State.Characters[id].Archived)>=4){Reply(peer,Op.CharacterCreate,false,"character_limit",request.RequestId);return;}
        if(account.CharacterIds.Count>=100){Reply(peer,Op.CharacterCreate,false,"character_history_limit",request.RequestId);return;}
        if(_store.State.Characters.Values.Any(c=>c.Name.Equals(name,StringComparison.OrdinalIgnoreCase))){Reply(peer,Op.CharacterCreate,false,"name_taken",request.RequestId);return;}
        uint id=_store.State.NextCharacterId++;
        var c=new CharacterRecord{Id=id,Name=name,Account=peer.Account!,AppearanceId=request.AppearanceId,Archetype=request.Archetype,Gender=request.Gender,MapId=Rules.MapId,Position=SafeSpawn(ZoneRules.Spawn)};
        c.Hp=MaxHp(c);c.Mp=MaxMp(c);
        c.Inventory.Add(MakeItem("starter_sword",_store.State.NextItemId++) with{Equipped=true});
        c.Inventory.Add(MakeItem("iron_blade",_store.State.NextItemId++));
        c.Inventory.Add(MakeItem("healing_potion",_store.State.NextItemId++,5));
        _store.State.Characters.Add(id,c);account.CharacterIds.Add(id);SavePersistentState();SendCharacters(peer,request.RequestId);
    }
    private void SelectCharacter(Peer peer,CharacterSelectRequest request)
    {
        if(!_store.State.Characters.TryGetValue(request.CharacterId,out var record)||record.Account!=peer.Account)
        {Reply(peer,Op.CharacterSelect,false,"character_not_owned",request.RequestId);return;}
        if(record.Archived){Reply(peer,Op.CharacterSelect,false,"character_archived",request.RequestId);return;}
        if(!_players.ContainsKey(record.Id)&&_players.Count>=Rules.MaxPlayers){Reply(peer,Op.CharacterSelect,false,"world_full",request.RequestId);return;}
        RemovePlayer(peer);
        if(_options.UnityCombat)InitializeNativePlayerCombat(record);
        using var zoneScope=EnterZone(ZoneOf(record));
        record.MapId=ZoneRules.MapId;
        if(_players.TryGetValue(record.Id,out var previous)&&_peers.TryGetValue(previous.PeerId,out var previousPeer))
        {OnSocialDisconnect(previousPeer);previousPeer.CharacterId=null;Reply(previousPeer,Op.CharacterSelect,false,"session_replaced","");_players.Remove(record.Id);}
        record.Position=_options.UnityRuntime?ValidateUnityPosition(record.Position):SafeSpawn(record.Position);record.Hp=Math.Clamp(record.Hp,0,MaxHp(record));record.Mp=Math.Clamp(record.Mp,0,MaxMp(record));
        if(record.Hp<=0)record.Mounted=false;
        peer.CharacterId=record.Id;_players[record.Id]=new(){Record=record,Destination=record.Position,PeerId=peer.Id,NativeActionUntil=record.NativeActionUntil,LastAction=record.NativeLastAction,LastActionSequence=record.NativeLastActionSequence};
        Reply(peer,Op.CharacterSelect,true,"",request.RequestId);SendSnapshot(peer);SavePersistentState();
    }
    private void RemovePlayer(Peer peer)
    {
        OnSocialDisconnect(peer);
        if(peer.CharacterId is uint id&&_players.TryGetValue(id,out var player)&&player.PeerId==peer.Id){if(_options.UnityCombat)CancelNativePlayerCombat(id);_players.Remove(id);}
        peer.CharacterId=null;
    }
    private void Move(Peer peer,RuntimePlayer player,MoveRequest request)
    {
        if(player.Record.Hp<=0){Reply(peer,Op.Move,false,"dead",request.RequestId);return;}
        if(!ValidPoint(request.Target)){Reply(peer,Op.Move,false,"invalid_destination",request.RequestId);return;}
        if(_navigation!=null&&!_navigation.Contains(request.Target.X,request.Target.Z)){Reply(peer,Op.Move,false,"not_walkable",request.RequestId);return;}
        var target=request.Target with{Y=ZoneRules.Spawn.Y};
        var path=_navigation?.FindPath(player.Record.Position,target);
        if(_navigation!=null&&path==null){Reply(peer,Op.Move,false,"no_path",request.RequestId);return;}
        if(player.PendingDemoCast is { } pending)
        {
            var pendingRule=ZoneRules.Skills.FirstOrDefault(s=>s.Id==pending.SkillId);
            if(pendingRule is null||!pendingRule.InterruptOnMove){Reply(peer,Op.Move,false,"cast_in_progress",request.RequestId);return;}
            InterruptDemoCast(player,"cast_interrupted");
        }
        player.Destination=target;player.Waypoints=new Queue<Vec3>(path??[target]);Reply(peer,Op.Move,true,"",request.RequestId);
    }
    private void Cast(Peer peer,RuntimePlayer player,CastRequest request,long now)
    {
        if(_options.UnityCombat){CastUnityBasic(peer,player,request,now);return;}
        var c=player.Record;var skill=Rules.Skills.FirstOrDefault(s=>s.Id==request.SkillId);
        if(c.Hp<=0){Reply(peer,Op.Cast,false,"dead",request.RequestId);return;}
        if(player.PendingDemoCast is not null){Reply(peer,Op.Cast,false,"cast_in_progress",request.RequestId);return;}
        if(skill==null){Reply(peer,Op.Cast,false,"unknown_skill",request.RequestId);return;}
        if(c.Cooldowns.GetValueOrDefault(skill.Id)>now){Reply(peer,Op.Cast,false,"cooldown",request.RequestId);return;}
        if(c.Mp<skill.MpCost){Reply(peer,Op.Cast,false,"insufficient_mp",request.RequestId);return;}
        if(skill.HealAmount>0)
        {
            if(request.TargetId!=0&&request.TargetId!=c.Id){Reply(peer,Op.Cast,false,"invalid_target",request.RequestId);return;}
            if(c.Hp>=MaxHp(c)){Reply(peer,Op.Cast,false,"already_full_hp",request.RequestId);return;}
            c.Hp=Math.Min(MaxHp(c),c.Hp+(int)MathF.Round(skill.HealAmount*(1+.2f*(SkillRank(c,skill.Id)-1))));
        }
        else
        {
            var target=_monsters.FirstOrDefault(m=>m.Id==request.TargetId);
            string targetError=ValidateDemoCastTarget(c,target,skill,request.TargetGeneration);
            if(targetError.Length>0){Reply(peer,Op.Cast,false,targetError,request.RequestId);return;}
            if(skill.CastTimeMs>0)
            {
                player.PendingDemoCast=new(skill.Id,target!.Id,target.Generation,now+skill.CastTimeMs,peer.Id,request.RequestId);
                player.Destination=c.Position;player.Waypoints.Clear();
            }
            else ApplyDemoSkillDamage(c,target!,skill,now);
        }
        c.Mp-=skill.MpCost;c.Cooldowns[skill.Id]=now+skill.CooldownMs+skill.CastTimeMs;c.Mounted=false;player.Destination=c.Position;player.Waypoints.Clear();
        if(skill.HealAmount==0)player.ProtectedUntil=0;
        player.LastAction=skill.Id;player.LastActionSequence=_actionSequence=Math.Max(_actionSequence+1,now*1000);
        SavePersistentState();Reply(peer,Op.Cast,true,"",request.RequestId);
    }
    private string ValidateDemoCastTarget(CharacterRecord caster,RuntimeMonster? target,SkillRule skill,uint generation)
    {
        if(InSafeZone(caster.Position))return "safe_zone";
        if(target is null||target.Hp<=0)return "invalid_target";
        if(generation!=0&&generation!=target.Generation)return "target_generation_mismatch";
        if(Vec3.Distance(caster.Position,target.Position)>skill.Range)return "out_of_range";
        if(skill.RequiresLineOfSight)
        {
            if(_navigation is null)return "line_of_sight_unavailable";
            if(!_navigation.ContainsSegment(caster.Position,target.Position))return "line_of_sight_blocked";
        }
        return "";
    }
    private void ApplyDemoSkillDamage(CharacterRecord caster,RuntimeMonster target,SkillRule skill,long now)
    {
        int damage=Math.Max(1,(int)MathF.Round(Attack(caster)*skill.DamageMultiplier*(1+.2f*(SkillRank(caster,skill.Id)-1))));target.Hp=Math.Max(0,target.Hp-damage);
        if(target.Hp==0)
        {
            target.RespawnAt=now+ZoneRules.MonsterRespawnMs;RecordMonsterKill(caster,target);
            uint lootId=_store.State.NextLootId++;_loot[lootId]=new(){Id=lootId,Position=target.Position,Name="战利品",Gold=target.Gold,ExpiresAtUnixMs=now+60000,Items=MonsterDrops(target)};
            while(_loot.Count>256)_loot.Remove(_loot.Keys.Min());AdvanceDungeonIfCleared();
        }
    }
    private void InterruptDemoCast(RuntimePlayer player,string reason)
    {
        if(player.PendingDemoCast is not { } pending)return;
        player.PendingDemoCast=null;
        if(_peers.TryGetValue(pending.PeerId,out var peer))Reply(peer,Op.Cast,false,reason,pending.RequestId+"-impact");
    }
    private void TickDemoSkillCasts(long now)
    {
        foreach(var player in _players.Values.Where(p=>InCurrentZone(p)&&p.PendingDemoCast is not null).ToArray())
        {
            var pending=player.PendingDemoCast!;if(pending.ImpactAtUnixMs>now)continue;
            player.PendingDemoCast=null;
            var skill=ZoneRules.Skills.FirstOrDefault(s=>s.Id==pending.SkillId);var target=_monsters.FirstOrDefault(m=>m.Id==pending.TargetId);
            string error=skill is null?"unknown_skill":player.Record.Hp<=0?"dead":ValidateDemoCastTarget(player.Record,target,skill,pending.TargetGeneration);
            if(error.Length>0||target is null)
            {
                if(_peers.TryGetValue(pending.PeerId,out var peer))Reply(peer,Op.Cast,false,error.Length>0?error:"invalid_target",pending.RequestId+"-impact");
                continue;
            }
            if(skill is null)continue;
            ApplyDemoSkillDamage(player.Record,target,skill,now);
        }
    }
    private void Revive(Peer peer,RuntimePlayer player,string requestId)
    {
        if(_options.UnityCombat){ReviveUnityPlayer(peer,player,requestId);return;}
        var c=player.Record;if(c.Hp>0){Reply(peer,Op.Revive,false,"not_dead",requestId);return;}
        c.Position=SafeSpawn(ZoneRules.Spawn);c.Hp=MaxHp(c);c.Mp=MaxMp(c);c.Mounted=false;player.Destination=c.Position;player.Waypoints.Clear();player.ProtectedUntil=Now+ZoneRules.ReviveProtectionMs;
        SavePersistentState();Reply(peer,Op.Revive,true,"",requestId);SendSnapshot(peer);
    }
    private void Equip(Peer peer,RuntimePlayer player,EquipRequest request)
    {
        var c=player.Record;if(c.Hp<=0){Reply(peer,Op.Equip,false,"dead",request.RequestId);return;}
        int index=c.Inventory.FindIndex(i=>i.InstanceId==request.InstanceId);
        if(index<0||!IsEquipment(c.Inventory[index])){Reply(peer,Op.Equip,false,"item_not_equippable",request.RequestId);return;}
        if(c.Level<c.Inventory[index].RequiredLevel){Reply(peer,Op.Equip,false,"level_required",request.RequestId);return;}
        string slot=EquipmentSlot(c.Inventory[index]);
        for(int i=0;i<c.Inventory.Count;i++)if(IsEquipment(c.Inventory[i])&&EquipmentSlot(c.Inventory[i])==slot)c.Inventory[i]=c.Inventory[i] with{Equipped=request.Equip&&i==index};
        c.Hp=Math.Min(c.Hp,MaxHp(c));
        SavePersistentState();Reply(peer,Op.Equip,true,"",request.RequestId);SendSnapshot(peer);
    }
    private void Mount(Peer peer,RuntimePlayer player,MountRequest request)
    {
        if(player.Record.Hp<=0){Reply(peer,Op.Mount,false,"dead",request.RequestId);return;}
        // New reconstruction rule: every owned character has a starter horse. This
        // does not claim a recovered mount economy or accept a client-supplied speed.
        player.Record.Mounted=request.Mounted;SavePersistentState();Reply(peer,Op.Mount,true,"",request.RequestId);SendSnapshot(peer);
    }
    private void UseItem(Peer peer,RuntimePlayer player,UseItemRequest request)
    {
        var c=player.Record;if(c.Hp<=0){Reply(peer,Op.UseItem,false,"dead",request.RequestId);return;}
        int index=c.Inventory.FindIndex(i=>i.InstanceId==request.InstanceId);
        if(index<0||c.Inventory[index].Kind!="consumable"||c.Inventory[index].Quantity<1){Reply(peer,Op.UseItem,false,"item_not_usable",request.RequestId);return;}
        if(c.Hp>=MaxHp(c)){Reply(peer,Op.UseItem,false,"already_full_hp",request.RequestId);return;}
        long now=Now;if(now-player.LastPotion<1000){Reply(peer,Op.UseItem,false,"item_cooldown",request.RequestId);return;}
        var item=c.Inventory[index];c.Hp=Math.Min(MaxHp(c),c.Hp+item.HealHp);player.LastPotion=now;
        if(item.Quantity==1)c.Inventory.RemoveAt(index);else c.Inventory[index]=item with{Quantity=item.Quantity-1};
        SavePersistentState();Reply(peer,Op.UseItem,true,"",request.RequestId);SendSnapshot(peer);
    }
    private void Pickup(Peer peer,RuntimePlayer player,PickupRequest request)
    {
        var c=player.Record;if(c.Hp<=0){Reply(peer,Op.Pickup,false,"dead",request.RequestId);return;}
        if(!_loot.TryGetValue(request.LootId,out var item)){Reply(peer,Op.Pickup,false,"loot_missing",request.RequestId);return;}
        if(item.ExpiresAtUnixMs<=Now){_loot.Remove(item.Id);Reply(peer,Op.Pickup,false,"loot_missing",request.RequestId);return;}
        if(Vec3.Distance(c.Position,item.Position)>Rules.PickupRange){Reply(peer,Op.Pickup,false,"out_of_range",request.RequestId);return;}
        if(!AddItems(c.Inventory,item.Items,out var inventory,out uint next)){Reply(peer,Op.Pickup,false,"inventory_full",request.RequestId);return;}
        int gold=checked(c.Gold+item.Gold);c.Gold=gold;c.Inventory=inventory;_store.State.NextItemId=next;_loot.Remove(item.Id);SavePersistentState();Reply(peer,Op.Pickup,true,"",request.RequestId);
    }
    private void Quest(Peer peer,RuntimePlayer player,QuestRequest request)
    {
        if(_options.UnityRuntime){UnityQuest(peer,player,request);return;}
        var c=player.Record;
        if(request.QuestId!="training"){HuntQuestCommand(peer,player,request);return;}
        if(request.Action=="accept")
        {
            if(c.QuestAccepted||c.QuestClaimed){Reply(peer,Op.Quest,false,"quest_already_accepted",request.RequestId);return;}
            c.QuestAccepted=true;
        }
        else if(request.Action=="claim")
        {
            if(!c.QuestAccepted||c.QuestClaimed||c.QuestProgress<Rules.QuestKills){Reply(peer,Op.Quest,false,"quest_not_ready",request.RequestId);return;}
            c.Gold=checked(c.Gold+Rules.QuestRewardGold);c.QuestClaimed=true;
        }
        else{Reply(peer,Op.Quest,false,"unknown_quest_action",request.RequestId);return;}
        SavePersistentState();Reply(peer,Op.Quest,true,"",request.RequestId);SendSnapshot(peer);
    }
    private void Interact(Peer peer,RuntimePlayer player,InteractRequest request)
    {
        if(_options.UnityRuntime){InteractUnityNpc(peer,player,request);return;}
        if(request.NpcId is not (900000 or 900001 or 900002)){Reply(peer,Op.Interact,false,"npc_missing",request.RequestId);return;}
        if(!NearNpc(player.Record,request.NpcId)){Reply(peer,Op.Interact,false,"out_of_range",request.RequestId);return;}
        if(request.NpcId is 900001 or 900002)
        {
            Send(peer,Op.NpcDialogue,new NpcDialogue{RequestId=request.RequestId,NpcId=request.NpcId,Title=request.NpcId==900001?"行脚商人":"锻造师",Text=request.NpcId==900001?"旅途补给与各级武具均有现货，也可收购你未装备的物品。":"带上精铁矿与银两，可为你的武器、护甲和饰品进行确定成功的强化。",Quest=QuestInfo(player.Record)});return;
        }
        Send(peer,Op.NpcDialogue,new NpcDialogue{RequestId=request.RequestId,NpcId=900000,Title="试炼师",Text="这是新版规则的山野试炼。击败三名山贼后领取奖励。",Quest=QuestInfo(player.Record)});
    }
    private void Chat(Peer peer,RuntimePlayer player,ChatRequest request,long now)
    {
        string message=(request.Text??"").Trim();
        if(message.Length<1||message.Length>Rules.ChatMaxLength||message.Any(c=>char.IsControl(c))){Reply(peer,Op.ChatSend,false,"invalid_chat",request.RequestId);return;}
        if(now-player.LastChat<Rules.ChatCooldownMs){Reply(peer,Op.ChatSend,false,"chat_rate_limited",request.RequestId);return;}
        player.LastChat=now;
        var line=new ChatLine{Sequence=++_chatSequence,UnixMilliseconds=now,CharacterId=player.Record.Id,Name=player.Record.Name,Text=message};
        _chat.Enqueue(line);while(_chat.Count>30)_chat.Dequeue();
        foreach(var p in _peers.Values.Where(p=>p.CharacterId!=null&&PeerZone(p).Id==_contextZone.Id))Send(p,Op.ChatBroadcast,line);
        Reply(peer,Op.ChatSend,true,"",request.RequestId);
    }
    private int MaxHp(CharacterRecord c)=>_options.UnityRuntime?(_options.UnityCombat?_nativeCombatRules.PlayerMaxHp:1):Math.Max(1,Rules.PlayerMaxHp+(c.Archetype=="blade"?20:c.Archetype=="spirit"?-20:0)+(c.Level-1)*10+c.Inventory.Where(i=>i.Equipped).Sum(i=>i.MaxHpBonus));
    private int MaxMp(CharacterRecord c)=>_options.UnityRuntime?0:Math.Max(1,Rules.PlayerMaxMp+(c.Archetype=="blade"?-10:c.Archetype=="spirit"?30:0)+(c.Level-1)*5);
    private int Attack(CharacterRecord c)=>_options.UnityRuntime?(_options.UnityCombat?NativePlayerAttack(c):0):Math.Max(1,Rules.PlayerAttack+(c.Archetype=="blade"?3:c.Archetype=="spirit"?-3:0)+(c.Level-1)*2+c.Inventory.Where(i=>i.Equipped).Sum(i=>i.AttackBonus));
    private float MoveSpeed(CharacterRecord c)=>Rules.MoveSpeed*(c.Mounted?Rules.MountSpeedMultiplier:1);
    private QuestState QuestInfo(CharacterRecord c)=>new(){Accepted=c.QuestAccepted,Progress=c.QuestProgress,Required=Rules.QuestKills,Claimed=c.QuestClaimed,RewardGold=Rules.QuestRewardGold};
}
