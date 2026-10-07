using Godot;
using Jianxia2.Shared;
using System.Diagnostics;
using System.Text.Json;

namespace Jianxia2.Client;

/// <summary>
/// Opt-in, local-only in-engine integration tests. Uses the production UI handlers,
/// synthetic Godot input, and read-only observations of authoritative TCP replies.
/// No server commands, snapshots, inventory, or health are injected or patched.
/// </summary>
public partial class Main
{
    private bool _qaEnabled, _qaFinished;
    private string _qaOutput="", _qaPhase="exercise", _qaUsername="", _qaPassword="", _qaCase="bootstrap";
    private readonly Stopwatch _qaClock=new();
    private readonly List<QaCheck> _qaChecks=[];
    private readonly List<QaReply> _qaReplies=[];
    private List<CharacterSummary> _qaCharacters=[];
    private bool _qaAuthSucceeded;
    private long _qaReplySequence;
    private int _qaMoveRequests;
    private double _qaLastProgress;
    private readonly List<string> _qaScreenshots=[];
    private sealed record QaCheck(string Name,string Status,string Detail,double ElapsedSeconds);
    private sealed record QaReply(long Sequence,ushort Opcode,bool Success,string Error);
    private sealed record QaSavedState(string Username,uint CharacterId,string CharacterName,uint MapId,int Level,int Experience,int Gold,
        Vec3 Position,bool Mounted,List<InventoryItem> Inventory,List<QuestState> Quests,QuestState Quest);

    // These methods are deliberately no-ops in an ordinary game session.
    partial void QaObserveMoveRequested(Vec3 point)
    {if(_qaEnabled&&!_qaFinished)_qaMoveRequests++;}
    partial void QaReady()
    {
        var args=OS.GetCmdlineUserArgs();
        _qaMapTour=args.Contains("--qa-map-tour");
        _qaNative=args.Contains("--qa-native");
        if(!args.Contains("--qa-suite")&&!_qaMapTour&&!_qaNative)return;
        _qaEnabled=true;_qaClock.Start();
        _qaOutput=ProjectSettings.GlobalizePath("user://qa");
        foreach(var arg in args)
        {
            if(arg.StartsWith("--qa-output="))_qaOutput=System.IO.Path.GetFullPath(arg[12..]);
            if(arg.StartsWith("--qa-phase="))_qaPhase=arg[11..];
        }
        if(_qaMapTour)_qaPhase="map-tour";
        if(_qaNative)_qaPhase="native-world";
        System.IO.Directory.CreateDirectory(_qaOutput);
        if(_qaMapTour)QaTourInstallLogger();
        if(_host is not ("127.0.0.1" or "localhost" or "::1"))
        {QaRecord("local-server-guard",false,"QA refuses any non-loopback server");QaFinish();return;}
        _qaUsername=System.Environment.GetEnvironmentVariable("JIANXIA_QA_USERNAME")??("qa_"+Guid.NewGuid().ToString("N")[..14]);
        _qaPassword=System.Environment.GetEnvironmentVariable("JIANXIA_QA_PASSWORD")??("QaLocal!"+Guid.NewGuid().ToString("N"));
        _=QaRun();
    }
    partial void QaProcess(double delta)
    {
        if(!_qaEnabled||_qaFinished)return;
        QaDrainPeer();
        QaTourProcess(delta);
        if(_qaClock.Elapsed.TotalSeconds-_qaLastProgress>15)
        {_qaLastProgress=_qaClock.Elapsed.TotalSeconds;GD.Print($"QA_PROGRESS {_qaPhase} {_qaCase} {Math.Round(_qaLastProgress)}s");}
        if(_qaClock.Elapsed.TotalSeconds>(_qaMapTour?1800:900))
        {QaRecord(_qaCase,false,"Global suite timeout ("+(_qaMapTour?1800:900)+" seconds)");QaFinish();}
    }
    partial void QaObservePacket(Packet packet)
    {
        if(!_qaEnabled||_qaFinished)return;
        QaNativeObserve(packet);
        if(packet.Opcode==Op.Result)
        {var r=packet.Json<ActionResult>();_qaReplies.Add(new(++_qaReplySequence,r.RequestOpcode,r.Success,r.Error));}
        else if(packet.Opcode==Op.AuthResult)
        {var a=packet.Json<AuthResult>();_qaAuthSucceeded=a.Success;if(a.Success)_qaCharacters=a.Characters;_qaReplies.Add(new(++_qaReplySequence,Op.AuthResult,a.Success,a.Error));}
        else if(packet.Opcode==Op.CharacterListResult)
        {var c=packet.Json<CharacterListResult>();if(c.Success)_qaCharacters=c.Characters;_qaReplies.Add(new(++_qaReplySequence,Op.CharacterListResult,c.Success,c.Error));}
        QaObservePhaseTwo(packet);
        QaObserveMapTour(packet);
        if(packet.Opcode==Op.NpcDialogue||packet.Opcode==Op.MapListResult||packet.Opcode==Op.ShopCatalogResult)
            _qaReplies.Add(new(++_qaReplySequence,packet.Opcode,true,""));
    }
    private async Task QaRun()
    {
        try
        {
            await QaFrames(3);
            QaAssert(_ui.Page=="login"&&!_world.Visible,"Login page visible; world hidden");
            if(_qaMapTour){await QaRunMapTour();return;}
            if(_qaNative){await QaRunNative();return;}
            await QaCapture("01-login");
            if(_qaPhase=="click-only")
            {
                await QaClickOnlySetup();
                await QaMovement();
                await QaCapture("02-click-only-world");
                return;
            }
            if(_qaPhase=="verify")await QaVerifyRestart();
            else
            {
                await QaRegisterAndCreate();
                await QaAppearanceWhitelist();
                await QaWorldBindings();
                await QaMovement();
                await QaChat();
                await QaEquipment();
                await QaMount();
                await QaQuestAndCombat();
                await QaDamageAndRevive();
                await QaReconnect();
                await QaPhaseTwo();
                await QaSaveCheckpoint();
            }
        }
        catch(Exception e)
        {
            // Never serialize an exception object: it could contain auth arguments.
            if(_qaChecks.LastOrDefault()?.Status!="fail")QaRecord(_qaCase,false,e is TimeoutException?e.Message:e.GetType().Name+": "+e.Message);
        }
        finally{QaFinish();}
    }
    // Focused opt-in regression using the retained current login/creator/selector.
    // This uses the ordinary legacy server and client; no world state is injected.
    private async Task QaClickOnlySetup()
    {
        _qaCase="click-only-production-setup";
        QaAssert(DisplayServer.GetName()!="headless","Click-only held-key acceptance requires a rendered window");
        QaPress("RegisterButton");QaFill("RegistrationUsername",_qaUsername);QaFill("RegistrationPassword",_qaPassword);QaPress("RegisterConfirmButton");
        await QaUntil(()=>_qaAuthSucceeded&&QaFind<Button>("CreateCharacterButton")!=null,12,"Fresh registration did not open the original creator");
        QaAssert(_qaCharacters.Count==0,"Fresh disposable account has no imported or seeded characters");
        QaFill("CharacterName","Click"+Guid.NewGuid().ToString("N")[..8]);QaPress("CreateCharacterButton");
        await QaUntil(()=>_qaCharacters.Count==1&&QaFind<Button>("EnterSelectedCharacter")is {Disabled:false},10,"Character creation did not persist and open selector");
        uint selected=_qaCharacters[0].Id;QaPress("EnterSelectedCharacter");
        await QaUntil(()=>QaSelf()?.Id==selected&&_world.Visible&&!_mapLoading&&_ui.Page=="world",90,"Selected character did not enter a ready rendered world");
        GetViewport().GuiReleaseFocus();await QaFrames(5);
        QaAssert(_actors.ContainsKey(selected)&&_map?.MapId==QaSelf()!.MapId,"Actual map and player agree with authoritative selection");
    }
    private async Task QaRegisterAndCreate()
    {
        _qaCase="login-form-validation";
        QaFill("Username","x");QaFill("Password","short");QaPress("RegisterButton");await QaFrames(2);
        QaAssert(_ui.Page=="login"&&!_connection.Connected,"Invalid short credentials stay on login without a TCP session");
        _qaCase="register-through-ui";
        QaFill("Username",_qaUsername);QaFill("Password",_qaPassword);QaPress("RegisterButton");
        await QaUntil(()=>_qaAuthSucceeded&&_ui.Page=="characters",12,"Registration UI did not receive successful AuthResult");
        QaAssert(_qaCharacters.Count==0,"Fresh disposable account has no characters");
        var suffix=Guid.NewGuid().ToString("N")[..8];
        _qaCase="create-male-character";QaFill("CharacterName","QaM"+suffix);QaPress("CreateCharacterButton");
        await QaUntil(()=>_qaCharacters.Count==1&&_ui.Page=="characters",8,"Male character creation did not update the roster");
        uint maleId=_qaCharacters[0].Id;
        QaAssert(QaFind<Button>("SelectCharacter_"+maleId) is not null,"Created character has a real select button");
        _qaCase="create-female-character";QaFill("CharacterName","QaF"+suffix);
        var choices=QaNodes(_ui).OfType<OptionButton>().ToArray();QaAssert(choices.Length>=2,"Character archetype and gender selectors exist");
        choices[^1].Select(1);choices[^1].EmitSignal(OptionButton.SignalName.ItemSelected,1L);QaPress("CreateCharacterButton");
        await QaUntil(()=>_qaCharacters.Count==2,8,"Female character creation did not update the roster");
        var female=_qaCharacters.Single(c=>c.Id!=maleId);
        QaPress("SelectCharacter_"+female.Id);await QaUntil(()=>QaSelf()?.Id==female.Id&&_world.Visible,20,"Female selection did not load the world");
        QaAssert(QaSelf()!.Gender=="female","Selected female gender is authoritative");
        QaAssert(QaNodes(_actors[female.Id]).OfType<MeshInstance3D>().Any(),"Female actor has imported mesh nodes");
        QaPressText("选角");await QaUntil(()=>_ui.Page=="characters",8,"Return-to-character-select UI failed");
        QaAssert(!_world.Visible,"World hidden during character selection");
        QaPress("SelectCharacter_"+maleId);await QaUntil(()=>QaSelf()?.Id==maleId&&_world.Visible,20,"Male selection did not load the world");
        QaAssert(QaSelf()!.Gender=="male","Selected male gender is authoritative");
    }
    private async Task QaWorldBindings()
    {
        _qaCase="world-node-bindings";await QaFrames(5);
        var me=QaSelf()!;
        QaAssert(_ui.Page=="world"&&_world.Visible&&_map?.MapId==me.MapId,"World/map visibility agrees with authoritative player map");
        QaAssert(_actors.ContainsKey(_selfId)&&_actors.Count>=1+_snapshot!.Monsters.Count,"Server entities materialize as actor nodes");
        QaAssert(QaNodes(_map!).OfType<MeshInstance3D>().Any(),"Converted map has mesh nodes");
        QaAssert(QaNodes(_actors[_selfId]).OfType<MeshInstance3D>().Any(),"Male actor has imported meshes");
        QaAssert(QaNodes(_actors[_selfId]).OfType<AnimationPlayer>().Any(a=>a.GetAnimationList().Length>0),"Actor has imported animation tracks");
        QaAssert(QaNodes(_actors[_selfId]).Any(n=>n.Name=="ServerEquippedWeapon"),"Starting equipped weapon is attached to source hand");
        QaAssert(QaFind<Button>("Skill_strike") is {Visible:true},"Skill bar bound to live world");
        QaAssert(QaNodes(_ui).OfType<ProgressBar>().Any(p=>Math.Abs(p.Value-me.Hp)<.1&&Math.Abs(p.MaxValue-me.MaxHp)<.1),"HP bar matches authoritative HP");
        await QaCapture("02-world");
    }
    private async Task QaMovement()
    {
        _qaCase="directional-keys-do-not-move";
        await QaUntil(()=>QaSelf() is {Moving:false},4,"Player did not settle before ignored directional-key checks");
        foreach(var key in new[]{Key.W,Key.A,Key.S,Key.D,Key.Up,Key.Left,Key.Down,Key.Right})
        {
            var start=QaSelf()!;int requestsBefore=_qaMoveRequests;long repliesBefore=_qaReplySequence;
            GetViewport().GuiReleaseFocus();
            QaAssert(GetWindow().HasFocus()&&_connection.Connected&&!_mapLoading&&_ui.Page=="world"&&!_ui.ModalOpen&&!_ui.TextFocused&&!start.Dead,
                $"{key} begins in an active world with movement input gates open");
            var hold=Stopwatch.StartNew();int heldFrames=0;
            bool physicalHeld=true,unchanged=true;
            QaInputKey(key,true);
            try
            {
                do
                {
                    await QaFrames(1);heldFrames++;
                    physicalHeld&=Input.IsPhysicalKeyPressed(key);
                    unchanged&=QaSelf() is {Moving:false} current&&current.Position==start.Position&&current.Destination==start.Destination&&
                        _qaMoveRequests==requestsBefore&&GetWindow().HasFocus()&&_connection.Connected&&!_mapLoading&&!_ui.ModalOpen&&!_ui.TextFocused;
                }while(hold.Elapsed.TotalSeconds<.45||heldFrames<3);
            }
            finally{QaInputKey(key,false);}
            QaAssert(physicalHeld&&heldFrames>=3&&hold.Elapsed.TotalSeconds>=.45,$"{key} physical key stayed pressed for at least 0.45 seconds and multiple process frames");
            QaAssert(unchanged,$"{key} held input sends no Move request and preserves authoritative position/destination");
            await QaSeconds(.2);var after=QaSelf()!;
            QaAssert(!Input.IsPhysicalKeyPressed(key)&&_qaMoveRequests==requestsBefore&&!after.Moving&&after.Position==start.Position&&after.Destination==start.Destination,
                $"{key} release sends no Move request and leaves the player stopped at the same position");
            QaAssert(!_qaReplies.Any(r=>r.Sequence>repliesBefore&&r.Opcode==Op.Move),$"{key} has no server Move result while held or released");
        }
        _qaCase="click-movement-input";
        var before=QaSelf()!.Position;var target=before with{X=before.X+1.2f,Z=before.Z+.5f};
        int clickRequestsBefore=_qaMoveRequests;
        QaWorldClick(target);await QaUntil(()=>Vec3.Distance(QaSelf()!.Position,target)<.5f,6,"Right-click input did not move to requested world point");
        QaAssert(_qaMoveRequests>clickRequestsBefore,"Right-click gesture submits an observed production Move request");
        QaAssert(Vec3.Distance(before,QaSelf()!.Position)>.6f,"Right-click movement changed authoritative position");
        await QaUntil(()=>!QaSelf()!.Moving,4,"Click destination did not settle");
    }
    private async Task QaChat()
    {
        _qaCase="chat-input-binding";QaTap(Key.Enter);await QaFrames(2);
        var chat=GetViewport().GuiGetFocusOwner() as LineEdit;QaAssert(chat is not null,"Enter focuses chat LineEdit");
        string message="QA-local-"+Guid.NewGuid().ToString("N")[..8];chat!.Text=message;
        chat.EmitSignal(LineEdit.SignalName.TextSubmitted,message);
        await QaUntil(()=>_snapshot!.Chat.Any(c=>c.CharacterId==_selfId&&c.Text==message),6,"Chat submit did not appear in server snapshot");
        QaAssert(QaNodes(_ui).OfType<Label>().Any(l=>l.Text.Contains(message)),"Chat log renders server-echoed message");
        QaAssert(chat.Text==""&&!_ui.TextFocused,"Chat clears and releases keyboard focus after submit");
    }
    private async Task QaEquipment()
    {
        _qaCase="inventory-equip-binding";var blade=QaSelf()!.Inventory.First(i=>i.DefinitionId=="iron_blade");
        QaPress("OpenInventory");await QaFrames(2);QaPress("InventoryItem_"+blade.InstanceId);await QaFrames(2);
        long mark=_qaReplySequence;QaPressText("穿戴装备");await QaReplyAfter(Op.Equip,mark);
        await QaUntil(()=>QaSelf()!.Inventory.Any(i=>i.InstanceId==blade.InstanceId&&i.Equipped),5,"Equip reply did not change snapshot inventory");
        QaAssert(QaSelf()!.Inventory.Count(i=>i.Equipped&&i.Kind=="weapon")==1,"Equip UI swaps exactly one weapon");
        QaAssert(QaNodes(_actors[_selfId]).Count(n=>n.Name=="ServerEquippedWeapon")==1,"Equipped weapon has one presentation attachment");
        await QaCapture("03-inventory");
        mark=_qaReplySequence;QaPressText("卸下装备");await QaReplyAfter(Op.Equip,mark);
        await QaUntil(()=>!QaSelf()!.Inventory.Any(i=>i.Kind=="weapon"&&i.Equipped),5,"Unequip did not update snapshot");
        await QaFrames(2);QaAssert(!QaNodes(_actors[_selfId]).Any(n=>n.Name=="ServerEquippedWeapon"),"Unequipping removes presentation attachment");
        mark=_qaReplySequence;QaPressText("穿戴装备");await QaReplyAfter(Op.Equip,mark);
        await QaUntil(()=>QaSelf()!.Inventory.Any(i=>i.InstanceId==blade.InstanceId&&i.Equipped),5,"Re-equip did not update snapshot");
        QaTap(Key.Escape);await QaFrames(2);QaAssert(!_ui.ModalOpen,"Escape closes inventory");
    }
    private async Task QaMount()
    {
        _qaCase="mount-input-attachment";QaTap(Key.R);await QaUntil(()=>QaSelf()!.Mounted,5,"R mount action did not change server state");await QaFrames(3);
        var anchor=QaNodes(_actors[_selfId]).FirstOrDefault(n=>n.Name=="$mount");
        QaAssert(anchor is not null&&QaNodes(anchor).OfType<MeshInstance3D>().Any(),"Mounted rider is parented under source horse $mount anchor");
        await QaCapture("04-mounted");
        QaTap(Key.R);await QaUntil(()=>!QaSelf()!.Mounted,5,"R dismount action did not change server state");await QaFrames(3);
        QaAssert(!QaNodes(_actors[_selfId]).Any(n=>n.Name=="$mount"),"Dismount frees horse and restores rider parent");
    }
    private async Task QaQuestAndCombat()
    {
        _qaCase="quest-accept-binding";QaPress("OpenJournal");await QaFrames(3);
        var accept=QaFind<Button>("Quest_training");
        QaAssert(accept is not null,"Quest journal exposes a live accept action");long mark=_qaReplySequence;QaPress(accept!);await QaReplyAfter(Op.Quest,mark);
        await QaUntil(()=>QaSelf()!.Quest.Accepted||QaSelf()!.Quests.Any(q=>q.Id=="training"&&q.Accepted),5,"Quest accept did not update authoritative quest");
        QaTap(Key.Escape);await QaFrames(2);
        await QaAcceptLocalHunt();
        _qaCase="target-cast-combat";
        for(int kill=0;kill<3;kill++)
        {
            QaTap(Key.Tab);await QaFrames(2);uint target=_selectedTarget;
            QaAssert(target!=0,"Tab locks a live server monster");
            long deadline=_qaClock.ElapsedMilliseconds+30000;
            while(_snapshot!.Monsters.Any(m=>m.Id==target&&!m.Dead))
            {
                if(_qaClock.ElapsedMilliseconds>deadline)throw new TimeoutException("Skill button did not kill selected target in 30 seconds");
                if(QaSelf()!.Dead)throw new InvalidOperationException("Player died during combat binding scenario");
                await QaSustain();
                var strike=QaFind<Button>("Skill_strike");if(strike is {Disabled:false})QaPress(strike);
                await QaSeconds(.8);
            }
            QaAssert(_qaReplies.Any(r=>r.Opcode==Op.Cast&&r.Success),"Skill button receives authoritative successful cast result");
            QaAssert(_snapshot.Monsters.Single(m=>m.Id==target).Hp==0,"Target death is authoritative");
            _qaCase="loot-pickup-binding";var loot=_snapshot.Loot.OrderBy(l=>Vec3.Distance(l.Position,QaSelf()!.Position)).FirstOrDefault();
            QaAssert(loot is not null&&_loot.ContainsKey(loot.Id),"Server loot produces world loot label");
            if(Vec3.Distance(loot!.Position,QaSelf()!.Position)>_snapshot.Rules.PickupRange*.85f)
            {QaWorldClick(loot.Position);await QaUntil(()=>Vec3.Distance(loot.Position,QaSelf()!.Position)<_snapshot.Rules.PickupRange*.9f,10,"Click approach to loot failed");}
            int gold=QaSelf()!.Gold;QaTap(Key.E);await QaUntil(()=>!_snapshot.Loot.Any(l=>l.Id==loot.Id),5,"E pickup did not remove server loot");
            QaAssert(QaSelf()!.Gold>gold,"Pickup increases authoritative currency");
            await QaFrames(2);QaAssert(!_loot.ContainsKey(loot.Id),"Claimed loot label removed from world");
            _qaCase="target-cast-combat";
        }
        _qaCase="quest-claim-binding";QaPress("OpenJournal");await QaFrames(3);
        var claim=QaFind<Button>("Quest_training");
        QaAssert(claim is not null,"Completed quest exposes claim button");int previousGold=QaSelf()!.Gold;mark=_qaReplySequence;QaPress(claim!);await QaReplyAfter(Op.Quest,mark);
        await QaUntil(()=>QaSelf()!.Quest.Claimed||QaSelf()!.Quests.Any(q=>q.Id=="training"&&q.Claimed),5,"Claim did not persist quest completion");
        QaAssert(QaSelf()!.Gold>previousGold,"Quest claim increases authoritative currency");QaTap(Key.Escape);await QaFrames(2);
        await QaCapture("05-quest-complete");
    }
    private async Task QaDamageAndRevive()
    {
        _qaCase="consumable-use-binding";
        await QaUntil(()=>_snapshot!.Monsters.Any(m=>!m.Dead),15,"No monster respawned for damage scenario");
        var enemy=_snapshot!.Monsters.Where(m=>!m.Dead).OrderBy(m=>Vec3.Distance(m.Position,QaSelf()!.Position)).First();
        QaWorldClick(enemy.Position);await QaUntil(()=>QaSelf()!.Hp<QaSelf()!.MaxHp&&!QaSelf()!.Dead,20,"Monster did not cause authoritative player damage");
        var potion=QaSelf()!.Inventory.First(i=>i.HealHp>0);int count=potion.Quantity;QaPress("OpenInventory");await QaFrames(2);QaPress("InventoryItem_"+potion.InstanceId);await QaFrames(2);
        long mark=_qaReplySequence;QaPressText("使用药品");await QaReplyAfter(Op.UseItem,mark);
        await QaUntil(()=>QaSelf()!.Inventory.First(i=>i.InstanceId==potion.InstanceId).Quantity==count-1,5,"Potion use did not consume one authoritative item");
        QaTap(Key.Escape);await QaFrames(2);
        _qaCase="death-revive-binding";
        await QaUntil(()=>QaSelf()!.Dead,70,"Standing in enemy range did not produce server death");
        QaAssert(_actors[_selfId].Dead,"Actor death animation state follows server");
        QaAssert(QaFind<Button>("Skill_strike")!.Disabled,"Dead player skill button is disabled");
        var revive=QaButtonByText("在营地复活");QaAssert(revive is not null&&revive.IsVisibleInTree(),"Death exposes revive button");await QaCapture("06-death");
        mark=_qaReplySequence;QaPress(revive!);await QaReplyAfter(Op.Revive,mark);
        await QaUntil(()=>!QaSelf()!.Dead&&QaSelf()!.Hp==QaSelf()!.MaxHp,6,"Revive button did not restore server HP");
        await QaFrames(2);QaAssert(!_actors[_selfId].Dead&&!revive!.Visible,"Revive clears dead actor and revive overlay");
        QaAssert(QaSelf()!.InSafeZone,"Revive returns player to safe camp");
    }
    private async Task QaReconnect()
    {
        _qaCase="disconnect-reconnect-ui";uint id=_selfId;int gold=QaSelf()!.Gold;
        _connection.Disconnect();await QaUntil(()=>_ui.ModalOpen,4,"Disconnect notice did not open reconnect modal");
        QaPressText("重新连接并恢复角色");await QaUntil(()=>_connection.Connected&&!_ui.ModalOpen&&QaSelf()?.Id==id,10,"Reconnect button did not resume selected character");
        await QaSeconds(.3);QaAssert(QaSelf()!.Gold==gold,"Session resume preserves authoritative currency");
        _qaCase="logout-login-ui";QaPressText("退出");await QaUntil(()=>_ui.Page=="login"&&_snapshot is null,5,"Logout did not clear world snapshot");
        QaAssert(!_world.Visible&&_actors.Count==0,"Logout hides world and clears actor presentation");
        _qaAuthSucceeded=false;QaFill("Username",_qaUsername);QaFill("Password",_qaPassword);QaPress("LoginButton");
        await QaUntil(()=>_qaAuthSucceeded&&_ui.Page=="characters",10,"Login UI did not reauthenticate local account");
        QaPress("SelectCharacter_"+id);await QaUntil(()=>QaSelf()?.Id==id&&_world.Visible,15,"Reselect after login did not restore world");
        QaAssert(QaSelf()!.Gold==gold,"Logout/password login preserves currency");
    }
    private async Task QaAdditionalViews()
    {
        _qaCase="extended-ui-contracts";
        foreach(var name in new[]{"OpenTravel","OpenSkills","OpenCrafting","OpenShop"})
        {
            var button=QaFind<Button>(name);if(button is null){QaSkip(name,"Feature UI has not been integrated");continue;}
            QaPress(button);await QaFrames(3);QaAssert(_ui.ModalOpen,name+" opens modal view");
            QaTap(Key.Escape);await QaFrames(2);QaAssert(!_ui.ModalOpen,name+" closes via Escape");
        }
        QaSkip("travel-purchase-forge-dungeon-social-transactions","Extended transaction scenarios are pending stable integrated UI/server contracts; opening views alone does not validate transactions");
    }
    private async Task QaSaveCheckpoint()
    {
        _qaCase="save-restart-checkpoint";
        if(!QaSelf()!.Mounted){QaTap(Key.R);await QaUntil(()=>QaSelf()!.Mounted,5,"Could not mount before checkpoint");}
        await QaUntil(()=>!QaSelf()!.Moving,5,"Player must be stopped before checkpoint");
        var p=QaSelf()!;var saved=new QaSavedState(_qaUsername,p.Id,p.Name,p.MapId,p.Level,p.Experience,p.Gold,p.Position,p.Mounted,p.Inventory,p.Quests,p.Quest);
        System.IO.File.WriteAllText(System.IO.Path.Combine(_qaOutput,"checkpoint.json"),JsonSerializer.Serialize(saved,new JsonSerializerOptions{WriteIndented=true}));
        QaPressText("退出");await QaUntil(()=>_ui.Page=="login",5,"Checkpoint logout did not complete");await QaSeconds(.5);
        QaAssert(true,"Checkpoint written without password or session token; runner must restart the server and verify");
    }
    private async Task QaVerifyRestart()
    {
        _qaCase="persistence-login-after-server-restart";
        var saved=JsonSerializer.Deserialize<QaSavedState>(System.IO.File.ReadAllText(System.IO.Path.Combine(_qaOutput,"checkpoint.json")))??throw new InvalidDataException("Missing checkpoint");
        if(saved.Username!=_qaUsername)throw new InvalidOperationException("Runner must preserve the same disposable account environment across restart");
        QaFill("Username",_qaUsername);QaFill("Password",_qaPassword);QaPress("LoginButton");await QaUntil(()=>_qaAuthSucceeded&&_ui.Page=="characters",10,"Password login failed after restart");
        QaAssert(_qaCharacters.Count==4,"All four body/gender characters survive server restart");QaPress("SelectCharacter_"+saved.CharacterId);
        await QaUntil(()=>QaSelf()?.Id==saved.CharacterId&&_world.Visible,20,"Persisted character failed to enter after restart");var p=QaSelf()!;
        QaAssert(p.Name==saved.CharacterName&&p.MapId==saved.MapId,"Character identity and map persisted");
        QaAssert(p.Level==saved.Level&&p.Experience==saved.Experience&&p.Gold==saved.Gold,"Level, XP and currency persisted exactly");
        QaAssert(Vec3.Distance(p.Position,saved.Position)<.05f&&p.Mounted==saved.Mounted,"Stopped position and mount state persisted");
        QaAssert(JsonSerializer.Serialize(p.Inventory)==JsonSerializer.Serialize(saved.Inventory),"Inventory quantities/equipment/upgrade state persisted exactly");
        QaAssert(JsonSerializer.Serialize(p.Quest)==JsonSerializer.Serialize(saved.Quest)&&JsonSerializer.Serialize(p.Quests)==JsonSerializer.Serialize(saved.Quests),"Quest progress and claim state persisted exactly");
        await QaWorldBindings();await QaVerifyPhaseTwoPersistence();await QaCapture("07-restarted-world");
        QaPressText("退出");await QaUntil(()=>_ui.Page=="login",5,"Post-restart logout failed");
    }
    private PlayerState? QaSelf()=>_snapshot?.Players.FirstOrDefault(p=>p.Id==_selfId);
    private static IEnumerable<Node> QaNodes(Node root)
    {yield return root;foreach(var child in root.GetChildren())foreach(var node in QaNodes(child))yield return node;}
    private T? QaFind<T>(string name) where T:Node=>QaNodes(_ui).OfType<T>().FirstOrDefault(n=>n.Name==name&&(! (n is Control c)||c.IsVisibleInTree()));
    private Button? QaButtonByText(string text)=>QaNodes(_ui).OfType<Button>().FirstOrDefault(b=>b.IsVisibleInTree()&&b.Text==text);
    private void QaFill(string name,string value)
    {var line=QaFind<LineEdit>(name)??throw new InvalidOperationException("Missing LineEdit: "+name);line.Text=value;line.EmitSignal(LineEdit.SignalName.TextChanged,value);}
    private void QaPress(string name)=>QaPress(QaFind<Button>(name)??throw new InvalidOperationException("Missing button: "+name));
    private void QaPressText(string text)=>QaPress(QaButtonByText(text)??throw new InvalidOperationException("Missing button text: "+text));
    private void QaPress(Button button)
    {if(!button.IsVisibleInTree()||button.Disabled)throw new InvalidOperationException("Button unavailable: "+button.Name);GetViewport().GuiReleaseFocus();button.EmitSignal(BaseButton.SignalName.Pressed);}
    private void QaInputKey(Key key,bool pressed)
    {Input.ParseInputEvent(new InputEventKey{PhysicalKeycode=key,Keycode=key,Pressed=pressed});}
    private void QaTap(Key key){GetViewport().GuiReleaseFocus();QaInputKey(key,true);QaInputKey(key,false);}
    private void QaWorldClick(Vec3 target)
    {
        GetViewport().GuiReleaseFocus();
        var pos=_camera.UnprojectPosition(new Vector3(target.X,0,-target.Z));
        // Invoke both production callbacks for press and release so the source click
        // gesture observes the same complete event pair. This is not a desktop mouse test.
        foreach(bool pressed in new[]{true,false})
        {
            var input=new InputEventMouseButton{ButtonIndex=MouseButton.Right,Pressed=pressed,Position=pos,GlobalPosition=pos};
            _Input(input);_UnhandledInput(input);
        }
    }
    private async Task QaReplyAfter(ushort op,long after,bool success=true)
    {
        await QaUntil(()=>_qaReplies.Any(r=>r.Sequence>after&&r.Opcode==op),8,"No server reply for UI opcode "+op);
        var result=_qaReplies.First(r=>r.Sequence>after&&r.Opcode==op);
        QaAssert(result.Success==success,"Server result for UI opcode "+op+(result.Success?" succeeded":" rejected: "+result.Error));
    }
    private async Task QaUntil(Func<bool> condition,double seconds,string failure)
    {
        long stop=_qaClock.ElapsedMilliseconds+(long)(seconds*1000);
        while(!condition())
        {if(_qaFinished)throw new OperationCanceledException("QA ended");if(_qaClock.ElapsedMilliseconds>stop)throw new TimeoutException(failure);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    }
    private async Task QaFrames(int count){for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private async Task QaSeconds(double seconds){long stop=_qaClock.ElapsedMilliseconds+(long)(seconds*1000);await QaUntil(()=>_qaClock.ElapsedMilliseconds>=stop,seconds+2,"Frame timer stalled");}
    private void QaAssert(bool ok,string detail){QaRecord(_qaCase,ok,detail);if(!ok)throw new InvalidOperationException(detail);}
    private void QaRecord(string name,bool ok,string detail)
    {_qaChecks.Add(new(name,ok?"pass":"fail",detail,Math.Round(_qaClock.Elapsed.TotalSeconds,3)));GD.Print("QA_"+(ok?"PASS ":"FAIL ")+name+": "+detail);}
    private void QaSkip(string name,string detail){_qaChecks.Add(new(name,"not_run",detail,Math.Round(_qaClock.Elapsed.TotalSeconds,3)));GD.Print("QA_NOT_RUN "+name+": "+detail);}
    private async Task QaCapture(string label)
    {
        if(DisplayServer.GetName()=="headless"){QaSkip("screenshot-"+label,"Headless display has no rendered viewport; visual correctness is not claimed");return;}
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        string path=System.IO.Path.Combine(_qaOutput,_qaPhase+"-"+label+".png");var error=GetViewport().GetTexture().GetImage().SavePng(path);
        QaAssert(error==Error.Ok,"Engine viewport screenshot saved: "+label);_qaScreenshots.Add(System.IO.Path.GetFileName(path));
    }
    private void QaFinish()
    {
        if(_qaFinished)return;_qaFinished=true;
        foreach(var key in new[]{Key.W,Key.A,Key.S,Key.D,Key.Up,Key.Left,Key.Down,Key.Right})QaInputKey(key,false);
        if(_qaMapTour)QaTourFinish();
        if(_qaNative)QaNativeFinish();
        bool ok=_qaChecks.All(c=>c.Status!="fail");
        var report=new{suite="jianxia2-client-ui-v1",phase=_qaPhase,passed=ok,checks=_qaChecks,elapsedSeconds=Math.Round(_qaClock.Elapsed.TotalSeconds,3),
            inputMethod=_qaNative?"Real Godot Input.ParseInputEvent mouse press/release through source UI and world; setup travel/walk use ordinary authoritative TCP requests; local test LineEdit text assignment; not manual desktop CUA":"Synthetic in-engine Button/LineEdit signals, Godot physical-key InputEvents, production _UnhandledInput mouse callback; not manual desktop CUA",
            display=DisplayServer.GetName(),screenshots=_qaScreenshots,authoritativeReplies=_qaReplySequence,
            limitations=new[]{"Headless runs do not establish rendered image quality","No original remote service contacted","Phase exercise alone does not establish restart persistence","Unlisted or not_run features are unverified"}};
        try{System.IO.File.WriteAllText(System.IO.Path.Combine(_qaOutput,"results-"+_qaPhase+".json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));}
        catch(Exception e){GD.Print("QA_REPORT_WRITE_FAILED "+e.GetType().Name);ok=false;}
        GD.Print($"QA_SUITE {(ok?"PASS":"FAIL")} {_qaPhase}; assertions={_qaChecks.Count(c=>c.Status=="pass")}; not_run={_qaChecks.Count(c=>c.Status=="not_run")}");
        _qaPeer?.Dispose();_qaPeer=null;_=QuitCleanlyAsync(ok?0:1);
    }
}
