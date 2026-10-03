using Godot;
using Jianxia2.Client.World;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

public partial class Harness : Node3D
{
    private int _checks;
    private readonly List<object> _frames=new();
    private void Check(bool x,string label){if(!x)throw new Exception(label);_checks++;}
    private void Near(float x,float y,string label,float epsilon=.0001f)=>Check(Math.Abs(x-y)<epsilon,label+" actual="+x+" expected="+y);
    private static IEnumerable<Node> Walk(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var x in Walk(c))yield return x;}
    private async Task Frame(){await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    public override async void _Ready()
    {
        try
        {
            var camera=new Camera3D{Projection=Camera3D.ProjectionType.Orthogonal,Size=7,Near=.01f,Far=50,Position=new Vector3(0,10,0),RotationDegrees=new Vector3(-90,0,0),Current=true};AddChild(camera);
            var sort=new SourceRenderOrder();AddChild(sort);sort.SetProcess(false);
            var model=SourceModelLoader.Instantiate("res://assets/characters/monster_10001.gltf");Check(model!=null,"real target original model imported");AddChild(model!);model!.Position=new Vector3(2,1,3);model.RotationDegrees=new Vector3(-60,30,0);await Frame();
            var hit=Walk(model).OfType<Node3D>().Single(x=>x.Name=="$hit");var socket=hit.GetChildren().OfType<Node3D>().Single(x=>x.Name=="1");
            var fx=new SourceSpellEffects{AutomaticAdvance=false};AddChild(fx);var reasons=new List<string>();fx.Released+=(id,reason)=>reasons.Add(reason);
            foreach(uint skill in new uint[]{1001,1038})
            {
                Check(fx.PlayImpact(skill,1,1,2,socket)==0,"original null impact produces zero "+skill);
                Check(fx.PlayCastStage(skill,"Chant")==0&&fx.PlayCastStage(skill,"Cast")==0,"original null cast produces zero "+skill);
            }
            Check(fx.PlayCastStage(11017,"Chant")==0&&fx.PlayCastStage(11017,"Cast")==0,"basic original cast has no invented slash");
            Check(fx.PlayImpact(11027,1,1,2,socket)==0&&fx.LastDiagnostic.StartsWith("unsupported"),"11027 missing Sprite effect refuses whole prefab");
            Check(fx.PlayImpact(11036,1,1,2,socket)==0,"11036 missing exact effect not substituted");
            Check(fx.PlayCastStage(11036,"Chant")==0&&fx.LastDiagnostic.StartsWith("unsupported"),"missing XftWeapon trail refuses");
            Check(fx.PlayTargetEffect(11033,3656)==0&&fx.ActiveEffectCount==0,"unrestored host213 not implicitly enabled");
            Check(fx.PlayMissile(11254)==0&&fx.ActiveEffectCount==0,"NPC arrow not granted as player missile");
            Check(fx.PlayImpact(11017,1,1,2,null)==0,"missing hit socket no torso guess");
            Check(fx.PlayImpact(11017,1,1,2,model)==0,"incorrect socket rejected");
            Check(fx.PlayImpact(11017,1,1,2,socket,hit:false)==0,"miss no impact effect");
            long id=fx.PlayImpact(11017,10,1,2,socket,3,5);Check(id>0,"exact successful impact starts effect");
            Check(fx.ActiveEffectCount==1&&fx.ActiveParticleCount==5,"exact five original burst systems");
            Check(socket.GlobalBasis.Orthonormalized().IsEqualApprox(Basis.Identity),"source socket world rotation identity on spawn");
            Near(fx.RootLocalPosition(id)!.Value.X,.945f,"original root local X");Near(fx.RootLocalPosition(id)!.Value.Y,.298f,"original root local Y");Near(fx.RootLocalPosition(id)!.Value.Z,-.507f,"original root local reflected Z");
            Check(fx.VisibleParticleCount==3,"source delayed UV particles are not yet born");
            var first=fx.Samples().Single(x=>x.SourceFileId=="198660539985927052");Near(first.Size.X,1.45f*1.2f*.1784049f,"original Hermite start size");
            Check(fx.PlayImpact(11017,10,1,2,socket,3,5)==0&&fx.LastDiagnostic=="duplicate-impact","replayed event deduplicated");
            Capture("spawn",fx);fx.Advance(.03);Check(fx.VisibleParticleCount==5,"source .04/1.39 birth delay");Check(fx.Samples().Count(x=>x.SheetFrame==0)==2,"source5x4 sheet begins frame0");Capture("30ms",fx);
            fx.Advance(.10);Check(fx.Samples().Where(x=>x.SheetFrame>=0).All(x=>x.SheetFrame>0),"actual UV frame advances");
            var old=fx.Samples()[0].Position;model.Position+=new Vector3(1,0,0);fx.Advance(0);Near(fx.Samples()[0].Position.X,old.X+1,"source local simulation follows moving target");
            model.RotateY(.2f);fx.Advance(0);Check(!socket.GlobalBasis.Orthonormalized().IsEqualApprox(Basis.Identity),"identity is set on spawn only; subsequent source parent motion preserved");Capture("130ms-follow",fx);
            sort._Process(0);var meshes=Walk(model).OfType<MeshInstance3D>().Where(x=>x.HasMeta("source_particle_file_id")).ToArray();
            float order4=meshes.Single(x=>x.GetMeta("source_particle_file_id").AsString()=="198325196527643254").SortingOffset;
            float order2=meshes.Single(x=>x.GetMeta("source_particle_file_id").AsString()=="198984903684735295").SortingOffset;
            Check(order4>order2,"actual original renderer order4 sorts above order2");
            fx.Advance(.08);Check(fx.VisibleParticleCount==1,"original short particles expire under1.39simulationSpeed");Capture("210ms",fx);
            fx.Advance(.1);Check(fx.VisibleParticleCount==0&&fx.ActiveEffectCount==1,"particle death distinct from1.5sEffectInstance life");Capture("310ms",fx);
            fx.Advance(1.2);Check(fx.ActiveEffectCount==0&&reasons.Contains("source-lifetime"),"actual1.5s effect release");await Frame();Check(!Walk(model).Any(x=>x.Name.ToString().StartsWith("OriginalParticle_")),"effect nodes truly freed from source target");
            Check(fx.PlayImpact(11017,10,1,2,socket,3,5)==0,"completed event replay still deduplicated");
            id=fx.PlayImpact(11017,10,1,2,socket,3,6);Check(id>0,"new target generation is distinct");fx.Despawn(2,5);Check(fx.ActiveEffectCount==1,"old generation removal cannot kill new life effect");fx.Despawn(2,6);Check(fx.ActiveEffectCount==0,"matching target generation cleanup");
            fx.PlayImpact(11017,11,1,2,socket);fx.StopCast(11,1);Check(fx.ActiveEffectCount==0&&reasons.Contains("cast-stopped"),"cast cancel stops actual nodes");
            id=fx.PlayImpact(11017,12,1,2,socket);fx.Stop(id);Check(fx.ActiveEffectCount==0,"explicit handle stop");
            fx.PlayImpact(11017,13,1,2,socket);fx.Despawn(1);Check(fx.ActiveEffectCount==0,"owner despawn cleanup");
            for(int i=0;i<SourceSpellEffects.MaximumEffects;i++)Check(fx.PlayImpact(11017,100+i,1,2,socket)>0,"bounded source effect admitted");
            Check(fx.PlayImpact(11017,999,1,2,socket)==0&&fx.LastDiagnostic=="source-effect-capacity","capacity refused without generic substitute");
            fx.Clear();await Frame();Check(fx.ActiveEffectCount==0&&fx.ActiveParticleCount==0&&!Walk(model).Any(x=>x.Name.ToString().StartsWith("OriginalParticle_")),"map clear truly removes all particles");
            fx.PlayImpact(11017,2000,1,2,socket);model.QueueFree();await Frame();fx.Advance(.01);Check(fx.ActiveEffectCount==0,"freed target destruction cleans source effect");
            Check(fx.SpawnedCount==fx.ReleasedCount,"spawn/release accounting balanced");
            fx.QueueFree();SourceModelLoader.Clear();await Frame();sort._Process(0);sort.QueueFree();
            using var result=Godot.FileAccess.Open("user://spell-effects-result.json",Godot.FileAccess.ModeFlags.Write);
            result.StoreString(JsonSerializer.Serialize(new{passed=true,checks=_checks,frames=_frames,originalTargetModel="monster_10001",pixelParityVerified=false,gameplayHostModified=false},new JsonSerializerOptions{WriteIndented=true}));
            GD.Print("SOURCE_SPELL_EFFECTS_PROBE_OK checks="+_checks+" source_layers=5 original_target=true explicit_lifecycle=true");GetTree().Quit(0);
        }
        catch(Exception e){GD.PrintErr("SOURCE_SPELL_EFFECTS_PROBE_FAILED "+e);GetTree().Quit(1);}
    }
    private void Capture(string moment,SourceSpellEffects fx)=>_frames.Add(new{moment,particles=fx.Samples().Select(p=>new{p.SourceFileId,p.Visible,position=new[]{p.Position.X,p.Position.Y,p.Position.Z},size=new[]{p.Size.X,p.Size.Y,p.Size.Z},p.SheetFrame}).ToArray()});
}
