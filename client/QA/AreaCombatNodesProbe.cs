using Godot;
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.QA;

// Synthetic negative scenarios, plus optional unmodified actual-TCP exports.
// This native probe does not itself connect to or mutate the server.
public partial class AreaCombatNodesProbe : Node3D
{
    private readonly List<string> _checks=[];
    private void Check(bool ok,string label){if(!ok)throw new InvalidDataException("area_native:"+label);_checks.Add(label);GD.Print("PASS AREA "+label);}
    private bool _actualTcpReceiptValidated;
    private string? _tcpFixtureDirectory;
    private static readonly long[] Ids=[105004,105006,105007];
    private static readonly CombatTestLearnedExecutionSkill[] Skills=[new(2439,1,1,true,false,"test-proxy-circle-pulse",-1,11392)];
    private static (CombatTestState Before,CombatTestReply Reply,CombatTestActionRequest Command) Fixture(string mode)
    {
        var rows=Enumerable.Range(0,7).Select(i=>{
            long id=105001+i;CombatTestDeployment.TryBinding(CombatTestDeployment.HumanoidSeven,id,out var template,out var source,out var model);
            return new CombatTestMonsterSnapshot{EntityId=id,Generation=1,Revision=1,TemplateKey=template,SourceKey=source,
                Name=template,ModelResource=model,Position=new Vec3(Array.IndexOf(Ids,id)<0?20+i:Array.IndexOf(Ids,id),0,0),Level=1,Hp=100,MaxHp=100};}).ToArray();
        var before=new CombatTestState{CharacterId=10,Generation=1,ActorRevision=1,PlayerRevision=1,Revision=1,Enabled=true,Map=105,
            Hp=100,MaxHp=100,Mana=100,SkillCatalogSha256=new string('d',64),LearnedSkillCount=1,
            LearnedSkillsSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("2439:1"))).ToLowerInvariant(),
            Combat=new(){DeploymentId=CombatTestDeployment.HumanoidSeven,Epoch=new string('c',32),RulesSha256=new string('a',64),
                SourceCatalogSha256=new string('b',64),GsMap=105,ClientMap=10008,Monsters=rows,ServerTimeMs=1000}};
        var q=new CombatTestActionRequest{RequestId=new string('a',32),OperationId=new string('b',32),Action="cast-skill",Generation=1,
            ExpectedActorRevision=1,ExpectedPlayerRevision=1,ExpectedTestRevision=1,MovementSession="movement",CombatEpoch=before.Combat.Epoch,
            SkillId=2439,SkillLevel=1,TargetId=Ids[0],TargetGeneration=1,ExpectedTargetRevision=1};
        var events=new List<CombatTestCombatEvent>();
        void Add(string kind,long id,int damage,int hb,int ha)=>events.Add(new(events.Count+1,q.OperationId,kind,2439,1,id,1,damage,hb,ha,100,100,100,90,1000));
        Add("Cast",Ids[0],0,100,100);
        foreach(long id in Ids){int hp=mode=="mixed"?(id==Ids[0]?75:id==Ids[1]?0:100):0;
            Add(hp==100?"AreaMiss":"AreaDamage",id,100-hp,100,hp);
            rows=rows.Select(m=>m.EntityId==id?m with{Revision=2,Hp=hp,Lifecycle=hp==0?"dead":"alive"}:m).ToArray();}
        Add("Completed",Ids[0],0,rows.Single(m=>m.EntityId==Ids[0]).Hp,rows.Single(m=>m.EntityId==Ids[0]).Hp);
        var after=before with{Revision=2,ActorRevision=2,PlayerRevision=2,Mana=90,
            Combat=before.Combat with{Monsters=rows,Events=events,LastEventId=5}};
        return(before,new(){RequestId=q.RequestId,RequestOpcode=CombatTestOp.Command,Accepted=true,Saved=true,State=after},q);
    }
    private ActorView Actor(Node3D root,uint id,string model,Vector3 position)
    {var a=new ActorView();root.AddChild(a);a.Initialize(id,"",model,Colors.White,true);a.UpdateState(position,false,false,true);return a;}
    private void Scenario(string mode)
    {
        var (before,reply,q)=mode=="tcp"?LoadTcpFixture(_tcpFixtureDirectory!):Fixture(mode);
        var binding=new CombatTestViewBinding(1,1,before.CharacterId,before.Generation,q.MovementSession,"map",105,10008);
        var skills=mode=="tcp"?ReadJson<CombatTestLearnedExecutionSkill[]>(Path.Combine(_tcpFixtureDirectory!,"learned-execution.json")):Skills;
        var receipts=new CombatTestVisualReceipts();var projection=new CombatTestMonsterProjection();
        Check(receipts.Bind(binding)&&receipts.ObserveSnapshot(binding,before)&&projection.Bind(binding)&&projection.TryApply(binding,before),mode+"_baseline");
        var context=CombatTestLearnedExecutionContext.Capture(before,q.MovementSession,skills,2439);
        Check(context is not null&&receipts.TryConsume(binding,reply,q,context,out _),mode+"_strict_receipt");
        // Fresh reader produces the immutable batch once, exactly as controller admission.
        receipts=new();receipts.Bind(binding);receipts.ObserveSnapshot(binding,before);
        Check(receipts.TryConsume(binding,reply,q,context,out var batch),mode+"_batch");
        var ids=batch.AreaTargets.Select(r=>r.TargetId).ToArray();
        Check(ids.Length==3,mode+"_three_targets");
        if(mode=="tcp")_actualTcpReceiptValidated=true;
        var root=new Node3D();AddChild(root);
        var caster=Actor(root,before.CharacterId,ZhanmoSourceData.MaleModelPath,new Vector3(-2,0,0));
        var actors=ids.Select((id,i)=>(id,a:Actor(root,(uint)id,batch.AreaTargets.Single(r=>r.TargetId==id).ModelPath,new Vector3(i-1,0,0))))
            .ToDictionary(x=>x.id,x=>(Actor:x.a,Generation:batch.AreaTargets.Single(r=>r.TargetId==x.id).Generation));
        var adapter=new CombatTestVisualAdapter{AutomaticAdvance=false};root.AddChild(adapter);
        var results=new List<CombatTestVisualResult>();adapter.DeferredPresentationCompleted+=results.Add;
        (ActorView Actor,int Generation)? Resolve(long id)=>actors.TryGetValue(id,out var a)?a:null;
        void Reconcile(){foreach(var m in projection.Frame!.Monsters)if(actors.TryGetValue(m.EntityId,out var a)&&a.Generation==m.Generation&&!adapter.HoldsAreaLife(projection.Frame,m,a.Actor))a.Actor.ReconcileActiveSkillLife(!m.Alive);}
        adapter.PresentationHoldChanged+=Reconcile;
        try{
            Check(adapter.Activate(binding,before.Combat!.Epoch),mode+"_activate");
            projection.Select(binding,projection.Target(ids[0]));
            var initial=adapter.PlayArea(batch,caster,before.Generation,Resolve);
            Check(initial.CastPlayed&&initial.FeedbackDeferred,mode+"_original_sampler_deferred");
            Check(projection.TryApply(binding,reply.State!),mode+"_canonical_saved_snapshot");Reconcile();
            adapter.Advance(.5);
            Check(projection.TryApply(binding,reply.State!),mode+"_worldsync_at500_same_saved_snapshot");Reconcile();
            Check(projection.Frame!.Monsters.Where(m=>ids.Contains(m.EntityId)).All(m=>m.Hp==reply.State!.Combat!.Monsters.Single(x=>x.EntityId==m.EntityId).Hp),mode+"_canonical_hp_immediate");
            Check(batch.AreaTargets.All(r=>(projection.Target(r.TargetId) is null)==(r.Result.HpAfter==0)),mode+"_canonical_per_life_selectability");
            Check(batch.AreaTargets[0].Died ? projection.Selected is null : projection.Selected?.EntityId==ids[0],mode+"_canonical_main_selection_matches_receipt");
            foreach(var m in projection.Frame.Monsters.Where(m=>ids.Contains(m.EntityId)&&!m.Alive))
                Check(adapter.HoldsAreaLife(projection.Frame,m,actors[m.EntityId].Actor)&&!actors[m.EntityId].Actor.Dead,mode+"_exact_life_hold_"+m.EntityId);
            Check(adapter.DeathCount==0&&adapter.DamageTextCount==0&&results.Count==0,mode+"_no_feedback500");
            if(mode is "respawn" or "replacement"){
                var old=actors[ids[1]].Actor;adapter.RetireTarget(ids[1],1);root.RemoveChild(old);old.QueueFree();
                actors[ids[1]]=(Actor(root,(uint)ids[1],"res://assets/characters/monster_10019.gltf",Vector3.Zero),mode=="respawn"?2:1);
            }
            if(mode=="cancel")adapter.RetireTarget(ids[0],1);
            if(mode=="detach")root.RemoveChild(adapter);
            adapter.Advance(.499);
            Check(adapter.DeathCount==0&&adapter.DamageTextCount==0,mode+"_no_feedback999");
            adapter.Advance(.001);
            if(mode is "cancel" or "detach")Check(adapter.DeathCount==0&&adapter.DamageTextCount==0,mode+"_cancel_suppresses_pulse");
            else
            {
                var expected=batch.AreaTargets.Where(r=>!(mode is "respawn" or "replacement")||r.TargetId!=ids[1]).ToArray();
                int expectedDeaths=expected.Count(r=>r.Died),expectedDamage=expected.Count(r=>r.Result.Kind=="AreaDamage"),
                    expectedMiss=expected.Count(r=>r.Result.Kind=="AreaMiss");
                Check(adapter.DeathCount==expectedDeaths&&adapter.HurtCount==expectedDamage-expectedDeaths&&
                    adapter.DamageTextCount==expectedDamage&&adapter.MissTextCount==expectedMiss,
                    mode+"_all_current_lives_exact_receipt_results_same_pulse");
            }
            if(mode=="respawn")Check(!actors[ids[1]].Actor.Dead,mode+"_new_generation_untouched");
            // Same-generation replacement has the same authoritative HP0 life.
            // It must receive canonical terminal reconciliation after holds drop,
            // while the old node's stale receipt stays skipped (counts above=2).
            if(mode=="replacement")Check(actors[ids[1]].Actor.Dead,mode+"_same_life_replacement_canonical_dead_without_stale_feedback");
            int death=adapter.DeathCount,damage=adapter.DamageTextCount;
            adapter.PlayArea(batch,caster,before.Generation,Resolve);adapter.Advance(2);
            Check(adapter.DeathCount==death&&adapter.DamageTextCount==damage,mode+"_no_replay");
            Check(adapter.ImpactCount==0,mode+"_no_fabricated_fx");
        }finally{adapter.Invalidate();if(adapter.GetParent() is null)adapter.QueueFree();root.QueueFree();}
    }
    private static T ReadJson<T>(string path) where T : class => JsonSerializer.Deserialize<T>(File.ReadAllText(path),
        new JsonSerializerOptions {PropertyNameCaseInsensitive=true}) ?? throw new InvalidDataException("invalid_tcp_fixture:"+Path.GetFileName(path));
    private static (CombatTestState Before,CombatTestReply Reply,CombatTestActionRequest Command) LoadTcpFixture(string directory)
    {
        if(!Path.IsPathFullyQualified(directory)||!Directory.Exists(directory))throw new InvalidDataException("absolute_tcp_fixture_directory_required");
        // Read-only exact Host exports; no fixture repair, event synthesis, skill
        // hash regeneration or inferred source metadata is permitted here.
        return(ReadJson<CombatTestState>(Path.Combine(directory,"before.json")),
            ReadJson<CombatTestReply>(Path.Combine(directory,"reply.json")),
            ReadJson<CombatTestActionRequest>(Path.Combine(directory,"command.json")));
    }
    public override async void _Ready()
    {
        bool passed=false,owns=false;string? error=null;string output=OS.GetEnvironment("JIANXIA_AREA_NODES_OUTPUT");
        try{
            if(!Path.IsPathFullyQualified(output)||Directory.Exists(output)||File.Exists(output))throw new InvalidDataException("fresh_absolute_output_required");
            Directory.CreateDirectory(output);owns=true;
            var camera=new Camera3D{Position=new Vector3(0,4,8),Current=true};AddChild(camera);camera.LookAt(Vector3.Zero,Vector3.Up);
            foreach(string mode in new[]{"lethal","mixed","respawn","replacement","cancel","detach"})
            {
                Scenario(mode);
                // Let the engine retire each queued root, actor and feedback
                // label before loading the next independent native scenario.
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            }
            _tcpFixtureDirectory=OS.GetEnvironment("JIANXIA_AREA_TCP_FIXTURE");
            if(!string.IsNullOrWhiteSpace(_tcpFixtureDirectory))Scenario("tcp");
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);passed=true;
        }catch(Exception e){error=e.ToString();GD.PushError(error);}
        finally{if(owns)File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{passed,error,checks=_checks.Count,assertions=_checks,
            syntheticReceipt=true,nativeActors=true,actualTcpReceiptValidated=_actualTcpReceiptValidated,liveTcpInThisProbe=false,actualUi=false,actualPixels=false,actualAudibility=false,originalAreaGameplay=false},new JsonSerializerOptions{WriteIndented=true}));GetTree().Quit(passed?0:1);}
    }
}
