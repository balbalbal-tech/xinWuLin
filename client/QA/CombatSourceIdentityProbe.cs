using Godot;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// Actual Host service-produced skill pages feed the original Client converter,
// whole-book gate, learned capability and strict five-argument receipt path.
// Field state and movement are actual service outputs. Only cast replies below
// are explicitly synthetic to deterministically exercise the engine. No TCP claim.
public partial class CombatSourceIdentityProbe : Node3D
{
    private readonly List<string> _checks=[];
    private readonly List<object> _observations=[];
    private readonly List<object> _attempts=[];
    private readonly List<object> _groups=[];
    private readonly List<string> _failures=[];
    private string? _group;
    private int _checkpoint;
    private void Checkpoint(string phase)
    {
        if (!_outputOwned) return;
        string path=Path.Combine(_output,$"diagnostic-{++_checkpoint:D3}.json");
        using var file=new FileStream(path,FileMode.CreateNew,System.IO.FileAccess.Write,FileShare.Read);
        JsonSerializer.Serialize(file,new{phase,group=_group,inputSha256=_inputSha,assertions=_checks,attempts=_attempts,
            observations=_observations,groups=_groups,failures=_failures},new JsonSerializerOptions{WriteIndented=true});
        file.Flush(true);
    }
    private async Task Group(string name,Func<Task> action)
    {
        _group=name;int startFailures=_failures.Count,firstView=_views.Count;string? error=null;
        try { await action(); }
        catch(Exception e){error=e.ToString();_failures.Add(name+":"+error);}
        finally
        {
            try{foreach(var v in _views.Skip(firstView))if(GodotObject.IsInstanceValid(v)){v.QaClearCombatVisual();v.QueueFree();}
                await Frame();await Frame();
                if(_views.Skip(firstView).Any(GodotObject.IsInstanceValid))throw new InvalidDataException("group_views_not_released");}
            catch(Exception e){error??=e.ToString();_failures.Add(name+":cleanup:"+e);}
            _groups.Add(new{name,passed=_failures.Count==startFailures,error});Checkpoint("group_finished");_group=null;
        }
    }
    private void Observe(string phase,int skill,AdventureView view,CombatTestVisualResult result)
    {
        var adapter=view.QaVisualAdapter!;var target=view.QaVisualTarget(105001);var camera=GetViewport().GetCamera3D();
        _observations.Add(new{phase,group=_group,skill,sourceClientSkillId=result.Receipt.SourceClientSkillId,
            clip=view.Player!.CurrentClip,result.Diagnostic,result.Coverage,result.CastPlayed,result.ImpactPlayed,
            result.TargetReactionPlayed,result.TargetDeathPlayed,result.DamageTextShown,result.MissTextShown,
            result.TargetFeedbackDiagnostic,result.CasterCastRetired,adapterDiagnostic=adapter.Diagnostic,
            adapter.ChantCount,adapter.ImpactCount,adapter.HurtCount,adapter.DeathCount,adapter.DamageTextCount,
            adapter.ActiveVisualCount,adapter.ActiveFeedbackTextCount,casterModel=view.Player.ModelPath,
            targetModel=target.ModelPath,targetClip=target.CurrentClip,target.Dead,
            targetPosition=new[]{target.GlobalPosition.X,target.GlobalPosition.Y,target.GlobalPosition.Z},
            cameraPosition=camera is null?null:new[]{camera.GlobalPosition.X,camera.GlobalPosition.Y,camera.GlobalPosition.Z},
            viewportSize=new[]{GetViewport().GetVisibleRect().Size.X,GetViewport().GetVisibleRect().Size.Y}});
        Checkpoint("observed_"+phase);
    }
    private readonly List<AdventureView> _views=[];
    private readonly List<byte[]> _pagePayloads=[];
    private int _nonce;
    private string _output="",_inputSha="",_session="";
    private bool _outputOwned;
    private AdventureMovementState _movement=null!;
    private void Check(bool value,string label)
    {
        _attempts.Add(new{group=_group,label,passed=value});
        if(!value){_failures.Add(label);Checkpoint("assertion_failed");
            if(_group is null)throw new InvalidDataException(label);return;}
        _checks.Add(label);GD.Print("PASS COMBAT_SOURCE_IDENTITY "+label);
    }
    private async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
    private async Task Wait(double seconds)
    {ulong start=Time.GetTicksMsec();while(Time.GetTicksMsec()-start<seconds*1000)await Frame();}
    private static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    private static byte[] Bounded(string path,int max)
    {using var f=File.OpenRead(path);if(f.Length>max)throw new InvalidDataException("input_bound");using var m=new MemoryStream();var b=new byte[65536];int n;while((n=f.Read(b,0,b.Length))>0){if(m.Length+n>max)throw new InvalidDataException("input_grew");m.Write(b,0,n);}return m.ToArray();}
    private (CombatTestState State,IReadOnlyList<CombatTestSkillView> Skills) ReadBook(int? replacementSource=null,bool replace=false)
    {
        var buffer=new CombatTestSkillPageBuffer();CombatTestState? first=null;
        foreach(byte[] original in _pagePayloads)
        {
            if(!CombatTestEnvelope.TryReply(new Packet(CombatTestOp.Reply,original),out var reply)||!reply.Accepted||!reply.Saved||reply.WasReplay||reply.State is not {} state)
                throw new InvalidDataException("actual_host_page_decode");
            if(replace)
            {
                // Negative-only mutation of the actual page, after preserving its original bytes.
                var changed=reply with{State=state with{Skills=state.Skills.Select(s=>s.SkillId==39?s with{SourceClientSkillId=replacementSource}:s).ToArray()}};
                if(!CombatTestEnvelope.TryReply(new Packet(CombatTestOp.Reply,WireJson.Encode(changed)),out reply))throw new InvalidDataException("negative_wire_decode");
                state=reply.State!;
            }
            first??=state;
            if(!buffer.Observe(new(state.CharacterId,state.Generation,_session,state.SkillCatalogSha256,state.LearnedSkillsSha256,
                state.SkillPage,state.SkillPageCount,state.LearnedSkillCount,state.Skills.Select(BusinessMain.QaSourceIdentitySkillView).ToArray())))
                throw new InvalidDataException("whole_page_buffer");
        }
        if(first is null||buffer.Complete is not {} complete||buffer.ReceivedPages!=first.SkillPageCount||complete.Count!=first.LearnedSkillCount)
            throw new InvalidDataException("incomplete_actual_host_pages");
        var book=new CombatTestSkillBook();
        if(!book.Observe(new(first.CharacterId,first.Generation,first.Revision,_session,true,0,complete)))throw new InvalidDataException("original_skill_book");
        return(first,book.Snapshot!.Skills);
    }
    private static CombatTestLearnedExecutionSkill[] Learned(IReadOnlyList<CombatTestSkillView> skills)=>skills.Select(s=>new CombatTestLearnedExecutionSkill(
        s.SkillId,s.Level,s.MaximumExecutableLevel,s.Supported,s.Passive,s.ExecutionKind,s.WeaponRequirementMask,s.SourceClientSkillId)).ToArray();
    private CombatTestState ActualField(CombatTestState page)
    {
        if(page.Map!=105||page.Combat is null||_movement.GsMap!=105||_movement.CharacterId!=page.CharacterId||
            _movement.CharacterGeneration!=page.Generation||_movement.Session!=_session||!_movement.Saved)
            throw new InvalidDataException("actual_host_field_identity");
        return page;
    }
    private AdventureView View(CombatTestState state,AdventureMovementState movement,string map)
    {
        var v=new AdventureView();AddChild(v);_views.Add(v);v.QaBeginCombatVisual(movement,1,map);
        var read=new CombatTestReply{RequestId=new string('a',32),RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,State=state};
        if(!v.QaCombatVisualReplyLearned(read,null,movement,1,map,v.LoadEpoch,null,true))throw new InvalidDataException("actual_field_baseline");
        var camera=GetViewport().GetCamera3D()??throw new InvalidDataException("source_fixture_camera");
        camera.GlobalPosition=v.QaVisualTarget(105001).GlobalPosition+new Vector3(0,14,0);
        return v;
    }
    private (CombatTestActionRequest Request,CombatTestReply Reply) Cast(CombatTestState before,AdventureMovementState movement,int skill,
        bool miss=false,bool lethal=false,long targetId=105001)
    {
        var old=before.Combat!;var target=old.Monsters.Single(m=>m.EntityId==targetId);string nonce=(++_nonce).ToString("x32");
        var q=new CombatTestActionRequest{RequestId=nonce,OperationId=nonce,Action="cast-skill",Generation=before.Generation,
            ExpectedActorRevision=before.ActorRevision,ExpectedPlayerRevision=before.PlayerRevision,ExpectedTestRevision=before.Revision,
            MovementSession=movement.Session,CombatEpoch=old.Epoch,SkillId=skill,SkillLevel=1,TargetId=target.EntityId,
            TargetGeneration=target.Generation,ExpectedTargetRevision=target.Revision};
        int hp=lethal?0:miss?target.Hp:target.Hp-25,mana=before.Mana-1;
        var events=new List<CombatTestCombatEvent>();
        void Add(string kind,int damage,int from,int to)=>events.Add(new(old.LastEventId+events.Count+1,nonce,kind,skill,1,target.EntityId,
            target.Generation,damage,from,to,before.Hp,before.Hp,before.Mana,mana,old.ServerTimeMs+1000));
        Add("Cast",0,target.Hp,target.Hp);Add(miss?"Miss":"Damage",miss?0:target.Hp-hp,target.Hp,hp);
        if(!miss)Add("Hurt",0,hp,hp);if(lethal)Add("Death",0,0,0);Add("Completed",0,hp,hp);
        return(q,new(){RequestId=q.RequestId,RequestOpcode=CombatTestOp.Command,Accepted=true,Saved=true,State=before with {
            ActorRevision=before.ActorRevision+1,PlayerRevision=before.PlayerRevision+1,Revision=before.Revision+1,Mana=mana,
            Combat=old with{LastEventId=events[^1].EventId,Events=events,ServerTimeMs=old.ServerTimeMs+1000,
                Monsters=old.Monsters.Select(m=>m.EntityId==target.EntityId?m with{Revision=m.Revision+1,Hp=hp,Lifecycle=hp==0?"dead":"alive"}:m).ToArray()}}});
    }
    public override async void _Ready()
    {
        bool passed=false;string? error=null;CombatTestRuntimeProducer.Evidence? producer=null;
        try
        {
            _output=OS.GetEnvironment("JIANXIA_SOURCE_IDENTITY_OUTPUT");
            if(string.IsNullOrWhiteSpace(_output)||Directory.Exists(_output))throw new InvalidDataException("fresh_output_required");
            Directory.CreateDirectory(_output);_outputOwned=true;
            var input=Bounded(OS.GetEnvironment("JIANXIA_SOURCE_IDENTITY_INPUT"),8*1024*1024);_inputSha=Hash(input);
            using var doc=JsonDocument.Parse(input);var root=doc.RootElement;
            if(root.GetProperty("schema").GetString()!="combat-skill-source-pages-v1"||!root.GetProperty("passed").GetBoolean())throw new InvalidDataException("host_artifact_not_passed");
            _session=root.GetProperty("movementSession").GetString()??"";if(string.IsNullOrWhiteSpace(_session))throw new InvalidDataException("source_session");
            foreach(var row in root.GetProperty("pages").EnumerateArray())
            {var raw=Convert.FromBase64String(row.GetProperty("payloadBase64").GetString()!);if(row.GetProperty("opcode").GetInt32()!=CombatTestOp.Reply||raw.Length>FrameCodec.MaxPayload||Hash(raw)!=row.GetProperty("sha256").GetString())throw new InvalidDataException("source_page_hash_or_opcode");_pagePayloads.Add(raw);}
            var movementRaw=Convert.FromBase64String(root.GetProperty("movementPayloadBase64").GetString()!);
            if(movementRaw.Length>FrameCodec.MaxPayload||Hash(movementRaw)!=root.GetProperty("movementSha256").GetString())throw new InvalidDataException("movement_wire_hash");
            _movement=WireJson.Decode<AdventureMovementState>(movementRaw);
            var loaded=ReadBook();
            Check(_pagePayloads.Count==26&&loaded.Skills.Count==1245,"host_payloads_exact_complete_pages");
            Check(loaded.Skills.Where(x=>x.SkillId is 35 or 36 or 39).All(x=>x.Supported&&!x.Passive)&&loaded.State.EquippedWeaponType==0,"client_original_converter_and_complete_book");
            var first=ActualField(loaded.State);var movement=_movement;
            Check(CombatTestLearnedExecutionContext.Capture(first,_session,Learned(loaded.Skills.Take(48).ToArray()),39) is null,"partial_book_cannot_authorize_cast");
            AddChild(new SourceRenderOrder());producer=CombatTestRuntimeProducer.Capture(GetType().Assembly);
            async Task Positive(int id,int source)
            {
                var pair=(Skill:id,Source:source);
                string prefix="skill"+pair.Skill+"_";var skill=loaded.Skills.Single(x=>x.SkillId==pair.Skill);
                Check(skill.SourceClientSkillId==pair.Source,prefix+"actual_host_source_identity");
                var before=ActualField(loaded.State);var context=CombatTestLearnedExecutionContext.Capture(before,_session,Learned(loaded.Skills),pair.Skill);
                Check(context is not null&&context.Skill.SourceClientSkillId==pair.Source,prefix+"original_complete_context_keeps_host_identity");
                string map="source-identity-"+pair.Skill;var view=View(before,movement,map);var op=Cast(before,movement,pair.Skill);
                if(!view.QaCombatVisualReplyLearned(op.Reply,op.Request,movement,1,map,view.LoadEpoch,context,true))throw new InvalidDataException("saved_apply");
                var result=view.LastCombatTestVisualResult??throw new InvalidDataException(view.CombatTestVisualDiagnostic);var adapter=view.QaVisualAdapter!;
                Observe("started",pair.Skill,view,result);
                Check(result.CastPlayed&&result.ImpactPlayed&&result.TargetReactionPlayed&&result.DamageTextShown,prefix+"strict_adapter_starts_own_cast_impact_and_feedback");
                Check(result.Receipt.SourceClientSkillId==pair.Source&&result.Receipt.ExecutionKind==skill.ExecutionKind,prefix+"batch_identity_came_from_host_page");
                await Wait(2);
                Observe("natural_tail",pair.Skill,view,result);
                Check(adapter.ActiveVisualCount==0&&adapter.ActiveFeedbackTextCount==0,prefix+"natural_layers_finish_without_manual_advance");
                view.QaCombatVisualReplyLearned(op.Reply with{WasReplay=true},op.Request,movement,1,map,view.LoadEpoch,context,true);
                Check(adapter.ChantCount==1&&adapter.ImpactCount==1&&adapter.HurtCount==1,prefix+"replayed_reply_does_not_repeat");
            }
            async Task Negative(int? source)
            {
                string prefix=source is null?"missing39_":"wrong39_";var changed=ReadBook(source,true);
                Check(changed.Skills.Single(x=>x.SkillId==39).SourceClientSkillId==(source??0),prefix+"negative_actual_page_through_original_decoder");
                var before=ActualField(changed.State);var context=CombatTestLearnedExecutionContext.Capture(before,_session,Learned(changed.Skills),39);
                Check(context is not null&&context.Skill.SourceClientSkillId==(source??0),prefix+"context_does_not_guess_source");
                string map="negative-source-"+(source??0);var view=View(before,movement,map);var op=Cast(before,movement,39);
                view.QaCombatVisualReplyLearned(op.Reply,op.Request,movement,1,map,view.LoadEpoch,context,true);
                var result=view.LastCombatTestVisualResult??throw new InvalidDataException(view.CombatTestVisualDiagnostic);var adapter=view.QaVisualAdapter!;
                Observe("started",39,view,result);
                Check(!result.CastPlayed&&!result.ImpactPlayed&&result.Diagnostic=="original_gs_client_skill_mapping_mismatch",prefix+"strict_adapter_rejects_original_fx");
                Check(result.TargetReactionPlayed&&result.DamageTextShown&&adapter.ChantCount==0&&adapter.HurtCount==1,prefix+"saved_target_feedback_remains_independent");
                await Task.CompletedTask;
            }
            await Group("skill39",()=>Positive(39,11073));
            await Group("missing39",()=>Negative(null));
            await Group("wrong39",()=>Negative(11070));
            await Group("skill35",()=>Positive(35,11069));
            await Group("skill36",()=>Positive(36,11070));
            passed=_failures.Count==0&&_groups.Count==5;
            if(!passed)error=string.Join("\n",_failures);
        }
        catch(Exception e){error=e.ToString();}
        finally
        {
            try{foreach(var v in _views)if(GodotObject.IsInstanceValid(v)){v.QaClearCombatVisual();v.QueueFree();}await Frame();await Frame();
                Check(_views.All(v=>!GodotObject.IsInstanceValid(v)),"all_source_identity_views_released");}
            catch(Exception e){passed=false;error??=e.ToString();}
            var result=new{schema="combat-source-identity-native-v1",passed,error,checks=_checks.Count,assertions=_checks,inputSha256=_inputSha,producer,
                observations=_observations,attempts=_attempts,groups=_groups,failures=_failures,actualHostServicePages=true,actualHostFieldStateAndMovement=true,syntheticSavedReplies=true,fullServerConstructor=false,tcp=false,renderedPixelsCaptured=false};
            string json=JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true});if(_outputOwned)File.WriteAllText(Path.Combine(_output,"result.json"),json);GD.Print(json);GetTree().Quit(passed?0:1);
        }
    }
}
