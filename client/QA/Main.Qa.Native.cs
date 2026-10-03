using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.UI;
using System.Text.Json;

namespace Jianxia2.Client;

/// <summary>
/// Opt-in rendered native-data smoke acceptance. Every gameplay response comes
/// from the standalone TCP server. No position, health, quest or actor is injected.
/// Screenshots/video frames are automated test captures, not performance claims.
/// </summary>
public partial class Main
{
    private bool _qaNative;
    private QaEngineLogger? _qaNativeLogger;
    private readonly List<object> _qaNativeFrames=[];
    private NpcDialogue? _qaNativeDialogue;
    private void QaNativeObserve(Packet p)
    {if(_qaNative&&p.Opcode==Op.NpcDialogue)_qaNativeDialogue=p.Json<NpcDialogue>();}

    private async Task QaNativeClick(string name)
    {
        var button=QaFind<Button>(name)??throw new InvalidOperationException("Missing source button: "+name);
        QaAssert(button.IsVisibleInTree()&&!button.Disabled,"Source button enabled: "+name);
        await QaNativePointer(button.GetGlobalTransformWithCanvas()*(button.Size*.5f));
    }
    private async Task QaNativePointer(Vector2 position,MouseButton button=MouseButton.Left,Vector2? release=null)
    {
        GetViewport().GuiReleaseFocus();
        // Input.parse_input_event expects window/screen coordinates. The source
        // Controls and Camera3D.UnprojectPosition use logical viewport coordinates.
        // https://docs.godotengine.org/en/stable/tutorials/2d/2d_transforms.html
        var transform=GetViewport().GetScreenTransform();
        var end=transform*(release??position);position=transform*position;
        Input.ParseInputEvent(new InputEventMouseMotion{Position=position,GlobalPosition=position});
        Input.ParseInputEvent(new InputEventMouseButton{Position=position,GlobalPosition=position,ButtonIndex=button,Pressed=true});
        await QaFrames(2);
        Input.ParseInputEvent(new InputEventMouseMotion{Position=end,GlobalPosition=end,Relative=end-position});
        Input.ParseInputEvent(new InputEventMouseButton{Position=end,GlobalPosition=end,ButtonIndex=button,Pressed=false});
        await QaFrames(3);
    }
    private async Task QaNativeRequest(ushort op,object request)
    {
        long mark=_qaReplySequence;await _connection.SendAsync(op,request);await QaReplyAfter(op,mark);
    }
    private async Task QaNativeWalk(Vec3 target,double timeout=150)
    {
        await QaNativeRequest(Op.Move,new MoveRequest{Target=target});
        await QaUntil(()=>QaSelf()is {} p&&!p.Moving&&Vec3.Distance(p.Position,target)<.15f,timeout,"Native path did not reach setup destination");
        await QaSeconds(.4);
    }
    private async Task QaRunNative()
    {
        _qaNativeLogger=new QaEngineLogger{MaximumEntries=100};OS.AddLogger(_qaNativeLogger);
        _qaCase="native-renderer-guard";
        QaAssert(DisplayServer.GetName()!="headless","Native visual acceptance requires an actual rendered viewport");
        GD.Print("QA_NATIVE_VIEWPORT logical="+GetViewport().GetVisibleRect().Size+" pixels="+GetViewport().GetTexture().GetSize()+" screenTransform="+GetViewport().GetScreenTransform());
        await QaCapture("01-original-login");
        _qaCase="native-original-login-pointer";
        await QaNativeClick("RegisterButton");
        QaFill("RegistrationUsername",_qaUsername);QaFill("RegistrationPassword",_qaPassword);
        await QaNativeClick("RegisterConfirmButton");
        await QaUntil(()=>_qaAuthSucceeded&&_ui.Page=="characters",15,"Source registration pointer did not produce TCP AuthResult");
        QaAssert(_ui.UnityRuntimeEnabled&&_qaCharacters.Count==0,"Native mode arrives before character creation; fresh account empty");
        await QaCapture("02-original-role-create");
        QaFill("CharacterName","源验"+Guid.NewGuid().ToString("N")[..8]);
        await QaNativeClick("CreateCharacterButton");
        await QaUntil(()=>_qaCharacters.Count==1,10,"Source creation pointer did not create native role");
        await QaNativeClick("SelectCharacter_"+_qaCharacters[0].Id);
        await QaCapture("03-original-role-selector");
        await QaNativeClick("EnterSelectedCharacter");
        await QaUntil(()=>QaSelf()is not null&&!_mapLoading&&_ui.Page=="world"&&_world.Visible,90,"Original native world failed to load");
        _qaCase="native-original-player-and-birth";
        var start=QaSelf()!;
        QaAssert(start.NativeRoleId==1011&&start.MapId==10001,"Server supplied original role1011/map1");
        QaAssert(Vec3.Distance(start.Position,new(-21.2317009f,0,-29.5210896f))<.0001f,"Original player birth retained");
        QaAssert(start.BodyModels.Select(x=>x.ModelId).SequenceEqual(new uint[]{1135,1136,1137,1138}),"Four original body-part IDs retained");
        QaAssert(QaNodes(_actors[_selfId]).OfType<MeshInstance3D>().Count()>=4,"Actual original four-part player mesh instantiated");
        QaAssert(!QaNodes(_actors[_selfId]).OfType<Label3D>().Any(),"Native actor contains no invented floating label");
        QaAssert(_snapshot!.Npcs.Count==3&&_snapshot.Npcs.All(n=>_actors.ContainsKey(n.Id)),"All three native starter NPCs instantiated");
        await QaSeconds(1);await QaCapture("04-original-starter-world");
        await QaNativeMovement();
        await QaNativeQuest1201();
        // Travel is the explicitly labelled development inspection service. It is
        // not claimed as restored original portal/UI behavior.
        _qaCase="native-inspection-travel";
        await QaNativeWalk(start.Position);
        await QaNativeRequest(Op.Travel,new TravelRequest{MapId=10025});
        await QaUntil(()=>_snapshot?.MapId==10025&&!_mapLoading&&_actors.Count>=66,90,"Quanzhou native population failed to load");
        QaAssert(_snapshot!.Npcs.Count==65,"All65 original Quanzhou spawns received through TCP");
        QaAssert(_snapshot.Npcs.Select(n=>n.Id).Distinct().Count()==65&&_snapshot.Npcs.Select(n=>n.SourceKey).Distinct().Count()==65,"No duplicate native spawn ID/source key");
        foreach(var npc in _snapshot.Npcs)
        {
            QaAssert(_actors.TryGetValue(npc.Id,out var actor)&&QaNodes(actor).OfType<MeshInstance3D>().Any(),"Native spawn has original mesh: "+npc.Id);
            QaAssert(!QaNodes(_actors[npc.Id]).OfType<Label3D>().Any(),"Native spawn has no invented label: "+npc.Id);
        }
        var report=new List<object>();
        foreach(uint id in new uint[]{24849,24834,24883})
        {
            _qaCase="native-npc-"+id;
            var npc=_snapshot.Npcs.Single(n=>n.Id==id);
            var before=QaSelf()!.Position;
            if(Vec3.Distance(before,npc.Position)>npc.InteractionRadius+1)
            {
                long mark=_qaReplySequence;await _connection.SendAsync(Op.Interact,new InteractRequest{NpcId=id});await QaReplyAfter(Op.Interact,mark,false);
                QaAssert(_qaReplies.Last(r=>r.Opcode==Op.Interact).Error=="out_of_range","Server rejects distant original NPC interaction");
            }
            // Ordinary server path request is setup. The following small local
            // press/release test is the separate actual click-navigation proof.
            var approach=npc.Position;
            foreach(var offset in new[]{new Vector2(-2,0),new Vector2(2,0),new Vector2(0,-2),new Vector2(0,2)})
            {var candidate=new Vec3(npc.Position.X+offset.X,npc.Position.Y,npc.Position.Z+offset.Y);if(_map!.IsWalkable(new(candidate.X,candidate.Z))){approach=candidate;break;}}
            await QaNativeWalk(approach);
            _ui.CloseModal();await QaSeconds(.5);
            var actor=_actors[id];var animation=QaNodes(actor).OfType<AnimationPlayer>().FirstOrDefault();
            QaAssert(animation is not null&&animation.IsPlaying(),"NPC original idle is actually playing");
            var skeletons=QaNodes(actor).OfType<Skeleton3D>().ToArray();
            var poses=skeletons.Select(s=>Enumerable.Range(0,s.GetBoneCount()).Select(s.GetBonePose).ToArray()).ToArray();
            await QaSeconds(.37);
            bool changed=skeletons.Select((s,i)=>Enumerable.Range(0,s.GetBoneCount()).Any(b=>s.GetBonePose(b)!=poses[i][b])).Any(x=>x);
            QaAssert(changed,"NPC idle changes actual skeleton pose over time");
            await QaCapture("npc-"+id+"-"+npc.ModelResource);
            await QaNativeRecordIdle(id,24);
            if(Vec3.Distance(QaSelf()!.Position,npc.Position)>npc.InteractionRadius*.8f)await QaNativeWalk(npc.Position);
            _qaNativeDialogue=null;
            await _connection.SendAsync(Op.Interact,new InteractRequest{NpcId=id});
            await QaUntil(()=>_qaNativeDialogue?.NpcId==id,8,"Original NPC interaction did not produce dialogue");
            QaAssert(_qaNativeDialogue!.Title==npc.Name,"NPC dialogue source identity matches rendered spawn");
            report.Add(new{npc.Id,npc.SourceEntryId,npc.SourceKey,npc.Name,npc.ModelId,npc.ModelPath,npc.DefaultAnimation,npc.HeadingDegrees,npc.Position,npc.LeftProp,npc.RightProp,clip=animation!.CurrentAnimation,idlePoseChanged=changed});
            _ui.CloseModal();
        }
        System.IO.File.WriteAllText(System.IO.Path.Combine(_qaOutput,"native-npc-evidence.json"),JsonSerializer.Serialize(new{automatedTest=true,serverMode=_snapshot.RuntimeMode,sourceCommit="10997606fbcb870f23762487239e6a5fa9f7db72",npcs=report},new JsonSerializerOptions{WriteIndented=true}));
        System.IO.File.WriteAllText(System.IO.Path.Combine(_qaOutput,"native-frame-timestamps.json"),JsonSerializer.Serialize(new{automatedRenderedSampling=true,nominalOutputFramesPerSecond=8,productionBenchmark=false,frames=_qaNativeFrames},new JsonSerializerOptions{WriteIndented=true}));
        QaSkip("native-active-combat-vfx","Not part of this NPC/1201/UI rendered checkpoint; separate authoritative combat and lifecycle acceptance required");
    }
    private async Task QaNativeOpenNpc(uint id)
    {
        _qaNativeDialogue=null;_ui.CloseModal();await QaFrames(3);
        await QaNativePointer(_camera.UnprojectPosition(_actors[id].Position));
        await QaUntil(()=>_qaNativeDialogue?.NpcId==id,8,"Actual world NPC click did not open expected source dialogue");
        await QaFrames(3);
    }
    private async Task QaNativeReadDialogue()
    {
        int advances=0;
        while(_ui.SourceDialogueRemaining>0)
        {
            if(++advances>20)throw new InvalidOperationException("Unexpected source dialogue length");
            for(int wheel=0;QaFind<Button>("DialogueNext")is {Disabled:true};wheel++)
            {
                if(wheel>60)throw new InvalidOperationException("Original dialogue cannot be fully scrolled");
                var scroll=QaFind<SourceScrollRegion>("DialogueTextScroll")??throw new InvalidOperationException("Source dialogue scroll missing");
                await QaNativePointer(scroll.GetGlobalTransformWithCanvas()*(scroll.Size*.5f),MouseButton.WheelDown);
            }
            await QaNativeClick("DialogueNext");
        }
    }
    private async Task QaNativeQuest1201()
    {
        _qaCase="native-original-quest1201-ui";
        var publisher=_snapshot!.Npcs.Single(n=>n.Id==13154);var verifier=_snapshot.Npcs.Single(n=>n.Id==13420);
        await QaNativeWalk(publisher.Position);await QaNativeOpenNpc(publisher.Id);
        QaAssert(_ui.SourceDialogueRemaining==4,"Original publisher dialogue has all four source lines");
        await QaCapture("05-original-quest-dialogue");
        await QaNativeReadDialogue();await QaNativeClick("NpcQuest_1201");
        await QaCapture("06-original-task-accept");
        await QaNativeClick("TaskAccept_1201");
        await QaUntil(()=>QaSelf()!.Quests.Single(q=>q.NativeQuestId==1201).Accepted,8,"Original task accept pointer did not persist server acceptance");
        QaAssert(QaSelf()!.NativeExperience==0,"Accepting does not grant source reward early");
        _ui.CloseModal();await QaNativeWalk(verifier.Position);await QaNativeOpenNpc(verifier.Id);
        QaAssert(_ui.SourceDialogueRemaining==1&&_qaNativeDialogue!.TalkQuestId==1201,"Actual verifier dialogue binds source TalkNPC1201");
        await QaNativeClick("CloseDialogue");await QaSeconds(.2);
        QaAssert(QaSelf()!.Quests.Single(q=>q.NativeQuestId==1201).Progress==0,"Closing original dialogue does not consume its completion challenge");
        await QaNativeOpenNpc(verifier.Id);await QaNativeReadDialogue();
        await QaUntil(()=>QaSelf()!.Quests.Single(q=>q.NativeQuestId==1201).Progress==1,8,"Original dialogue final advance did not yield authoritative progress");
        QaAssert(QaSelf()!.NativeExperience==0,"Finished talk still requires separate claim");
        await QaNativeClick("NpcQuest_1201");await QaCapture("07-original-task-claim");
        await QaNativeClick("TaskClaim_1201");
        await QaUntil(()=>QaSelf()!.Quests.Single(q=>q.NativeQuestId==1201).Claimed,8,"Original claim pointer did not persist reward");
        QaAssert(QaSelf()!.NativeExperience==70&&QaSelf()!.Gold==0,"Exact original Exp70, no fabricated gold");
        await QaNativeClick("OpenJournal");await QaNativeClick("QuestRow_1201");await QaCapture("08-original-quest-completed");
        _ui.CloseModal();await QaFrames(3);
    }
    private void QaNativeFinish()
    {
        if(_qaNativeLogger is null)return;
        var logger=_qaNativeLogger;
        if(logger.TotalErrors>0)QaRecord("native-engine-errors",false,$"Actual renderer reported {logger.TotalErrors} errors; first100 diagnostics preserved");
        else QaRecord("native-engine-errors",true,"No engine errors during native visual scenario");
        System.IO.File.WriteAllText(System.IO.Path.Combine(_qaOutput,"native-engine-diagnostics.json"),JsonSerializer.Serialize(new{logger.TotalErrors,logger.TotalWarnings,maximumCaptured=logger.MaximumEntries,entries=logger.Entries.ToArray()},new JsonSerializerOptions{WriteIndented=true}));
        OS.RemoveLogger(logger);logger.Dispose();_qaNativeLogger=null;
    }
    private async Task QaNativeRecordIdle(uint npcId,int count)
    {
        string dir=System.IO.Path.Combine(_qaOutput,"native-idle-frames");System.IO.Directory.CreateDirectory(dir);
        for(int i=0;i<count;i++)
        {
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            string file=$"frame-{_qaNativeFrames.Count:D4}.png";
            using var img=GetViewport().GetTexture().GetImage();
            if(img.SavePng(System.IO.Path.Combine(dir,file))!=Error.Ok)throw new IOException("Native idle capture failed");
            _qaNativeFrames.Add(new{file,npcId,elapsedSeconds=_qaClock.Elapsed.TotalSeconds,serverTick=_snapshot!.Tick,actualClip=QaNodes(_actors[npcId]).OfType<AnimationPlayer>().First().CurrentAnimation});
            await QaSeconds(.125);
        }
    }
    private async Task QaNativeMovement()
    {
        _qaCase="native-release-click-path";
        var before=QaSelf()!.Position;Vec3? chosen=null;
        foreach(var delta in new[]{new Vector2(1,0),new Vector2(-1,0),new Vector2(0,1),new Vector2(0,-1)})
        {var point=new Vec3(before.X+delta.X,0,before.Z+delta.Y);if(_map!.IsWalkable(new(point.X,point.Z))){chosen=point;break;}}
        QaAssert(chosen.HasValue,"A nearby native nav click target exists");
        var target=chosen!.Value;var screen=GetViewport().GetScreenTransform()*_camera.UnprojectPosition(new(target.X,0,-target.Z));
        GetViewport().GuiReleaseFocus();
        Input.ParseInputEvent(new InputEventMouseMotion{Position=screen,GlobalPosition=screen});
        Input.ParseInputEvent(new InputEventMouseButton{Position=screen,GlobalPosition=screen,ButtonIndex=MouseButton.Left,Pressed=true});
        await QaSeconds(.3);
        QaAssert(Vec3.Distance(before,QaSelf()!.Position)<.01f,"Mouse press alone does not start movement");
        Input.ParseInputEvent(new InputEventMouseButton{Position=screen,GlobalPosition=screen,ButtonIndex=MouseButton.Left,Pressed=false});
        await QaUntil(()=>Vec3.Distance(QaSelf()!.Position,target)<.2f,8,"Release click did not follow server native path");
        await QaUntil(()=>!QaSelf()!.Moving,5,"Release-click path did not settle");
        await QaSeconds(.4);var stopped=QaSelf()!.Position;
        screen=_camera.UnprojectPosition(new(target.X+1,0,-target.Z));
        var transformedEnd=GetViewport().GetScreenTransform().AffineInverse()*(GetViewport().GetScreenTransform()*screen+new Vector2(17,0));
        await QaNativePointer(screen,MouseButton.Left,transformedEnd);
        await QaSeconds(.3);
        QaAssert(Vec3.Distance(stopped,QaSelf()!.Position)<.01f,"17-physical-pixel drag is not a click destination");
    }
}
