using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
static class EnrageProfileProbe
{
 internal static void Extra()
 {
  int checks=0;void Check(bool yes,string name){if(!yes)throw new Exception(name);checks++;}
  NewFieldProactiveConfiguration Config(string profile,bool enabled){var n=JsonNode.Parse(File.ReadAllText("config/new-configured-world/field-proactive.new.v1.json"))!;n["profile"]=profile;n["enabled"]=enabled;return NewFieldProactiveConfiguration.Parse(JsonSerializer.SerializeToUtf8Bytes(n));}
  var old=Config(NewFieldProactiveConfiguration.Profile,true);string canonical=JsonSerializer.Serialize(new{version=1,profile=NewFieldProactiveConfiguration.Profile,enabled=true,mapId=93,prototypeId=2009,vision=6d,intervalMilliseconds=250});Check(old.Canonical==canonical,"old canonical bytes unchanged");
  Check(old.WrapIdentity("base")==JsonSerializer.Serialize(new{version=1,profile=NewFieldProactiveConfiguration.Profile,configuration=canonical,baseIdentity="base"})+"\n","old outer marker bytes unchanged");
  bool rejected=false;try{Config("unknown",true);}catch(InvalidDataException){rejected=true;}Check(rejected,"unknown profile rejected");
  var shipped=NewFieldProactiveConfiguration.Parse(File.ReadAllBytes("config/new-configured-world/field-proactive-interrupt-enrage.new.v1.json"));Check(!shipped.Enabled&&shipped.RequiresHitInterrupt,"new shipped configuration is disabled");
  foreach(string profile in new[]{NewFieldProactiveConfiguration.Profile,NewFieldProactiveConfiguration.InterruptProfile,NewFieldProactiveConfiguration.EnrageProfile})
  {
   var config=Config(profile,true);string folder=Path.GetFullPath("tests/EnrageWindup/runtime/proactive-profile-extra-1/"+profile);Directory.CreateDirectory(folder);string file=Path.Combine(folder,NewConfiguredManualLevelWorldSave.Marker);
   File.WriteAllText(file,config.WrapIdentity("base"));var before=File.ReadAllBytes(file);rejected=false;try{NewFieldProactiveConfiguration.PreflightRoot(folder,Config(profile,false));}catch(InvalidDataException){rejected=true;}Check(rejected&&before.SequenceEqual(File.ReadAllBytes(file)),"disabled configuration cannot open active root");
   var envelope=JsonNode.Parse(config.WrapIdentity("base"))!;envelope["configuration"]=Config(profile==NewFieldProactiveConfiguration.Profile?NewFieldProactiveConfiguration.InterruptProfile:NewFieldProactiveConfiguration.Profile,true).Canonical;var tampered=Path.Combine(folder,"inner");Directory.CreateDirectory(tampered);var marker=Path.Combine(tampered,NewConfiguredManualLevelWorldSave.Marker);File.WriteAllText(marker,envelope.ToJsonString());before=File.ReadAllBytes(marker);rejected=false;try{NewFieldProactiveConfiguration.PreflightRoot(tampered,config);}catch(InvalidDataException){rejected=true;}Check(rejected&&before.SequenceEqual(File.ReadAllBytes(marker)),"outer match cannot hide foreign inner configuration");
  }
  Console.WriteLine($"PASS {checks} old byte identity/default/unknown/disabled/inner-profile guards");
 }
 internal static void Run()
 {
  int checks=0;void Check(bool yes,string message){if(!yes)throw new Exception(message);checks++;}
  var registry=All31Registry.LoadFile(Path.GetFullPath("config/new-configured-world/all31-monster-registry.v1.json"));
  var field=JsonNode.Parse(File.ReadAllText("config/new-configured-world/field-prototype-policy.new.v4.json"))!;field["enabled"]=true;
  NewFieldProactiveConfiguration Config(string profile){var node=JsonNode.Parse(File.ReadAllText("config/new-configured-world/field-proactive.new.v1.json"))!;node["enabled"]=true;node["profile"]=profile;return NewFieldProactiveConfiguration.Parse(JsonSerializer.SerializeToUtf8Bytes(node));}
  foreach(string profile in new[]{NewFieldProactiveConfiguration.Profile,NewFieldProactiveConfiguration.InterruptProfile,NewFieldProactiveConfiguration.EnrageProfile})
  foreach(string timing in new[]{NewFieldPlayerHealthConfiguration.InstantTiming,NewFieldPlayerHealthConfiguration.WindupTiming,NewFieldPlayerHealthConfiguration.InterruptTiming})
  {
   var bundle=NewMapScopedFieldPolicyBundle.Parse(JsonSerializer.SerializeToUtf8Bytes(field),registry);
   var node=JsonNode.Parse(File.ReadAllText("config/new-configured-world/player-health.new.v2.json"))!;node["enabled"]=true;node["damageTiming"]=timing;
   var health=NewFieldPlayerHealthConfiguration.Parse(JsonSerializer.SerializeToUtf8Bytes(node));health.BindBundle(bundle);var config=Config(profile);bool accepted=false;try{config.BindBundle(bundle,health);accepted=true;}catch(InvalidDataException){}
   Check(accepted==(profile!=NewFieldProactiveConfiguration.Profile?timing==NewFieldPlayerHealthConfiguration.InterruptTiming:timing==NewFieldPlayerHealthConfiguration.WindupTiming),"exact old/new Bind timing matrix");
  }
  string root=Path.GetFullPath("tests/EnrageWindup/runtime/proactive-profile-matrix-1");Directory.CreateDirectory(root);
  foreach(string profile in new[]{NewFieldProactiveConfiguration.Profile,NewFieldProactiveConfiguration.InterruptProfile,NewFieldProactiveConfiguration.EnrageProfile})
  {
   var config=Config(profile);var folder=Path.Combine(root,profile);Directory.CreateDirectory(folder);var file=Path.Combine(folder,NewConfiguredManualLevelWorldSave.Marker);File.WriteAllText(file,config.WrapIdentity("unchanged-base"));var before=File.ReadAllBytes(file);
   NewFieldProactiveConfiguration.PreflightRoot(folder,Config(profile));checks++;
   foreach(var other in new NewFieldProactiveConfiguration?[]{null,Config(NewFieldProactiveConfiguration.Profile),Config(NewFieldProactiveConfiguration.InterruptProfile),Config(NewFieldProactiveConfiguration.EnrageProfile)}.Where(c=>c is null||c.Canonical!=config.Canonical))
   {bool rejected=false;try{NewFieldProactiveConfiguration.PreflightRoot(folder,other);}catch(InvalidDataException){rejected=true;}Check(rejected&&before.SequenceEqual(File.ReadAllBytes(file)),"foreign/absent configuration rejects before root mutation");}
  }
  Console.WriteLine($"PASS {checks} real proactive profile Bind/preflight matrix checks");
 }
}
