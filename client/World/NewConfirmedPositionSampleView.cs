using Godot;
namespace Jianxia2.Client.World;
// NEW optional spatial samples. Never joins points or changes actor/navigation state.
internal partial class NewConfirmedPositionSampleView:Node3D
{
 private readonly NewConfirmedPositionSamples samples=new();
 private readonly List<Vector3> rendered=new();
 private CheckButton? toggle;private MultiMesh? instances;private SphereMesh? dot;private StandardMaterial3D? material;
 internal bool Enabled=>toggle?.ButtonPressed==true;
 public override void _Ready()
 {
  var canvas=new CanvasLayer();AddChild(canvas);
  toggle=new CheckButton{Text="显示已确认位置采样",TooltipText="NEW 已收到的角色位置点，最多128点；不是完整经过路线或剩余路线。",Position=new Vector2(16,112),ButtonPressed=false};canvas.AddChild(toggle);
  toggle.Toggled+=_=>ClearSamples();
  material=new StandardMaterial3D{ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,AlbedoColor=new Color(.25f,.7f,.8f,.65f),Transparency=BaseMaterial3D.TransparencyEnum.Alpha};
  dot=new SphereMesh{Radius=.035f,Height=.07f,RadialSegments=8,Rings=4,Material=material};
  instances=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,Mesh=dot,InstanceCount=NewConfirmedPositionSamples.Capacity,VisibleInstanceCount=0};
  AddChild(new MultiMeshInstance3D{Multimesh=instances,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
 }
 internal void ClearSamples(){samples.Clear();rendered.Clear();if(instances is not null)instances.VisibleInstanceCount=0;}
 internal void Observe(double x,double z,Vector3 renderedPoint)
 {
  if(!Enabled||instances is null||!renderedPoint.IsFinite()||!samples.Add(x,z))return;
  if(rendered.Count==NewConfirmedPositionSamples.Capacity)rendered.RemoveAt(0);
  rendered.Add(renderedPoint+new Vector3(0,.045f,0));
  for(int i=0;i<rendered.Count;i++)instances.SetInstanceTransform(i,new Transform3D(Basis.Identity,rendered[i]));
  instances.VisibleInstanceCount=rendered.Count;
 }
 public override void _ExitTree(){instances?.Dispose();dot?.Dispose();material?.Dispose();instances=null;dot=null;material=null;samples.Clear();rendered.Clear();}
}
