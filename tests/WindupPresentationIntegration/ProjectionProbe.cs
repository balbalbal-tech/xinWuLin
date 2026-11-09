using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
static class ProjectionProbe
{
 static int checks;static void Check(bool ok,string name){checks++;if(!ok)throw new Exception(name);}
 internal static void Remaining()
 {
  var registry=All31Registry.LoadFile(Path.GetFullPath("config/new-configured-world/all31-monster-registry.v1.json"));var n=JsonNode.Parse(File.ReadAllText("config/new-configured-world/field-prototype-policy.new.v4.json"))!;n["enabled"]=true;
  var bundle=NewMapScopedFieldPolicyBundle.Parse(JsonSerializer.SerializeToUtf8Bytes(n),registry);var cfg=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(File.ReadAllBytes("config/configured-world/maps.v1.json"),NewConfiguredWorldContract.Json)!;
  var catalog=NewConfiguredWorldCatalog.Compile(JsonSerializer.SerializeToUtf8Bytes(cfg with{Maps=cfg.Maps.Where(m=>m.ClientMapId is 9 or 39).ToArray()},NewConfiguredWorldContract.Json),resource=>File.ReadAllBytes("/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/client/assets/maps/"+resource.ResourceName+"/navigation.json.gz"));
  using var f=new CoreFeedbackProbe.Fixture("projection-remaining-1",registry,bundle,catalog,NewFieldPlayerHealthConfiguration.InterruptTiming,"tests/WindupPresentationIntegration/runtime");f.Hit();f.Time.Now=800;
  var field=typeof(NewMapScopedFieldAiController).GetField("windupLife",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!;var original=(Func<long>)field.GetValue(f.Ai)!;bool refused=false;
  field.SetValue(f.Ai,(Func<long>)(()=>{refused=!f.Ai.TryObserveWindupPresentation(out _);return original();}));f.Begin();field.SetValue(f.Ai,original);Check(refused,"reentrant beginningWindup projection fails without fake empty");f.Transfer(true);
  Console.WriteLine("PASS_WINDUP_LIFECYCLE actual owned transfer/new authority empty/retired old/failing life callback plus reentrant begin; not TCP transfer");
 }

 internal static void Run()
 {
  var registry=All31Registry.LoadFile(Path.GetFullPath("config/new-configured-world/all31-monster-registry.v1.json"));var n=JsonNode.Parse(File.ReadAllText("config/new-configured-world/field-prototype-policy.new.v4.json"))!;n["enabled"]=true;
  var bundle=NewMapScopedFieldPolicyBundle.Parse(JsonSerializer.SerializeToUtf8Bytes(n),registry);var cfg=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(File.ReadAllBytes("config/configured-world/maps.v1.json"),NewConfiguredWorldContract.Json)!;
  var catalog=NewConfiguredWorldCatalog.Compile(JsonSerializer.SerializeToUtf8Bytes(cfg with{Maps=cfg.Maps.Where(m=>m.ClientMapId is 9 or 39).ToArray()},NewConfiguredWorldContract.Json),resource=>File.ReadAllBytes("/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/client/assets/maps/"+resource.ResourceName+"/navigation.json.gz"));
  using(var f=new CoreFeedbackProbe.Fixture("projection-1",registry,bundle,catalog,NewFieldPlayerHealthConfiguration.InterruptTiming,"tests/WindupPresentationIntegration/runtime"))
  {
   Check(f.Ai.TryObserveWindupPresentation(out var empty)&&empty.Length==0,"successful empty before cast");f.Hit();f.Time.Now=800;var first=f.Begin();Check(f.Ai.TryObserveWindupPresentation(out var start)&&start.Length==1&&ReferenceEquals(start[0].Intent,first),"real exact pending intent projection");Check(start[0].ElapsedMilliseconds==0&&start[0].RemainingMilliseconds==500,"relative times not server clock");f.Time.Now=900;Check(f.Ai.TryObserveWindupPresentation(out var later)&&later[0].ElapsedMilliseconds==100&&later[0].RemainingMilliseconds==400,"same fixed duration advances");
   Check(f.Hit().Damage==25,"actual Core positive hit");Check(f.Ai.TryObserveWindupPresentation(out empty)&&empty.Length==0,"real interruption yields successful empty");f.Time.Now=4000;var next=f.Begin();Check(next.ProtectedFromHit,"actual next protected");Check(f.Hit().Damage==25,"actual protected positive hit");Check(f.Ai.TryObserveWindupPresentation(out var kept)&&kept.Length==1&&ReferenceEquals(kept[0].Intent,next),"protected actual intent survives updated HP");Check(kept[0].Pose.TargetRevision>next.Start.TargetRevision,"projection uses current revision not old cue revision");
   f.Time.Now=next.Due;Check(f.Ai.TryObserveWindupPresentation(out empty)&&empty.Length==0,"due snapshot no active windup without pretending impact");Check(f.Health.TryWindupImpact(next,out _)&&f.Health.Snapshot().Hp==90,"projection does not consume damage intent");f.Ai.Dispose();Check(!f.Ai.TryObserveWindupPresentation(out _),"retired is failure not successful empty");
  }
  using(var f=new CoreFeedbackProbe.Fixture("projection-old-1",registry,bundle,catalog,NewFieldPlayerHealthConfiguration.WindupTiming,"tests/WindupPresentationIntegration/runtime"))
  {int reads=0;f.Time.ReadOverride=()=>{reads++;return f.Time.Now;};Check(!f.Ai.TryObserveWindupPresentation(out _),"old timing unsupported");Check(reads==0,"old mode no new clock side effect");}
  Console.WriteLine("PASS_WINDUP_PROJECTION "+checks+" actual Core/authority/controller; no TCP");
 }
}
