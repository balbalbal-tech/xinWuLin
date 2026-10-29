using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace StaticCompositionQa;
public partial class StaticCompositionProbe : Node
{
 public override async void _Ready()
 {
  int exit=1;
  try
  {
   await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   string project=ProjectSettings.GlobalizePath("res://");
   var loaded=new[]{typeof(ActorView).Assembly,typeof(NativeModelState).Assembly}.Select(ActualProductIdentity.ReadLoadedEvidence).ToArray();
   using var pins=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(project,"assembly-pins.json")));
   if(pins.RootElement.GetArrayLength()!=2)throw new InvalidDataException("exact_two_product_pins");
   foreach(var pin in pins.RootElement.EnumerateArray())if(loaded.Single(a=>a.name==pin.GetProperty("name").GetString()).sha256!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("actual_product_assembly_mismatch");
   using var fixture=new StaticMountedFixture(this,project,37,214);
   var pose=UnscopedStaticOwnerProbe.Run(fixture,new uint[]{32286,32287,32288,32289});
   var receipt=await StaticReceiptProbe.Run(this,fixture,100032286u);
   var expectedPose=JsonSerializer.Deserialize<string[]>(File.ReadAllBytes(Path.Combine(project,"pose-expected.json")))!;
   var expectedReceipt=JsonSerializer.Deserialize<string[]>(File.ReadAllBytes(Path.Combine(project,"receipt-expected.json")))!;
   if(!pose.SequenceEqual(expectedPose)||!receipt.SequenceEqual(expectedReceipt))throw new InvalidDataException("static_exact_ordered_checks");
   GD.Print(JsonSerializer.Serialize(new{status="PASS",scope="isolated_native_projection_only_simulated_client_health_no_TCP",poseChecks=pose,receiptChecks=receipt,loaded}));exit=0;
  }
  catch(Exception e){GD.PrintErr(e.ToString());}
  GetTree().Quit(exit);
 }
}
