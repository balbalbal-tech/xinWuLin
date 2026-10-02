using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Networking;
using System.Text.Json;

namespace Jianxia2.Client;
public partial class Main
{
    private SocialState? _qaSocial;
    private TradeState? _qaTrade;
    private ShopCatalogResult? _qaShop;
    private readonly List<SocialChatLine> _qaSocialChat=[];
    private GameConnection? _qaPeer;
    private readonly List<Packet> _qaPeerPackets=[];
    private WorldSnapshot? _qaPeerSnapshot;
    private SocialState? _qaPeerSocial;
    private TradeState? _qaPeerTrade;
    private uint _qaPeerId;
    private string _qaPeerName="";
    private double _qaLastPotion=-10;
    private void QaObservePhaseTwo(Packet packet)
    {
        if(packet.Opcode==SocialOp.State)_qaSocial=packet.Json<SocialState>();
        if(packet.Opcode==SocialOp.TradeUpdate)_qaTrade=packet.Json<TradeState>();
        if(packet.Opcode==SocialOp.ChatLine)_qaSocialChat.Add(packet.Json<SocialChatLine>());
        if(packet.Opcode==Op.ShopCatalogResult)_qaShop=packet.Json<ShopCatalogResult>();
    }
    private void QaDrainPeer()
    {
        if(_qaPeer is null)return;
        while(_qaPeer.Incoming.TryDequeue(out var packet))
        {
            if(packet.Opcode==Op.WorldSnapshot)_qaPeerSnapshot=packet.Json<WorldSnapshot>();
            else{_qaPeerPackets.Add(packet);if(_qaPeerPackets.Count>300)_qaPeerPackets.RemoveAt(0);}
            if(packet.Opcode==SocialOp.State)_qaPeerSocial=packet.Json<SocialState>();
            if(packet.Opcode==SocialOp.TradeUpdate)_qaPeerTrade=packet.Json<TradeState>();
        }
    }
    private async Task QaPeerAction(ushort opcode,Versioned request)
    {
        string id=Guid.NewGuid().ToString("N");await _qaPeer!.SendAsync(opcode,request with{RequestId=id});
        await QaUntil(()=>_qaPeerPackets.Any(p=>p.Opcode==Op.Result&&p.Json<ActionResult>().RequestId==id),8,"Counterpart peer response missing: "+opcode);
        var r=_qaPeerPackets.First(p=>p.Opcode==Op.Result&&p.Json<ActionResult>().RequestId==id).Json<ActionResult>();
        QaAssert(r.Success,"Protocol-only counterpart action "+opcode+(r.Success?" succeeded": " rejected: "+r.Error));
    }
    private async Task QaAppearanceWhitelist()
    {
        _qaCase="four-body-appearance-bindings";uint main=_selfId;
        QaPress("CharacterLeaveButton");await QaUntil(()=>_ui.Page=="characters",6,"Leave world for body selection failed");
        foreach(var body in new[]{(Id:1012u,Gender:0,File:"player_m1.gltf"),(Id:2012u,Gender:1,File:"player_w2.gltf")})
        {
            int count=_qaCharacters.Count;QaFill("CharacterName","QaB"+body.Id+Guid.NewGuid().ToString("N")[..5]);
            var choice=QaFind<OptionButton>("CharacterAppearance")!;choice.Select(1);choice.EmitSignal(OptionButton.SignalName.ItemSelected,1L);
            var gender=QaNodes(_ui).OfType<OptionButton>().Last();gender.Select(body.Gender);gender.EmitSignal(OptionButton.SignalName.ItemSelected,(long)body.Gender);
            QaPress("CreateCharacterButton");await QaUntil(()=>_qaCharacters.Count==count+1,8,"Body variant creation failed");
            var ch=_qaCharacters.Single(c=>c.AppearanceId==body.Id);QaPress("SelectCharacter_"+ch.Id);
            await QaUntil(()=>QaSelf()?.Id==ch.Id&&_world.Visible,15,"Body variant selection failed");
            QaAssert(QaSelf()!.AppearanceId==body.Id,"Server accepted whitelisted body "+body.Id);
            QaAssert(QaNodes(_actors[ch.Id]).Any(n=>n.SceneFilePath.EndsWith(body.File)),"Body "+body.Id+" loads exact original model "+body.File);
            QaPress("CharacterLeaveButton");await QaUntil(()=>_ui.Page=="characters",6,"Body variant leave failed");
        }
        await QaArchiveRestore();
        QaPress("SelectCharacter_"+main);await QaUntil(()=>QaSelf()?.Id==main&&_world.Visible,15,"Restore primary body failed");
        QaAssert(_qaCharacters.Select(c=>c.AppearanceId).Order().SequenceEqual(new uint[]{1011,1012,2011,2012}),"Roster covers all four whitelisted body/gender combinations");
    }
    private async Task QaArchiveRestore()
    {
        _qaCase="character-archive-restore-confirmation";var ch=_qaCharacters.Single(c=>c.AppearanceId==2012);int count=_qaCharacters.Count;
        QaPress("ArchiveCharacter_"+ch.Id);await QaFrames(2);QaAssert(QaFind<Button>("ConfirmCharacterArchive") is {Disabled:true},"Archive confirmation requires explicit exact character name");
        QaFill("CharacterLifecycleName","incorrect-name");QaAssert(QaFind<Button>("ConfirmCharacterArchive")!.Disabled,"Wrong character name leaves archive disabled");
        QaPress("CancelCharacterLifecycle");await QaFrames(2);QaAssert(!_ui.ModalOpen&&_qaCharacters.Count==count,"Cancelling archive preserves active character list");
        QaPress("ArchiveCharacter_"+ch.Id);await QaFrames(2);QaFill("CharacterLifecycleName",ch.Name);long mark=_qaReplySequence;QaPress("ConfirmCharacterArchive");await QaReplyAfter(Op.CharacterArchive,mark);
        await QaUntil(()=>_qaCharacters.Count==count-1&&QaFind<Button>("RestoreCharacter_"+ch.Id) is not null,6,"Archive did not move character into archived list");
        QaAssert(QaFind<Button>("SelectCharacter_"+ch.Id) is null,"Archived character cannot be selected from active roster");
        QaPress("RestoreCharacter_"+ch.Id);await QaFrames(2);QaAssert(QaFind<Button>("ConfirmCharacterRestore") is {Disabled:true},"Restore separately requires explicit name confirmation");
        QaFill("CharacterLifecycleName",ch.Name);mark=_qaReplySequence;QaPress("ConfirmCharacterRestore");await QaReplyAfter(Op.CharacterRestore,mark);
        await QaUntil(()=>_qaCharacters.Count==count&&QaFind<Button>("SelectCharacter_"+ch.Id) is not null,6,"Restore did not return character to roster");
        QaPress("SelectCharacter_"+ch.Id);await QaUntil(()=>QaSelf()?.Id==ch.Id&&_world.Visible,15,"Restored character cannot enter world");
        QaAssert(QaSelf()!.AppearanceId==2012&&QaSelf()!.Name==ch.Name&&QaSelf()!.Inventory.Count==3,"Restored character retains identity, appearance and initial inventory");
        QaPress("CharacterLeaveButton");await QaUntil(()=>_ui.Page=="characters",6,"Restored character leave failed");
    }
    private async Task QaAcceptLocalHunt()
    {
        _qaCase="local-map-quest-accept";QaPress("OpenJournal");await QaFrames(3);
        QaPress("Quest_hunt_10001");await QaUntil(()=>QaSelf()!.Quests.Any(q=>q.Id=="hunt:10001"&&q.Accepted),6,"Map quest accept failed");
        QaAssert(true,"Local map quest accepted via its own journal action");QaTap(Key.Escape);await QaFrames(2);
    }
    private async Task QaPhaseTwo()
    {
        await QaTravelRoundTrip();
        await QaCompleteMapHunt();
        await QaEconomyTransactions();
        await QaDungeonTransactions();
        await QaSocialTransactions();
        var extra=new{skillRanks=QaSelf()!.Skills.ToDictionary(s=>s.Id,s=>s.Rank),friendId=_qaPeerId};
        System.IO.File.WriteAllText(System.IO.Path.Combine(_qaOutput,"phase2-checkpoint.json"),JsonSerializer.Serialize(extra));
        _qaPeer?.Dispose();_qaPeer=null;
    }
    private async Task QaTravelRoundTrip()
    {
        _qaCase="map-travel-roundtrip";
        if(!QaSelf()!.Mounted){QaTap(Key.R);await QaUntil(()=>QaSelf()!.Mounted,5,"Mount before map travel failed");}
        foreach(uint map in new uint[]{10002,10001})
        {
            uint old=_snapshot!.MapId;var oldMonsters=_snapshot.Monsters.Select(m=>m.Id).ToHashSet();
            QaPress("OpenTravel");await QaUntil(()=>QaFind<Button>("Travel_"+map) is {Disabled:false},8,"Travel button unavailable: "+map);
            long mark=_qaReplySequence;QaPress("Travel_"+map);await QaReplyAfter(Op.Travel,mark);
            await QaUntil(()=>_snapshot!.MapId==map&&_map?.MapId==map&&_world.Visible&&!_ui.ModalOpen,20,"Travel did not replace map and close view");await QaFrames(4);
            QaAssert(old!=_snapshot!.MapId&&QaSelf()!.MapId==map,"Travel updates authoritative and presentation map to "+map);
            QaAssert(QaSelf()!.Mounted&&QaNodes(_actors[_selfId]).Any(n=>n.Name=="$mount"),"Mounted state and horse attachment survive map travel");
            QaAssert(!oldMonsters.Any(id=>_actors.ContainsKey(id)),"Old-map monster actors removed on travel");
            foreach(var npc in _snapshot.Npcs)QaAssert(_actors.ContainsKey(npc.Id)&&_actors[npc.Id].DesiredPosition.DistanceTo(RenderPosition(npc.Position))<.05f,"NPC role "+npc.Role+" relocated to new authoritative map");
            await QaSeconds(.3);QaAssert(new Vector2(_camera.Position.X,_camera.Position.Z).DistanceTo(new Vector2(QaSelf()!.Position.X,-QaSelf()!.Position.Z))<.5f,"Camera follows new map spawn");
            await QaCapture("phase2-map-"+map);
        }
        QaTap(Key.R);await QaUntil(()=>!QaSelf()!.Mounted,5,"Dismount after travel failed");
    }
    private async Task QaCompleteMapHunt()
    {
        _qaCase="local-map-quest-progress";
        var quest=QaSelf()!.Quests.Single(q=>q.Id=="hunt:10001");
        while(quest.Progress<quest.Required)
        {await QaFightOne(false);await QaPickupAvailable();quest=QaSelf()!.Quests.Single(q=>q.Id=="hunt:10001");}
        await QaGoCamp();QaPress("OpenJournal");await QaFrames(3);int gold=QaSelf()!.Gold;int totalXp=QaTotalXp(QaSelf()!);long mark=_qaReplySequence;
        QaPress("Quest_hunt_10001");await QaReplyAfter(Op.Quest,mark);await QaUntil(()=>QaSelf()!.Quests.Single(q=>q.Id==quest.Id).Claimed,5,"Map quest claim not reflected");
        QaAssert(QaSelf()!.Gold==gold+quest.RewardGold&&QaTotalXp(QaSelf()!)==totalXp+quest.RewardExperience,"Map quest awards exact declared gold and experience");
        QaAssert(QaFind<Button>("Quest_hunt_10001")!.Disabled,"Claimed map quest action disabled");QaTap(Key.Escape);await QaFrames(2);
    }
    private static int QaTotalXp(PlayerState p)=>p.Experience+15*p.Level*(p.Level-1);
    private async Task QaGoCamp()
    {
        if(_ui.ModalOpen){QaTap(Key.Escape);await QaFrames(2);}
        var camp=_snapshot!.Rules.Spawn;QaWorldClick(camp);await QaUntil(()=>Vec3.Distance(QaSelf()!.Position,camp)<.6f&&!QaSelf()!.Moving,25,"Cannot return to safe camp through movement input");
        QaAssert(QaSelf()!.InSafeZone,"Movement returns player to safe camp");
    }
    private async Task QaEconomyTransactions()
    {
        _qaCase="shop-buy-sell-bindings";await QaGoCamp();_qaShop=null;QaPress("OpenShop");await QaUntil(()=>_qaShop is not null&&QaFind<Button>("Buy_healing_potion") is {Disabled:false},8,"Shop catalog not populated near merchant");
        var offer=_qaShop!.Offers.Single(x=>x.DefinitionId=="healing_potion");int gold=QaSelf()!.Gold;int amount=QaQuantity("healing_potion");long mark=_qaReplySequence;
        QaPress("Buy_healing_potion");await QaReplyAfter(Op.ShopBuy,mark);await QaUntil(()=>QaQuantity("healing_potion")==amount+1,5,"Buy did not add one potion");
        QaAssert(QaSelf()!.Gold==gold-offer.Price,"Buy deducts exact catalog price");
        QaPressText("出 售");await QaFrames(2);var starter=QaSelf()!.Inventory.First(i=>i.DefinitionId=="starter_sword");gold=QaSelf()!.Gold;mark=_qaReplySequence;
        QaPress("Sell_"+starter.InstanceId);await QaReplyAfter(Op.ShopSell,mark);await QaUntil(()=>!QaSelf()!.Inventory.Any(i=>i.InstanceId==starter.InstanceId),5,"Sell did not remove item");
        QaAssert(QaSelf()!.Gold==gold+starter.SellPrice,"Sell adds exact catalog sell price");QaPressText("购 买");await QaFrames(2);
        foreach(string id in new[]{"armor_t1","charm_t1"})
        {
            gold=QaSelf()!.Gold;int price=_qaShop!.Offers.Single(o=>o.DefinitionId==id).Price;amount=QaQuantity(id);mark=_qaReplySequence;
            await QaUntil(()=>QaFind<Button>("Buy_"+id) is {Disabled:false},6,"Purchase unavailable: "+id);QaPress("Buy_"+id);await QaReplyAfter(Op.ShopBuy,mark);await QaUntil(()=>QaQuantity(id)==amount+1,5,"Equipment purchase missing");
            QaAssert(QaSelf()!.Gold==gold-price,"Equipment purchase exact debit: "+id);
        }
        QaTap(Key.Escape);await QaFrames(2);_qaCase="three-slot-equipment-bindings";
        int hp=QaSelf()!.MaxHp,defense=QaSelf()!.Defense;
        foreach(string id in new[]{"armor_t1","charm_t1"})
        {
            var item=QaSelf()!.Inventory.First(i=>i.DefinitionId==id&&!i.Equipped);QaPress("OpenInventory");await QaFrames(2);QaPress("InventoryItem_"+item.InstanceId);await QaFrames(2);mark=_qaReplySequence;
            QaPress("EquipItem_"+item.InstanceId);await QaReplyAfter(Op.Equip,mark);await QaUntil(()=>QaSelf()!.Inventory.Single(i=>i.InstanceId==item.InstanceId).Equipped,5,"Equip slot not reflected");QaTap(Key.Escape);await QaFrames(2);
        }
        QaAssert(QaSelf()!.Inventory.Where(i=>i.Equipped).Select(i=>i.Kind).Order().SequenceEqual(new[]{"accessory","armor","weapon"}),"Weapon, armor and accessory equipped simultaneously");
        QaAssert(QaSelf()!.MaxHp==hp+15&&QaSelf()!.Defense==defense+4,"Three-slot HP/defense bonuses reach authoritative HUD model");
        _qaCase="forge-material-cost-binding";QaPress("OpenCrafting");await QaUntil(()=>_qaShop?.NpcId==900002,7,"Forge catalog not loaded");
        var blade=QaSelf()!.Inventory.Single(i=>i.Kind=="weapon"&&i.Equipped);var option=_qaShop!.ForgeOptions.Single(o=>o.InstanceId==blade.InstanceId);int ore=QaQuantity(option.MaterialDefinitionId);gold=QaSelf()!.Gold;mark=_qaReplySequence;
        QaAssert(option.Allowed,"Earned currency/materials satisfy forge option");QaPress("Forge_"+blade.InstanceId);await QaReplyAfter(Op.Forge,mark);
        await QaUntil(()=>QaSelf()!.Inventory.Single(i=>i.InstanceId==blade.InstanceId).UpgradeLevel==blade.UpgradeLevel+1,5,"Forge rank not updated");
        QaAssert(QaSelf()!.Gold==gold-option.GoldCost&&QaQuantity(option.MaterialDefinitionId)==ore-option.MaterialCount,"Forge exact gold/material cost and single upgrade");QaTap(Key.Escape);await QaFrames(2);
        _qaCase="skill-upgrade-binding";var skill=QaSelf()!.Skills.Single(s=>s.Id=="strike");
        QaAssert(skill.CanUpgrade,"Earned level and currency unlock strike upgrade");gold=QaSelf()!.Gold;QaPress("OpenSkills");await QaFrames(2);mark=_qaReplySequence;QaPress("UpgradeSkill_strike");await QaReplyAfter(Op.SkillUpgrade,mark);
        await QaUntil(()=>QaSelf()!.Skills.Single(s=>s.Id=="strike").Rank==skill.Rank+1,5,"Skill rank not updated");QaAssert(QaSelf()!.Gold==gold-skill.UpgradeGoldCost,"Skill upgrade exact debit");QaTap(Key.Escape);await QaFrames(2);
    }
    private int QaQuantity(string definition)=>QaSelf()!.Inventory.Where(i=>i.DefinitionId==definition).Sum(i=>i.Quantity);
    private async Task QaSustain()
    {
        var p=QaSelf()!;if(p.Dead)throw new InvalidOperationException("Player died during active battle scenario");
        if(p.Hp>=p.MaxHp*.58f)return;
        var heal=QaFind<Button>("Skill_heal");if(heal is {Disabled:false}){QaPress(heal);await QaSeconds(.15);return;}
        if(_qaClock.Elapsed.TotalSeconds-_qaLastPotion<5)return;
        var potion=p.Inventory.FirstOrDefault(i=>i.HealHp>0);if(potion is null)return;
        _qaLastPotion=_qaClock.Elapsed.TotalSeconds;QaPress("OpenInventory");await QaFrames(2);QaPress("InventoryItem_"+potion.InstanceId);await QaFrames(2);QaPress("UseItem_"+potion.InstanceId);await QaSeconds(.15);QaTap(Key.Escape);await QaFrames(2);
    }
    private async Task QaFightOne(bool allowBoss)
    {
        await QaUntil(()=>_snapshot!.Monsters.Any(m=>!m.Dead&&(allowBoss||!m.Boss)),20,"No available enemy for UI combat");
        var monster=_snapshot!.Monsters.Where(m=>!m.Dead&&(allowBoss||!m.Boss)).OrderBy(m=>Vec3.Distance(m.Position,QaSelf()!.Position)).First();
        var point=_camera.UnprojectPosition(_actors[monster.Id].Position);_UnhandledInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=true,Position=point,GlobalPosition=point});
        QaAssert(_selectedTarget==monster.Id,"Mouse target binding selects authoritative enemy");long end=_qaClock.ElapsedMilliseconds+90000;
        while(_snapshot!.Monsters.Any(m=>m.Id==monster.Id&&!m.Dead))
        {
            if(_qaClock.ElapsedMilliseconds>end)throw new TimeoutException("UI combat failed to finish enemy within 90 seconds");
            await QaSustain();var power=QaFind<Button>("Skill_power");var strike=QaFind<Button>("Skill_strike");
            if(power is {Disabled:false}&&QaSelf()!.Mp>15)QaPress(power);else if(strike is {Disabled:false})QaPress(strike);
            await QaSeconds(.72);
        }
        QaAssert(QaSelf()!.LastActionSequence>0,"Authoritative combat action sequence reaches client model");
    }
    private async Task QaPickupAvailable()
    {
        foreach(var loot in _snapshot!.Loot.ToArray())
        {
            if(Vec3.Distance(loot.Position,QaSelf()!.Position)>_snapshot.Rules.PickupRange*.9f){QaWorldClick(loot.Position);await QaUntil(()=>Vec3.Distance(loot.Position,QaSelf()!.Position)<_snapshot.Rules.PickupRange*.9f,15,"Approach dropped reward failed");}
            QaTap(Key.E);await QaUntil(()=>!_snapshot.Loot.Any(l=>l.Id==loot.Id),6,"Collect dropped reward failed");
        }
    }
    private async Task QaDungeonTransactions()
    {
        _qaCase="private-dungeon-enter-reconnect";await QaGoCamp();uint returnMap=_snapshot!.MapId;QaPress("OpenJournal");await QaFrames(2);long mark=_qaReplySequence;
        QaPress("DungeonEnter");await QaReplyAfter(Op.DungeonEnter,mark);await QaUntil(()=>_snapshot!.Dungeon is not null&&_map!.MapId==_snapshot.MapId,20,"Dungeon enter did not change instance/map");
        string instance=_snapshot!.Dungeon!.InstanceId;QaAssert(instance.StartsWith("dungeon:")&&_snapshot.ZoneId==instance,"Private instance identifier bound to authoritative snapshot");
        _connection.Disconnect();await QaUntil(()=>QaFind<Button>("ReconnectButton") is not null,5,"Dungeon disconnect modal missing");QaPress("ReconnectButton");
        await QaUntil(()=>_connection.Connected&&!_ui.ModalOpen&&_snapshot!.Dungeon?.InstanceId==instance,12,"Dungeon reconnect did not restore same private instance");
        QaAssert(_snapshot!.Dungeon!.Wave==1,"Reconnect preserves active wave");var seen=new HashSet<int>();bool sawBoss=false;_qaCase="dungeon-three-wave-boss-combat";
        while(!_snapshot!.Dungeon!.Completed)
        {
            seen.Add(_snapshot.Dungeon.Wave);sawBoss|=_snapshot.Monsters.Any(m=>m.Boss);await QaFightOne(true);await QaPickupAvailable();
        }
        QaAssert(seen.SetEquals(new[]{1,2,3})&&sawBoss,"Actual UI combat completed all three waves including final boss");
        QaAssert(_snapshot.Dungeon.InstanceId==instance,"Entire encounter remains in same private instance");_qaCase="dungeon-reward-exit";
        int gold=QaSelf()!.Gold,totalXp=QaTotalXp(QaSelf()!);var dungeon=_snapshot.Dungeon;QaPress("OpenJournal");await QaFrames(2);mark=_qaReplySequence;
        QaPress("DungeonClaim");await QaReplyAfter(Op.DungeonClaim,mark);await QaUntil(()=>_snapshot!.Dungeon!.RewardClaimed,6,"Dungeon reward not claimed");
        QaAssert(QaSelf()!.Gold==gold+dungeon.RewardGold&&QaTotalXp(QaSelf()!)==totalXp+dungeon.RewardExperience,"Dungeon reward exact gold and XP");
        QaAssert(QaFind<Button>("DungeonClaim")!.Disabled,"Claimed dungeon reward button disabled");mark=_qaReplySequence;QaPress("DungeonLeave");await QaReplyAfter(Op.DungeonLeave,mark);
        await QaUntil(()=>_snapshot!.Dungeon is null&&_snapshot.MapId==returnMap&&_map!.MapId==returnMap,20,"Dungeon exit did not restore overworld scene");QaAssert(QaSelf()!.InSafeZone,"Dungeon exit returns to original safe camp");
    }
    private async Task QaCreateCounterpart()
    {
        _qaCase="protocol-counterpart-setup";_qaPeer=new GameConnection();QaAssert(await _qaPeer.ConnectAsync(_host,_port),"Protocol-only counterpart connected to same isolated loopback server");
        string suffix=Guid.NewGuid().ToString("N")[..10];_qaPeerName="QaP"+suffix;
        await _qaPeer.SendAsync(Op.AuthRegister,new AuthRequest{Username="qp_"+suffix,Password="QaPeer!"+Guid.NewGuid().ToString("N")});
        await QaUntil(()=>_qaPeerPackets.Any(p=>p.Opcode==Op.AuthResult&&p.Json<AuthResult>().Success),10,"Counterpart registration failed");
        await _qaPeer.SendAsync(Op.CharacterCreate,new CharacterCreateRequest{Name=_qaPeerName});
        await QaUntil(()=>_qaPeerPackets.Any(p=>p.Opcode==Op.CharacterListResult&&p.Json<CharacterListResult>().Characters.Count>0),8,"Counterpart creation failed");
        _qaPeerId=_qaPeerPackets.Last(p=>p.Opcode==Op.CharacterListResult).Json<CharacterListResult>().Characters[0].Id;
        await _qaPeer.SendAsync(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=_qaPeerId});await QaUntil(()=>_qaPeerSnapshot?.SelfId==_qaPeerId,10,"Counterpart world entry failed");
        QaAssert(true,"Counterpart uses direct production TCP protocol; its frontend is not tested");
    }
    private async Task QaSocialTransactions()
    {
        await QaGoCamp();await QaCreateCounterpart();_qaCase="friend-privatechat-ui";
        QaPress("OpenSocial");await QaFrames(3);QaFill("SocialTargetName",_qaPeerName);QaPress("SocialChooseTarget");await QaFrames(2);long mark=_qaReplySequence;QaPress("AddFriend");await QaReplyAfter(SocialOp.FriendChange,mark);
        await QaUntil(()=>_qaSocial?.Friends.Any(f=>f.CharacterId==_qaPeerId)==true,6,"Friend addition not reflected in social state");
        QaAssert(QaFind<Button>("SelectFriend_"+_qaPeerId) is not null,"Friend row rendered from authoritative social state");QaPress("WhisperTarget");await QaFrames(2);
        string message="qa-private-"+Guid.NewGuid().ToString("N")[..6];var chat=QaFind<LineEdit>("ChatInput")!;chat.Text=message;chat.EmitSignal(LineEdit.SignalName.TextSubmitted,message);
        await QaUntil(()=>_qaSocialChat.Any(l=>l.Channel=="private"&&l.Text==message)&&_qaPeerPackets.Any(p=>p.Opcode==SocialOp.ChatLine&&p.Json<SocialChatLine>().Text==message),8,"Private message did not reach both sender UI and intended peer");
        QaAssert(QaNodes(_ui).OfType<Label>().Any(l=>l.Text.Contains(message))&&!_snapshot!.Chat.Any(l=>l.Text==message),"Private chat rendered in private log and absent from world history");
        _qaCase="party-invite-accept-chat-ui";QaPress("OpenSocial");await QaFrames(2);QaPress("SocialTab_party");await QaFrames(2);mark=_qaReplySequence;QaPress("InviteParty");await QaReplyAfter(SocialOp.PartyInvite,mark);
        await QaUntil(()=>_qaPeerSocial?.PartyInvitations.Count>0,6,"Party invitation not delivered");QaAssert(_qaPeerSocial!.Party is null,"Invite alone does not enroll counterpart");
        var invitation=_qaPeerSocial.PartyInvitations.First();await QaPeerAction(SocialOp.PartyRespond,new SocialInvitationResponse{InvitationId=invitation.InvitationId,Accept=true});
        await QaUntil(()=>_qaSocial?.Party?.Members.Count==2,6,"Accepted party not reflected in UI model");QaAssert(QaFind<Button>("LeaveParty") is not null,"Accepted party renders actionable roster");
        QaPressText("切换队伍聊天");await QaFrames(2);await QaSeconds(.8);message="qa-party-"+Guid.NewGuid().ToString("N")[..6];chat=QaFind<LineEdit>("ChatInput")!;chat.Text=message;chat.EmitSignal(LineEdit.SignalName.TextSubmitted,message);
        await QaUntil(()=>_qaPeerPackets.Any(p=>p.Opcode==SocialOp.ChatLine&&p.Json<SocialChatLine>().Text==message),8,"Party UI message not received");
        QaAssert(_qaSocialChat.Any(l=>l.Channel=="party"&&l.Text==message),"Party UI receives own authoritative echo");
        QaPress("OpenSocial");await QaFrames(2);QaPress("SocialTab_party");await QaFrames(2);mark=_qaReplySequence;QaPress("LeaveParty");await QaReplyAfter(SocialOp.PartyLeave,mark);await QaUntil(()=>_qaSocial?.Party is null,6,"Party leave UI did not clear roster");
        // Reverse invitation specifically exercises primary UI's explicit accept button.
        await QaPeerAction(SocialOp.PartyInvite,new SocialTargetRequest{TargetCharacterId=_selfId});await QaUntil(()=>_qaSocial?.PartyInvitations.Any(i=>i.ToCharacterId==_selfId)==true,6,"Incoming party invitation missing");
        invitation=_qaSocial!.PartyInvitations.First(i=>i.ToCharacterId==_selfId);mark=_qaReplySequence;QaPress("PartyAccept_"+invitation.InvitationId);await QaReplyAfter(SocialOp.PartyRespond,mark);await QaUntil(()=>_qaSocial!.Party?.Members.Count==2,6,"UI party accept failed");
        mark=_qaReplySequence;QaPress("LeaveParty");await QaReplyAfter(SocialOp.PartyLeave,mark);await QaUntil(()=>_qaSocial!.Party is null,6,"Second party leave failed");
        _qaCase="trade-invitation-explicit-accept-ui";QaPress("SocialTab_trade");await QaFrames(2);mark=_qaReplySequence;QaPress("InviteTrade");await QaReplyAfter(SocialOp.TradeInvite,mark);
        await QaUntil(()=>_qaPeerTrade?.Status=="invited",6,"UI trade invitation not received");QaAssert(QaFind<Button>("ConfirmTrade") is null,"Trade invitation does not expose settlement confirmation before acceptance");
        mark=_qaReplySequence;QaPress("CancelTrade");await QaReplyAfter(SocialOp.TradeCancel,mark);await QaUntil(()=>_qaTrade?.Status=="cancelled",6,"UI trade cancellation not reflected");
        await QaSeconds(1.1);await QaPeerAction(SocialOp.TradeInvite,new SocialTargetRequest{TargetCharacterId=_selfId});await QaUntil(()=>_qaTrade?.Status=="invited"&&_qaTrade.RecipientId==_selfId,6,"Incoming trade invitation missing");mark=_qaReplySequence;QaPress("AcceptTrade");await QaReplyAfter(SocialOp.TradeRespond,mark);await QaUntil(()=>_qaTrade?.Status=="active",6,"UI explicit trade acceptance failed");
        _qaCase="trade-offer-revision-confirm-ui";int gold=QaSelf()!.Gold,potions=QaQuantity("healing_potion");var peerPlayer=_qaPeerSnapshot!.Players.Single(p=>p.Id==_qaPeerId);int peerGold=peerPlayer.Gold,peerPotions=peerPlayer.Inventory.Where(i=>i.HealHp>0).Sum(i=>i.Quantity);
        var spin=QaFind<SpinBox>("TradeGold")!;spin.Value=3;
        var eligible=QaSelf()!.Inventory.Where(i=>!i.Equipped).ToList();int potionIndex=eligible.FindIndex(i=>i.HealHp>0);QaAssert(potionIndex>=0,"Primary bag contains an owned potion to offer");
        var itemChoice=QaFind<OptionButton>("TradeItemChoice")!;itemChoice.Select(potionIndex);itemChoice.EmitSignal(OptionButton.SignalName.ItemSelected,(long)potionIndex);QaFind<SpinBox>("TradeQuantity")!.Value=1;
        QaPress("TradeAddItem");await QaFrames(2);mark=_qaReplySequence;QaPress("SubmitTradeOffer");await QaReplyAfter(SocialOp.TradeOffer,mark);await QaUntil(()=>_qaTrade!.Participants.Single(p=>p.CharacterId==_selfId).Gold==3,6,"UI gold offer not reflected");QaAssert(_qaTrade!.Participants.Single(p=>p.CharacterId==_selfId).Items.Sum(i=>i.Quantity)==1,"Primary item picker/quantity/add/submit binds one owned potion into offer");
        var peerPotion=peerPlayer.Inventory.First(i=>i.HealHp>0);await QaPeerAction(SocialOp.TradeOffer,new TradeOfferRequest{TradeId=_qaTrade!.TradeId,Revision=_qaTrade.Revision,Items=[new(){InstanceId=peerPotion.InstanceId,Quantity=1}]});await QaUntil(()=>_qaTrade!.Participants.Single(p=>p.CharacterId==_qaPeerId).Items.Count==1,6,"Peer item offer not reflected in primary UI");
        mark=_qaReplySequence;QaPress("ConfirmTrade");await QaReplyAfter(SocialOp.TradeConfirm,mark);await QaUntil(()=>_qaTrade!.Participants.Single(p=>p.CharacterId==_selfId).Confirmed,5,"First UI confirmation not reflected");
        int oldRevision=_qaTrade!.Revision;await QaPeerAction(SocialOp.TradeOffer,new TradeOfferRequest{TradeId=_qaTrade.TradeId,Revision=oldRevision,Items=[new(){InstanceId=peerPotion.InstanceId,Quantity=2}]});await QaUntil(()=>_qaTrade!.Revision>oldRevision,6,"Revised offer not synchronized");
        QaAssert(_qaTrade!.Participants.All(p=>!p.Confirmed)&&QaFind<Button>("ConfirmTrade") is {Disabled:false},"Offer revision revokes previous confirmation and reenables UI review");
        QaAssert(QaFind<Button>("ConfirmTrade")!.Text.Contains(_qaTrade.Revision.ToString()),"UI confirmation text names current authoritative revision");
        mark=_qaReplySequence;QaPress("ConfirmTrade");await QaReplyAfter(SocialOp.TradeConfirm,mark);await QaPeerAction(SocialOp.TradeConfirm,new TradeConfirmRequest{TradeId=_qaTrade.TradeId,Revision=_qaTrade.Revision});
        await QaUntil(()=>_qaTrade!.Status=="completed"&&QaQuantity("healing_potion")==potions+1,8,"Bilateral UI trade did not settle");
        await QaUntil(()=>_qaPeerSnapshot!.Players.Single(p=>p.Id==_qaPeerId).Gold==peerGold+3,5,"Counterpart trade settlement snapshot missing");peerPlayer=_qaPeerSnapshot!.Players.Single(p=>p.Id==_qaPeerId);
        QaAssert(QaSelf()!.Gold==gold-3&&peerPlayer.Gold==peerGold+3,"Bilateral settlement conserves exact offered gold");
        QaAssert(peerPlayer.Inventory.Where(i=>i.HealHp>0).Sum(i=>i.Quantity)==peerPotions-1,"Bilateral settlement conserves exact potion quantity");
        QaAssert(QaFind<Button>("InviteTrade") is not null&&QaFind<Button>("ConfirmTrade") is null,"Completed trade clears confirmation controls");QaTap(Key.Escape);await QaFrames(2);
    }
    private async Task QaVerifyPhaseTwoPersistence()
    {
        _qaCase="phase2-persistence-after-restart";
        using var saved=JsonDocument.Parse(System.IO.File.ReadAllText(System.IO.Path.Combine(_qaOutput,"phase2-checkpoint.json")));
        foreach(var rank in saved.RootElement.GetProperty("skillRanks").EnumerateObject())QaAssert(QaSelf()!.Skills.Single(s=>s.Id==rank.Name).Rank==rank.Value.GetInt32(),"Upgraded skill rank persisted: "+rank.Name);
        uint friend=saved.RootElement.GetProperty("friendId").GetUInt32();QaPress("OpenSocial");await QaUntil(()=>_qaSocial?.Friends.Any(f=>f.CharacterId==friend)==true,6,"Persistent friend not restored");
        QaAssert(_qaSocial!.Party is null&&_qaSocial.Trade is null,"Transient party/trade do not reappear after restart");QaTap(Key.Escape);await QaFrames(2);
    }
}
