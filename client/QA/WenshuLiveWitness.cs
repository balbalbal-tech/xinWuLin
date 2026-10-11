using Godot;
using System.Globalization;
using System.Reflection;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Wenshu;
using Jianxia2.Client.World;
using Jianxia2.Shared;

namespace Jianxia2.Client.QA;

// Read-only live observation. This owns only its QA node/subscriptions/plain records.
// No source clock, actor life, receipt, movement, RPC or production node is changed.
internal partial class WenshuLiveWitness : Node
{
    internal const string Schema = "gs39-live-native-observations-v2";
    private const int SampleLimit=512,EventLimit=32;
    private static readonly string[] Phases=["beforeDown","afterSaved","afterNaturalObservation","afterPoll","afterReturn"];
    private static readonly MethodInfo BindingReader=typeof(AdventureView).GetMethod("CurrentCombatViewBinding",BindingFlags.Instance|BindingFlags.NonPublic)
        ??throw new InvalidOperationException("wenshu_witness_binding_reader_missing");
    private static readonly FieldInfo SourceReader=typeof(WenshuUnityVisuals).GetField("_data",BindingFlags.Instance|BindingFlags.NonPublic)
        ??throw new InvalidOperationException("wenshu_witness_source_reader_missing");
    private sealed record Moment(ulong wallTicks,ulong processFrame,double processSeconds);
    private sealed class ObservedNode
    {
        internal required Node Node;
        internal required string Kind,Id;
        internal required Moment Created;
        internal Moment? InitializedAt,ExitedAt,InvalidAt;
        internal bool Initialized,SocketEstablished,Exited,Invalid;
        internal int EnterCount=1;
        internal int? ObservedTrackCount;
        internal long? ActorLease;
        internal Node? Socket;
        internal string? SocketId;
        internal Dictionary<string,object?>? PostInit,LastSample,Assets;
        internal readonly List<Dictionary<string,object?>> Samples=[];
        internal ulong LastSavedTicks;
        internal bool? LastFinished;
        internal double? LastAge;
        internal Action? ExitingHandler;
    }
    private AdventureView? _view;
    private ActorView? _caster,_target;
    private SceneTree? _tree;
    private CombatTestViewBinding? _initialBinding;
    private CombatTestVisualAdapter? _savedAdapter;
    private CombatTestVisualResult? _savedVisual;
    private WenshuUnityVisuals? _module;
    private WenshuSourceData? _source;
    private CombatTestState? _savedState;
    private ObservedNode? _chant,_impact;
    private string? _viewId,_casterId,_targetId,_moduleId;
    private long _targetIdNumber,_targetRevision;
    private long? _logicalOwner;
    private int _targetGeneration;
    private double _processSeconds;
    private ulong _savedWall;
    private bool _begun,_detached,_hit,_miss,_playerDeath;
    private Dictionary<string,object?>? _resources,_operation;
    private readonly List<Dictionary<string,object?>> _stages=[],_events=[];
    private readonly Dictionary<string,Dictionary<string,object?>> _retirementEvidence=new();
    internal string? Failure {get;private set;}
    internal bool ObservationComplete=>_savedState is not null&&Failure is null&&TerminalReady(_chant)&&
        (_hit?TerminalReady(_impact):_miss&&_impact is null&&_chant is not null&&_processSeconds-_chant.Created.processSeconds>=1.5);
    public override void _Ready(){ProcessPriority=30;SetProcess(false);}
    private static Dictionary<string,object?> D(params (string Key,object? Value)[] items)=>items.ToDictionary(x=>x.Key,x=>x.Value);
    private static bool Exists(GodotObject? n)=>n is not null&&GodotObject.IsInstanceValid(n);
    private static bool Live(Node? n)=>Exists(n)&&!n!.IsQueuedForDeletion()&&n.IsInsideTree();
    private static string Id(GodotObject n)=>n.GetInstanceId().ToString(CultureInfo.InvariantCulture);
    private Moment Now()=>new(Time.GetTicksUsec(),Engine.GetProcessFrames(),_processSeconds);
    private void Fail(string reason){Failure??=reason;}
    private static IEnumerable<Node> Descendants(Node n)
    {yield return n;foreach(Node child in n.GetChildren())foreach(var x in Descendants(child))yield return x;}
    private CombatTestViewBinding? CurrentBinding()=>Live(_view)?BindingReader.Invoke(_view,null) as CombatTestViewBinding:null;
    private static object ModelEvidence(ActorView actor,bool player)
    {
        var found=Descendants(actor).OfType<Node3D>().Where(n=>player?TrainingAssets.IsExactLoadedAvatar(n):
            SourceModelLoader.HasExactLoadedSource(n,NoviceHuntingAssets.Model,NoviceHuntingAssets.Files)).ToArray();
        if(found.Length!=1)throw new InvalidDataException("wenshu_witness_original_model_identity");
        return D(("modelPath",actor.ModelPath),("actorInstanceId",Id(actor)),("modelInstanceId",Id(found[0])),
            ("loadedIdentityExact",true),("sourceMeshCount",actor.SourceMeshCount));
    }
    internal bool Begin(AdventureView view,ActorView caster,ActorView target)
    {
        if(_begun||_detached||!IsInsideTree())return false;
        try
        {
            if(!Live(view)||!Live(caster)||!Live(target)||caster.Dead||target.Dead||caster.ModelPath!=TrainingAssets.Model||
                target.ModelPath!=NoviceHuntingAssets.Model||!ReferenceEquals(view.Player,caster))throw new InvalidDataException("wenshu_witness_live_model_context");
            _view=view;_caster=caster;_target=target;_initialBinding=CurrentBinding()??throw new InvalidDataException("wenshu_witness_live_binding");
            var selected=view.SelectedCombatTestTarget??throw new InvalidDataException("wenshu_witness_selected_target_missing");
            if(selected.EntityId!=target.EntityId||!ReferenceEquals(view.QaVisualTarget(selected.EntityId),target))throw new InvalidDataException("wenshu_witness_selected_instance");
            _targetIdNumber=selected.EntityId;_targetGeneration=selected.TargetGeneration;_targetRevision=selected.TargetRevision;
            if(Descendants(caster).OfType<WenshuSourceAnimation>().Any()||Descendants(target).OfType<WenshuMeshImpact>().Any())
                throw new InvalidDataException("wenshu_witness_existing39_node_before_down");
            _viewId=Id(view);_casterId=Id(caster);_targetId=Id(target);
            _resources=D(("authority","producer_bound_source_files_and_runtime_source_loader"),
                ("profileExpectedSha256",WenshuSourceData.ProfileSha256),
                ("texturesExpectedSha256",new Dictionary<string,string>{{"yan_01_11.png","1e007527279f8f57460713e7c31b14d9b7fdd07806a52a8be45399535e1999c3"},{"罗汉阵_(光晕)_0.png","e5d6455358b5215b95ca761e59f5fffcba6034356b334e209f7e17040425dffb"}}),
                ("actualFilesHashedByObserver",false),("caster",ModelEvidence(caster,true)),("target",ModelEvidence(target,false)));
            _tree=GetTree();_tree.NodeAdded+=NodeAdded;_begun=true;SetProcess(true);Capture("beforeDown");return Failure is null;
        }
        catch(Exception e){Fail("begin:"+e.GetType().Name+":"+e.Message);return false;}
    }
    private void Event(string kind,ObservedNode? node,object? detail=null)
    {
        if(_events.Count>=EventLimit){Fail("structural_event_budget");return;}
        _events.Add(D(("kind",kind),("nodeKind",node?.Kind),("actualInstanceId",node?.Id),("at",Now()),("detail",detail)));
    }
    private void FindModule()
    {
        if(!Live(_view))return;var adapter=_view!.QaVisualAdapter;if(!Live(adapter))return;
        if(!adapter!.AutomaticAdvance)throw new InvalidDataException("production_adapter_automatic_advance_disabled");
        var found=Descendants(adapter).OfType<WenshuUnityVisuals>().ToArray();
        if(found.Length!=1)throw new InvalidDataException("actual39_module_count");
        if(_module is not null&&!ReferenceEquals(_module,found[0])){NoteRetirement("adapter_or_module_replaced");return;}
        _module=found[0];_moduleId??=Id(_module);_logicalOwner=_module.LogicalOwner;_source??=SourceReader.GetValue(_module) as WenshuSourceData;
    }
    private void NodeAdded(Node node)
    {
        if(!_begun||_detached||Failure is not null)return;
        try
        {
            string? kind=node is WenshuSourceAnimation?"chant":node is WenshuMeshImpact?"impact":null;if(kind is null)return;
            var existing=kind=="chant"?_chant:_impact;
            if(existing is not null&&ReferenceEquals(existing.Node,node))
            {existing.EnterCount++;Event("same_instance_reentered",existing);return;}
            if(kind=="chant"&&!ReferenceEquals(node.GetParent(),_caster))return;
            if(kind=="impact")
            {
                if(node.GetParent() is not WenshuUnityVisuals module||!Live(_view)||!Live(_view!.QaVisualAdapter)||!_view.QaVisualAdapter!.IsAncestorOf(module))return;
            }
            if(existing is not null){Fail("multiple_current_"+kind+"_instances");return;}
            FindModule();
            var item=new ObservedNode{Node=node,Kind=kind,Id=Id(node),Created=Now(),ActorLease=kind=="chant"?_module?.AnimationLeaseForInspection:null};
            if(kind=="chant")_chant=item;else _impact=item;
            item.ExitingHandler=()=>NodeExiting(item);node.TreeExiting+=item.ExitingHandler;
            Event("node_added_before_initialize",item);Sample(item,true,false);
        }
        catch(Exception e){Fail("node_added:"+e.GetType().Name+":"+e.Message);}
    }
    private void NodeExiting(ObservedNode item)
    {
        if(_detached)return;
        try
        {
            // Godot emits this after _ExitTree: bindings/material lists may already be cleared.
            // During original impact Initialize, the wrapper-to-socket reparent is not a stop.
            bool initializationExit=item.Kind=="impact"&&!item.Initialized&&item.Node is WenshuMeshImpact fx&&!fx.Finished;
            if(initializationExit){Event("initialization_reparent_exit",item);return;}
            ObserveContext();Sample(item,true,true);item.Exited=true;item.ExitedAt=Now();Event("tree_exiting",item);
        }
        catch(Exception e){Fail("tree_exiting:"+e.GetType().Name+":"+e.Message);}
    }
    private void NoteRetirement(string cause)
    {
        if(_retirementEvidence.ContainsKey(cause))return;
        var value=D(("cause",cause),("at",Now()),("viewInstanceId",_viewId),("casterInstanceId",_casterId),("targetInstanceId",_targetId),("observedContext",ContextFacts()));
        _retirementEvidence.Add(cause,value);Event("context_retirement_observed",null,value);
    }
    private Dictionary<string,object?> ContextFacts()
    {
        bool viewLive=Live(_view);ActorView? shown=null;
        if(viewLive){try{shown=_view!.QaVisualTarget(_targetIdNumber);}catch(KeyNotFoundException){}}
        var currentCaster=viewLive?_view!.Player:null;var currentAdapter=viewLive?_view!.QaVisualAdapter:null;
        var impactParent=_impact is not null&&Live(_impact.Node)?_impact.Node.GetParent():null;
        return D(("binding",CurrentBinding()),("viewLive",viewLive),("casterLive",Live(_caster)),("targetLive",Live(_target)),
            ("casterDead",Live(_caster)?(bool?)_caster!.Dead:null),("currentCasterInstanceId",Exists(currentCaster)?Id(currentCaster!):null),
            ("currentTargetInstanceId",Exists(shown)?Id(shown!):null),("currentAdapterInstanceId",Exists(currentAdapter)?Id(currentAdapter!):null),
            ("savedAdapterLive",Live(_savedAdapter)),("moduleNativeValid",Exists(_module)),
            ("moduleActive",Exists(_module)?(bool?)_module!.Active:null),("moduleDiagnostic",Exists(_module)?_module!.Diagnostic:null),
            ("impactSocketLive",_impact is null?(bool?)null:Live(_impact.Socket)),
            ("impactCurrentParentInstanceId",Exists(impactParent)?Id(impactParent!):null),("establishedImpactSocketInstanceId",_impact?.SocketId));
    }
    private void ObserveContext()
    {
        if(!Live(_view)){NoteRetirement("view_retired");return;}
        if(CurrentBinding()!=_initialBinding)NoteRetirement("view_or_epoch_binding_changed");
        if(!Live(_caster))NoteRetirement("caster_instance_retired");
        else if(!ReferenceEquals(_view!.Player,_caster))NoteRetirement("caster_instance_replaced");
        else if(_caster!.Dead)NoteRetirement("canonical_caster_death");
        if(!Live(_target))NoteRetirement("target_instance_retired");
        else
        {
            try{if(!ReferenceEquals(_view!.QaVisualTarget(_targetIdNumber),_target))NoteRetirement("target_generation_or_instance_replaced");}
            catch(KeyNotFoundException){NoteRetirement("target_removed_from_current_view");}
        }
        if(_savedAdapter is not null&&(!Live(_savedAdapter)||!ReferenceEquals(_view!.QaVisualAdapter,_savedAdapter)))NoteRetirement("adapter_instance_retired_or_replaced");
        if(Exists(_module)&&!_module!.Active&&_module.Diagnostic=="actor_instance_or_parent_retired")NoteRetirement("wrapper_binding_retired");
        if(_impact is{Initialized:true,Exited:false} p&&Live(p.Node)&&(!Live(p.Socket)||!ReferenceEquals(p.Node.GetParent(),p.Socket)))NoteRetirement("impact_socket_owner_retired");
    }
    public override void _Process(double delta)
    {
        if(!_begun||_detached||Failure is not null)return;
        try
        {
            if(!double.IsFinite(delta)||delta<0||delta>60)throw new InvalidDataException("observer_process_delta");
            _processSeconds+=delta;ObserveContext();
            if(_chant is not null)Sample(_chant,false,false,delta);
            if(_impact is not null)Sample(_impact,false,false,delta);
            if(_savedState is not null&&Time.GetTicksUsec()-_savedWall>8_000_000&&!ObservationComplete)Fail("natural_observation_watchdog_8s");
        }
        catch(Exception e){Fail("process:"+e.GetType().Name+":"+e.Message);}
    }
    private void Sample(ObservedNode item,bool force,bool exiting,double delta=0)
    {
        if(item.Invalid)return;
        if(!Exists(item.Node))
        {item.Invalid=true;item.InvalidAt=Now();Event("native_invalid_observed",item);return;}
        bool queued=item.Node.IsQueuedForDeletion();var stamp=Now();double age;bool finished;
        Dictionary<string,object?> sample;
        if(item.Node is WenshuSourceAnimation chant)
        {
            age=chant.Age;finished=chant.Finished;
            int tracks=chant.BoundTrackCount;bool actorLive=Live(_caster);
            if(!item.Initialized&&!exiting&&tracks==123)
            {item.Initialized=true;item.InitializedAt=stamp;item.ObservedTrackCount=tracks;FindModule();item.ActorLease=_module?.AnimationLeaseForInspection;Event("initialization_succeeded",item);}
            bool? owns=actorLive&&item.ActorLease is{} lease?_caster!.OwnsWenshuAnimation(chant,lease):null;
            sample=D(("observedTrackCount",exiting?(int?)null:tracks),("currentClip",actorLive?_caster!.CurrentClip:null),
                ("actorAnimationLease",item.ActorLease),("ownsAnimation",owns),("casterDead",actorLive?(bool?)_caster!.Dead:null));
        }
        else
        {
            var impact=(WenshuMeshImpact)item.Node;age=impact.Age;finished=impact.Finished;
            bool safe=!queued&&!exiting&&Live(impact);
            if(!item.Initialized&&safe&&impact.AllocatedParticleCount==4&&impact.Diagnostic==WenshuParticleTimeline.Policy)
            {
                if(!Live(_target))throw new InvalidDataException("impact_initialized_without_target");
                var socket=_target!.ResolveSourceSocket(WenshuSourceData.HitSocket);
                if(!Live(socket)||!ReferenceEquals(impact.GetParent(),socket))throw new InvalidDataException("impact_final_socket_not_original_hit1");
                item.Socket=socket;item.SocketId=Id(socket!);item.SocketEstablished=true;FindModule();
                item.Assets=ImpactAssets(impact,_source??throw new InvalidDataException("actual_source_profile_not_observed"));item.Initialized=true;item.InitializedAt=stamp;Event("initialization_succeeded",item);
            }
            var layerSamples=safe?impact.Samples.Select(x=>D(("layer",x.Layer),("visible",x.Visible),("birthOrdinal",x.BirthOrdinal),("birthTime",x.BirthTime),("particleAge",x.ParticleAge))).ToArray():null;
            sample=D(("allocatedParticleCount",safe?(int?)impact.AllocatedParticleCount:null),("visibleCount",safe?(int?)impact.VisibleCount:null),
                ("actualSocketOwner",item.SocketEstablished?_targetId:null),("actualSocketPath",item.SocketEstablished?WenshuSourceData.HitSocket:null),
                ("actualSocketInstanceId",item.SocketId),("layerSamples",layerSamples),("targetDead",Live(_target)?(bool?)_target!.Dead:null));
        }
        if(!double.IsFinite(age)||age<0||age>(item.Kind=="chant"?1:1.5)||item.LastAge is{} previous&&age<previous)throw new InvalidDataException("observed_source_age_invalid");
        sample["processFrame"]=stamp.processFrame;sample["wallTicks"]=stamp.wallTicks;sample["processSeconds"]=stamp.processSeconds;
        sample["processDelta"]=delta;sample["sourceAge"]=age;sample["finished"]=finished;sample["nativeValid"]=true;sample["queued"]=queued;sample["exitCallback"]=exiting;
        bool transition=item.LastFinished!=finished;item.LastAge=age;item.LastFinished=finished;item.LastSample=sample;
        if(item.Initialized&&item.PostInit is null&&!exiting){item.PostInit=sample;force=true;}
        if(force||transition||stamp.wallTicks-item.LastSavedTicks>=25_000)
        {
            if(item.Samples.Count>=SampleLimit)throw new InvalidDataException("node_sample_budget");
            item.Samples.Add(sample);item.LastSavedTicks=stamp.wallTicks;
        }
    }
    // Godot 4.6.3-stable rendering_server.cpp stores normal octahedra as uint16 pairs,
    // even without FlagCompressAttributes. Compare its exact decoded representation,
    // not the original float normals; positions/UVs/indices remain exact source arrays.
    private static Vector3 StoredNormal(Vector3 normal)
    {
        var oct=normal.OctahedronEncode();
        ushort x=(ushort)Math.Clamp(oct.X*65535f,0f,65535f),y=(ushort)Math.Clamp(oct.Y*65535f,0f,65535f);
        return Vector3.OctahedronDecode(new Vector2((float)(x/65535.0),(float)(y/65535.0)));
    }
    internal static bool NormalsMatch(Vector3[] actual,IReadOnlyList<Vector3> source)=>actual.SequenceEqual(source.Select(StoredNormal));
    internal static bool SourceArraysMatch(ArrayMesh mesh,WenshuSourceData.SourceMesh source,out bool normalExact)
    {
        if(mesh.GetSurfaceCount()!=1)throw new InvalidDataException("actual_original_array_mesh_required");
        if((mesh.SurfaceGetFormat(0)&Mesh.ArrayFormat.FlagCompressAttributes)!=0)
            throw new InvalidDataException("actual_mesh_unexpected_attribute_compression");
        using var arrays=mesh.SurfaceGetArrays(0);
        normalExact=NormalsMatch(arrays[(int)Mesh.ArrayType.Normal].AsVector3Array(),source.Normals);
        return arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array().SequenceEqual(source.Vertices)&&normalExact&&
            arrays[(int)Mesh.ArrayType.TexUV].AsVector2Array().SequenceEqual(source.Uvs)&&
            arrays[(int)Mesh.ArrayType.Index].AsInt32Array().SequenceEqual(source.Indices);
    }
    internal static Dictionary<string,object?> ImpactAssets(WenshuMeshImpact impact,WenshuSourceData data)
    {
        var displays=impact.DisplaysForInspection.ToArray();var mats=impact.MaterialsForInspection.ToArray();
        if(displays.Length!=4||mats.Length!=4)throw new InvalidDataException("actual_four_layers_not_observed");
        var records=new List<object>();
        for(int i=0;i<4;i++)
        {
            var layer=data.Layers[i+1];var source=data.Meshes.Single(m=>m.Guid==layer.MeshGuid);var material=data.Materials.Single(m=>m.Guid==layer.MaterialGuid);
            if(displays[i].Mesh is not ArrayMesh mesh||mesh.GetSurfaceCount()!=1)throw new InvalidDataException("actual_original_array_mesh_required");
            bool exact=SourceArraysMatch(mesh,source,out bool normalExact);
            var st=mats[i].GetShaderParameter("original_texture_st").AsVector4();
            bool actualMaterial=st==new Vector4(material.UvScale.X,material.UvScale.Y,material.UvOffset.X,material.UvOffset.Y)&&
                mats[i].GetShaderParameter("original_tint").AsColor()==material.Tint&&mats[i].Shader.Code==WenshuMeshImpact.ShaderCode;
            var texture=mats[i].GetShaderParameter("original_texture").AsGodotObject() as Texture2D;
            if(!exact||!actualMaterial||texture is null||texture.GetWidth()!=(i%2==0?512:32)||texture.GetHeight()!=(i%2==0?512:32))
                throw new InvalidDataException("actual_original_mesh_material_texture_mismatch");
            records.Add(D(("layer",i+1),("meshGuid",source.Guid),("materialGuid",material.Guid),("textureGuid",material.TextureGuid),
                ("vertices",mesh.SurfaceGetArrayLen(0)),("indices",mesh.SurfaceGetArrayIndexLen(0)),("sourceArraysExact",exact),("sourceNormalsRuntimeExact",normalExact),("normalStorage","godot_4_6_3_octahedral_uint16_pair"),
                ("materialShaderUvTintExact",actualMaterial),("textureWidth",texture.GetWidth()),("textureHeight",texture.GetHeight())));
        }
        return D(("sourceProfileWasAdmittedByProduction",true),("profileExpectedSha256",WenshuSourceData.ProfileSha256),
            ("placementPolicy",WenshuMeshImpact.PlacementPolicy),("layers",records.ToArray()));
    }
    private object? Receipt(CombatTestVisualBatch? r)=>r is null?null:D(("binding",r.Binding),("combatEpoch",r.CombatEpoch),
        ("operationId",r.OperationId),("skillId",r.SkillId),("level",r.SkillLevel),("targetId",r.TargetId),("targetGeneration",r.TargetGeneration),
        ("targetRevision",r.TargetRevision),("targetModelPath",r.TargetModelPath),("firstEventId",r.FirstEventId),("lastEventId",r.LastEventId),("events",r.Events));
    private static object? Flags(CombatTestVisualResult? r)=>r is null?null:D(("castPlayed",r.CastPlayed),("impactPlayed",r.ImpactPlayed),
        ("targetReactionPlayed",r.TargetReactionPlayed),("targetDeathPlayed",r.TargetDeathPlayed),("casterCastRetired",r.CasterCastRetired),
        ("coverage",r.Coverage),("diagnostic",r.Diagnostic));
    private static object? Counts(CombatTestVisualAdapter? a)=>!Live(a)?null:D(("Chant",a!.ChantCount),("Impact",a.ImpactCount),("Hurt",a.HurtCount),
        ("Death",a.DeathCount),("CasterDeath",a.CasterDeathRetireCount),("Sound",a.HitSoundCount),("Active",a.ActiveVisualCount));
    internal bool RecordSaved(CombatTestActionRequest request,CombatTestState saved)
    {
        try
        {
            if(!_begun||_savedState is not null||!Live(_view)||saved.Combat is null)throw new InvalidDataException("saved_observation_context");
            var result=_view!.LastCombatTestVisualResult??throw new InvalidDataException("saved39_visual_result_missing");var r=result.Receipt;
            var binding=_initialBinding??throw new InvalidDataException("saved39_initial_binding_missing");
            var target=saved.Combat.Monsters.Single(m=>m.EntityId==_targetIdNumber);
            if(request.Action!="cast-skill"||request.SkillId!=39||request.SkillLevel!=1||request.TargetId!=_targetIdNumber||
                request.TargetGeneration!=_targetGeneration||request.ExpectedTargetRevision!=_targetRevision||r.Binding!=_initialBinding||
                saved.CharacterId!=binding.CharacterId||saved.Generation!=binding.CharacterGeneration||request.Generation!=saved.Generation||
                request.MovementSession!=binding.MovementSession||
                r.OperationId!=request.OperationId||r.SkillId!=39||r.SkillLevel!=1||r.TargetId!=request.TargetId||r.TargetGeneration!=request.TargetGeneration||
                r.TargetRevision!=target.Revision||r.TargetModelPath!=NoviceHuntingAssets.Model||r.LastEventId!=saved.Combat.LastEventId||
                r.CombatEpoch!=request.CombatEpoch||saved.Combat.Epoch!=r.CombatEpoch||!result.CastPlayed)
                throw new InvalidDataException("saved39_visual_identity_mismatch");
            var events=saved.Combat.Events.Where(x=>x.OperationId==request.OperationId).ToArray();
            if(events.Length is <3 or >6||!events.SequenceEqual(r.Events))throw new InvalidDataException("saved39_complete_event_group_mismatch");
            _hit=events.Any(x=>x.Kind=="Damage");_miss=events.Any(x=>x.Kind=="Miss");_playerDeath=events.Any(x=>x.Kind=="PlayerDeath"&&x.PlayerHpAfter==0);
            if(_hit==_miss||result.ImpactPlayed!=_hit||result.TargetReactionPlayed!=_hit||result.TargetDeathPlayed!=events.Any(x=>x.Kind=="Death")||
                result.CasterCastRetired!=_playerDeath||_miss&&_impact is not null||result.Coverage!="original_cast_and_whitelisted_impact"||
                result.Diagnostic!=(_hit?"original_visuals_from_saved_instant_result":"original_cast_server_miss"))throw new InvalidDataException("saved39_hit_miss_visual_branch");
            _savedState=saved;_savedVisual=result;_savedAdapter=_view.QaVisualAdapter;_savedWall=Time.GetTicksUsec();FindModule();
            _operation=D(("actualPendingRequest",request),("actualReceipt",Receipt(r)),("actualNativeCasterInstance",_casterId),("actualNativeTargetInstance",_targetId),
                ("savedStateIdentity",D(("characterId",saved.CharacterId),("generation",saved.Generation),("actorRevision",saved.ActorRevision),
                    ("playerRevision",saved.PlayerRevision),("testRevision",saved.Revision),("hp",saved.Hp),("mana",saved.Mana),("stamina",saved.Stamina),
                    ("targetHp",target.Hp),("targetRevision",target.Revision),("targetGeneration",target.Generation),("lastEventId",saved.Combat.LastEventId))));
            Capture("afterSaved");return Failure is null;
        }
        catch(Exception e){Fail("record_saved:"+e.GetType().Name+":"+e.Message);return false;}
    }
    internal void Capture(string phase)
    {
        try
        {
            if(!_begun||_detached||_stages.Count>=Phases.Length||phase!=Phases[_stages.Count])throw new InvalidDataException("witness_phase_order");
            ObserveContext();if(_chant is not null)Sample(_chant,true,false);if(_impact is not null)Sample(_impact,true,false);
            if(phase=="afterNaturalObservation"&&!ObservationComplete)throw new InvalidDataException("natural_observation_not_complete");
            bool viewLive=Live(_view);var adapter=viewLive?_view!.QaVisualAdapter:null;bool adapterValid=Exists(adapter);bool adapterLive=Live(adapter);
            var result=viewLive?_view!.LastCombatTestVisualResult:null;var stamp=Now();
            _stages.Add(D(("phase",phase),("processFrame",stamp.processFrame),("wallTicks",stamp.wallTicks),("processSeconds",stamp.processSeconds),
                ("binding",CurrentBinding()),("viewInstanceId",_viewId),("viewNativeValid",Exists(_view)),("adapterExists",adapter is not null),
                ("adapterNativeValid",adapterValid),("adapterInstanceId",adapterValid?Id(adapter!):null),("watermark",viewLive?(long?)_view!.QaVisualWatermark:null),
                ("counters",adapterLive?Counts(adapter):null),("actualVisualResultReceipt",Receipt(result?.Receipt)),("actualVisualResultFlags",Flags(result)),
                ("lastResultSameAsSaved",_savedVisual is null?(bool?)null:ReferenceEquals(result,_savedVisual))));
        }
        catch(Exception e){Fail("capture:"+phase+":"+e.GetType().Name+":"+e.Message);}
    }
    private string? Cause(ObservedNode item)
    {
        // A later return must not relabel an earlier unexplained premature stop.
        bool Timely(Dictionary<string,object?> evidence)=>item.ExitedAt is{} exit&&item.InvalidAt is{} invalid&&
            evidence["at"] is Moment at&&at.processFrame<=exit.processFrame&&at.wallTicks<=invalid.wallTicks;
        var cause=_retirementEvidence.FirstOrDefault(x=>Timely(x.Value)&&x.Key!="canonical_caster_death"&&
            (item.Kind=="impact"?x.Key is not ("caster_instance_retired" or "caster_instance_replaced"):
                x.Key is not ("impact_socket_owner_retired" or "target_instance_retired" or "target_generation_or_instance_replaced" or "target_removed_from_current_view"))).Key;
        if(cause is not null)return cause;
        if(item.Kind=="chant"&&_playerDeath)return "same_saved_player_death";
        if(item.Kind=="chant"&&_retirementEvidence.TryGetValue("canonical_caster_death",out var death)&&Timely(death))return "canonical_caster_death";
        return null; // Target Dead, by itself, is deliberately not an interruption cause.
    }
    private string TerminalReason(ObservedNode? item)
    {
        if(item is null||!item.Exited||!item.Invalid)return "unobserved";
        double end=item.Kind=="chant"?1:1.5;
        if(item.Initialized&&item.LastFinished==true&&item.LastAge is{} age&&age>=end)return "natural";
        return Cause(item) is not null?"interrupted":"unobserved";
    }
    private bool TerminalReady(ObservedNode? item)=>TerminalReason(item) is "natural" or "interrupted";
    private object? NodeEvidence(ObservedNode? item)
    {
        if(item is null)return null;string reason=TerminalReason(item);
        return D(("actualInstanceId",item.Id),("createdAt",item.Created),("initializedAt",item.InitializedAt),
            ("initializationSucceeded",item.Initialized),("finalSocketEstablished",item.Kind=="impact"?(bool?)item.SocketEstablished:null),
            ("enterCount",item.EnterCount),("postInitObservation",item.PostInit),("observedTrackCount",item.ObservedTrackCount),
            ("actorAnimationLease",item.ActorLease),("sourceAssets",item.Assets),("samples",item.Samples.ToArray()),
            ("terminal",D(("reason",reason),("causeObserved",reason=="interrupted"?Cause(item):null),("lastPlainSample",item.LastSample),
                ("treeExitingObserved",item.Exited),("treeExitingAt",item.ExitedAt),("nativeInvalidObserved",item.Invalid),
                ("nativeInvalidAt",item.InvalidAt),("naturalTailObserved",reason=="natural"))));
    }
    internal object GetEvidence()
    {
        bool complete=Failure is null&&ObservationComplete&&_stages.Count==Phases.Length;
        return D(("schema",Schema),("status",complete?"PASS":Failure is null?"INCOMPLETE":"FAIL"),("error",Failure),
            ("actualObserved",_begun),("operation",_operation),("stages",_stages.ToArray()),
            ("nativeOwners",D(("moduleInstance",_moduleId),("logicalOwner",_logicalOwner),
                ("actorInstance",_casterId),("animationLease",_chant?.ActorLease),("samplerInstance",_chant?.Id))),
            ("nodes",D(("chant",NodeEvidence(_chant)),("impact",NodeEvidence(_impact)))),("structuralEvents",_events.ToArray()),
            ("retirementEvidence",_retirementEvidence.Values.ToArray()),("resources",_resources),
            ("claims",D(("hitBranchObserved",_hit),("missBranchObserved",_miss),("naturalChantObserved",TerminalReason(_chant)=="natural"),
                ("naturalImpactObserved",TerminalReason(_impact)=="natural"),("intermediateLayerSamplesObserved",_impact?.Samples.Any(s=>s.TryGetValue("visibleCount",out var n)&&n is int count&&count>0)??false),
                ("individualViewsFreedObserved",false),("pixelsReviewed",false),("audibilityTested",false),("originalRageComboImplemented",false))),
            ("policy",D(("normalStorage","godot_4_6_3_octahedral_uint16_pair"),("sampleLimitPerNode",SampleLimit),("structuralEventLimit",EventLimit),("samplingPeriodUsec",25000),
                ("watchdogSecondsAfterSaved",8),("sourceTimesFrameObserved",true),("naturalWallHardRealtimeClaimed",false),
                ("productionClockManuallyAdvanced",false),("productionNodesStoppedOrRetiredByObserver",false))));
    }
    internal void Detach()
    {
        if(_detached)return;_detached=true;SetProcess(false);
        if(Exists(_tree))_tree!.NodeAdded-=NodeAdded;
        foreach(var item in new[]{_chant,_impact})if(item is not null&&Exists(item.Node)&&item.ExitingHandler is not null)item.Node.TreeExiting-=item.ExitingHandler;
    }
    public override void _ExitTree()=>Detach();
}
