using System.Text.Json;
using System.Reflection;
using System.Runtime.Loader;
using Jianxia2.Shared.ConfiguredWorld;
static class PresentationLegacyWireProbe
{
 internal static void Run()
 {
  var context=new AssemblyLoadContext("readonly-old-shared",true);
  try
  {
   var assembly=context.LoadFromAssemblyPath("/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0/Jianxia2.Shared.dll");
   var contract=assembly.GetType("Jianxia2.Shared.ConfiguredWorld.NewConfiguredWorldContract")!;
   var json=(JsonSerializerOptions)contract.GetField("Json",BindingFlags.Public|BindingFlags.Static)!.GetValue(null)!;
   int checks=0;
   void Compare(object current,string name)
   {
    var type=assembly.GetType("Jianxia2.Shared.ConfiguredWorld."+name)!;var wire=JsonSerializer.SerializeToUtf8Bytes(current,current.GetType(),NewConfiguredWorldContract.Json);
    var old=JsonSerializer.Deserialize(wire,type,json)!;
    if(!wire.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(old,type,json)))throw new Exception("old byte shape changed: "+name);checks++;
    using var doc=JsonDocument.Parse(wire);var fields=doc.RootElement.EnumerateObject().ToDictionary(p=>p.Name,p=>p.Value.Clone());fields["windupPresentationMode"]=JsonSerializer.SerializeToElement(NewFieldWindupPresentation.Mode);
    bool rejected=false;try{JsonSerializer.Deserialize(JsonSerializer.SerializeToUtf8Bytes(fields),type,json);}catch(JsonException){rejected=true;}
    if(!rejected)throw new Exception("old strict parser accepted unknown capability");checks++;
   }
   Compare(new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"test","test",new string('a',64),"fixture-not-a-credential"),"NewConfiguredWorldJoinRequest");
   Compare(new NewConfiguredWorldJoinResult(false,"test",new string('a',64),null),"NewConfiguredWorldJoinResult");
   Console.WriteLine($"PASS {checks} actual cached old Shared wire compatibility checks; old DLL MVID {assembly.ManifestModule.ModuleVersionId}; no old server process");
  }
  finally{context.Unload();}
 }
}
