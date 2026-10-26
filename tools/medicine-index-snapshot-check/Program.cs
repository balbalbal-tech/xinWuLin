extern alias baseline;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Old = baseline::Jianxia2.BusinessHost.ConfiguredMedicineCatalog;
static void Must(bool ok,string code){if(!ok)throw new Exception(code);}
static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
if(args.Length!=2)throw new ArgumentException("resource directory; expected baseline SHA-256 required");
Must(Sha(File.ReadAllBytes(typeof(Old).Assembly.Location))==args[1],"baseline_sha");
string dir=Path.Combine(AppContext.BaseDirectory,"MobileMedicine","Resources");Directory.CreateDirectory(dir);
foreach(string name in new[]{"usable.txt","execution-profiles.v2.json","configured-supply.v3.json","NEW-single-percent-policy.v3.json"})File.Copy(Path.Combine(args[0],name),Path.Combine(dir,name),true);
string indexPath=Path.Combine(dir,"configured-supply.v3.json");byte[] originalIndex=File.ReadAllBytes(indexPath);
try
{
 string oldJson=JsonSerializer.Serialize(Old.Active());string newJson=JsonSerializer.Serialize(ConfiguredMedicineCatalog.Active());
 Must(oldJson==newJson,"default_descriptor_json_parity");
 Must(JsonSerializer.Serialize(Old.ArchivedDefinitions().ToArray())==JsonSerializer.Serialize(ConfiguredMedicineCatalog.ArchivedDefinitions().ToArray()),"default_archive_json_parity");
 byte[] a=File.ReadAllBytes(Path.Combine(dir,"NEW-single-percent-policy.v3.json"));string shaA=Sha(a);
 var bNode=JsonNode.Parse(a)!;bNode["ClientType"]=900423;byte[] b=JsonSerializer.SerializeToUtf8Bytes(bNode);string shaB=Sha(b);
 File.WriteAllBytes(Path.Combine(dir,"snapshot-B.json"),b);
 byte[] Index(string sha,string file)=>JsonSerializer.SerializeToUtf8Bytes(new{Version=3,Enabled=false,ActivePolicySha256=sha,Policies=new[]{new{Sha256=sha,File=file}}});
 byte[] indexA=Index(shaA,"NEW-single-percent-policy.v3.json"),indexB=Index(shaB,"snapshot-B.json");
 foreach(var (index,client) in new[]{(indexA,900422u),(indexB,900423u)})
 {
  File.WriteAllBytes(indexPath,index);
  Must(Old.Active().ClientType==client&&ConfiguredMedicineCatalog.Active().ClientType==client,"each_complete_snapshot_valid");
 }
 File.WriteAllBytes(indexPath,indexA);var oldDeferred=Old.ArchivedDefinitions();var newDeferred=ConfiguredMedicineCatalog.ArchivedDefinitions();
 File.WriteAllBytes(indexPath,indexB);
 bool oldMissing=false;try{_=oldDeferred.ToArray();}catch(InvalidDataException e)when(e.Message=="configured_medicine_policy_archive_missing"){oldMissing=true;}
 Must(oldMissing,"old_mixed_read_reproduced");
 Must(newDeferred.Single().ClientType==900422,"captured_archive_A_survives_index_switch");
 Must(ConfiguredMedicineCatalog.Active().ClientType==900423,"next_call_observes_B_not_cached");
 // Policy bytes are still authenticated at enumeration, not captured or bypassed.
 File.WriteAllBytes(indexPath,indexA);var tamperDeferred=ConfiguredMedicineCatalog.ArchivedDefinitions();
 string aPath=Path.Combine(dir,"NEW-single-percent-policy.v3.json");File.WriteAllBytes(aPath,[..a,32]);
 bool hashRejected=false;try{_=tamperDeferred.ToArray();}catch(InvalidDataException e)when(e.Message=="configured_medicine_policy_hash"){hashRejected=true;}
 File.WriteAllBytes(aPath,a);Must(hashRejected,"policy_hash_still_checked_at_read");
 Console.WriteLine("PASS scope=catalog-component;defaultDescriptorAndArchiveJsonEqual=true;validCompleteSnapshots=2;oldMixedIndexArchiveMissing=true;capturedEnumeration=A;nextActive=B;policyTamperRejected=true;noStageSaveGameplay=true");
}
finally{File.WriteAllBytes(indexPath,originalIndex);}
