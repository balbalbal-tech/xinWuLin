using Godot;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Client.All31SourceMotionCandidate;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;
public partial class ActorView
{
    private sealed record StaticSourceMesh(MeshInstance3D Node,Mesh Mesh,Transform3D Transform);
    private sealed record StaticSourceTransform(Node3D Node,Node Parent,Transform3D Transform);
    private sealed record StaticSourceOwner(NewConfiguredEntityPresentation Source,Node3D Body,Transform3D BodyTransform,Node3D Facing,float SourceScale,Vector3 FacingScale,StaticSourceMesh[] Meshes,StaticSourceTransform[] Transforms);
    private StaticSourceOwner? _staticSourceOwner;
    private MotionScope? _staticReceiptScope;private long _staticReceiptLife,_staticReceiptSequence;
    // Invoked only after the existing static binder has verified actual source closure and structure.
    private void CaptureStaticFieldOwner(NewConfiguredEntityPresentation source)
    {
        if(_staticSourceOwner is not null||_configuredStaticWoodstakeBody!=_model||_configuredStaticWoodstakeEntity!=source.EntityId||
            !NewConfiguredPresentationPolicy.IsConfiguredStaticWoodstake(source)||_model is null||
            !double.IsFinite(source.X)||!double.IsFinite(source.Y)||!double.IsFinite(source.Z))throw new InvalidDataException("static_source_owner_capture");
        var binding=NewConfiguredPresentationPolicy.ConfiguredCatalogBinding(source)??throw new InvalidDataException("static_source_scale_binding");
        if(!float.IsFinite(binding.SourceScale)||binding.SourceScale<=0||!RetainedLive(_facing)||
            SourceModelScale!=binding.SourceScale||_facing.Scale!=Vector3.One*binding.SourceScale)
            throw new InvalidDataException("static_source_scale_owner_capture");
        var meshes=RetainedNodes(_model).OfType<MeshInstance3D>().Select(m=>new StaticSourceMesh(m,m.Mesh??throw new InvalidDataException("static_source_mesh"),m.Transform)).ToArray();
        var transforms=RetainedNodes(_model).OfType<Node3D>().Select(n=>new StaticSourceTransform(n,n.GetParent(),n.Transform)).ToArray();
        _staticSourceOwner=new(source,_model,_model.Transform,_facing,binding.SourceScale,_facing.Scale,meshes,transforms);
        if(!HasConfiguredStaticSourceBody(source))throw new InvalidDataException("static_source_owner_structure");
    }
    internal bool HasConfiguredStaticSourceBody(NewConfiguredEntityPresentation? source=null)
    {
        if(_staticSourceOwner is not{} owner||!NativePresentation||!RetainedLive(this)||!IsInsideTree()||
            _configuredStaticWoodstakeEntity!=EntityId||owner.Source.EntityId!=EntityId||_configuredStaticWoodstakeBody!=owner.Body||_model is null||_model!=owner.Body||
            !RetainedLive(owner.Body)||!IsAncestorOf(owner.Body)||ModelPath!=NewConfiguredPresentationPolicy.StaticWoodstakeModelPath||
            _model.Transform!=owner.BodyTransform||_nativeProps.Count!=0||owner.Meshes.Length==0||
            !RetainedLive(owner.Facing)||_facing!=owner.Facing||!IsAncestorOf(owner.Facing)||!owner.Facing.IsAncestorOf(owner.Body)||
            SourceModelScale!=owner.SourceScale||owner.Facing.Scale!=owner.FacingScale||owner.FacingScale!=Vector3.One*owner.SourceScale||
            NewConfiguredPresentationPolicy.ConfiguredCatalogBinding(owner.Source)?.SourceScale!=owner.SourceScale||
            !NewConfiguredPresentationPolicy.IsConfiguredStaticWoodstake(owner.Source)||
            RetainedNodes(_model).OfType<AnimationPlayer>().Any(p=>p.GetAnimationList().Length!=0))return false;
        var current=RetainedNodes(_model).OfType<MeshInstance3D>().ToArray();
        if(current.Length!=owner.Meshes.Length||owner.Meshes.Any(x=>!RetainedLive(x.Node)||!current.Contains(x.Node)||
            x.Node.Mesh!=x.Mesh||x.Node.Skin is not null||x.Node.Transform!=x.Transform))return false;
        var transforms=RetainedNodes(_model).OfType<Node3D>().ToArray();
        if(transforms.Length!=owner.Transforms.Length||owner.Transforms.Any(x=>!RetainedLive(x.Node)||!transforms.Contains(x.Node)||
            x.Node.GetParent()!=x.Parent||x.Node.Transform!=x.Transform))return false;
        if(source is null)return true;
        var original=owner.Source;
        // CombatEnabled/life/alive are intentionally excluded: they are separately admitted server state.
        return source.EntityId==original.EntityId&&source.SourceId==original.SourceId&&source.ClientMapId==original.ClientMapId&&
            source.PrototypeId==original.PrototypeId&&source.ModelId==original.ModelId&&source.Role==original.Role&&
            source.ResourceName==original.ResourceName&&source.ModelBindingVerified==original.ModelBindingVerified&&
            source.X==original.X&&source.Y==original.Y&&source.Z==original.Z&&source.Heading==original.Heading;
    }
    private bool AllowsConfiguredStaticFieldPose(NewConfiguredEntityPresentation source,NewConfiguredMeshChoice choice,string wireKind,
        string motion,bool noAttack,double expectedX,double expectedZ)
    {
        return Visible&&IsVisibleInTree()&&wireKind=="NEW-Wulai-placeholder"&&motion=="Static"&&noAttack&&expectedX==source.X&&expectedZ==source.Z&&
            !choice.IsFallback&&choice.ModelPath==NewConfiguredPresentationPolicy.StaticWoodstakeModelPath&&choice.ResourceName==source.ResourceName&&
            HasConfiguredStaticSourceBody(source);
    }
    internal bool AcceptConfiguredStaticReceipt(MotionScope current,MotionCue cue,NewConfiguredAll31HealthRow row)
    {
        if(current!=cue.Scope||current.ConnectionGeneration<1||current.MapEpoch<1||!HasConfiguredStaticSourceBody()||_staticSourceOwner is not{} owner||cue.EntityId!=EntityId||row.EntityId!=EntityId||
            cue.RequestSequence<1||cue.CombatRevision<1||cue.LifeId!=row.LifeId||cue.LifeId!=$"{current.InstanceId}:{EntityId}:{cue.Generation}"||row.Hp is <0 or >100||
            cue.Scope.MapId!=owner.Source.ClientMapId||cue.Scope.RuntimeMapId!=1_000_000u+owner.Source.ClientMapId||
            _newConfiguredCombatLife!=cue.Generation||row.Generation!=cue.Generation||row.Hp!=cue.ServerHp||row.MaxHp!=100||
            Dead!=cue.Death||cue.Death!=(row.Hp==0)||_overheadHealth?.State is not{} hp||hp.Generation!=cue.Generation||
            hp.Revision!=row.TargetRevision||hp.Hp!=row.Hp||
            _staticReceiptScope==cue.Scope&&_staticReceiptLife==cue.Generation&&cue.RequestSequence<=_staticReceiptSequence)return false;
        _staticReceiptScope=cue.Scope;_staticReceiptLife=cue.Generation;_staticReceiptSequence=cue.RequestSequence;
        // No AnimationPlayer, invented hurt/death clip, health mutation or resurrection.
        RecordAll31SourceMotionScope(cue);All31SourceMotionDiagnostic="verified_static_receipt_no_target_animation";
        return true;
    }
}
