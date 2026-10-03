using System.Security.Cryptography;using System.Text;using System.Text.Json;
using Jianxia2.GS;using Jianxia2.Server.GS.Files;using Jianxia2.Server.GS.Actors;using Jianxia2.Server.GS.ConfigNpcPool;using Recovered.GS.Configuration;
class Program
{
 static int checks;static void Check(bool ok,string name){checks++;if(!ok)throw new Exception(name);}
 static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
 static void Main(string[] args)
 {
  if(args.Length!=4)throw new ArgumentException("Expected explicit original settings PAK, complete override INI, profile manifest and output JSON");
  var package=File.ReadAllBytes(args[0]);var profile=File.ReadAllBytes(args[1]);using var manifest=JsonDocument.Parse(File.ReadAllBytes(args[2]));var m=manifest.RootElement;
  Check(package.Length==3532496&&Sha(package)=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0","original package bytes pinned");
  var pak=new Recovered_KapkArchive(package);var path="\\settings\\game_setting.ini"u8.ToArray();var id=Recovered_KapkArchive.FilenameHash(path);Check(id==0x69c6b8e1,"fixed source ID");var actual=pak.Read(path);
  Check(actual.Length==141&&Sha(actual)=="d23ccd853b3b1f3372d82257155a7208414f827c5b438f5a9087824b6589d264","original complete member pinned");
  var marker="MaxNpcCount=60000"u8.ToArray();int at=actual.AsSpan().IndexOf(marker);Check(at>=0&&actual.AsSpan(at+marker.Length).IndexOf(marker)<0,"exactly one original key span");
  byte[] expected=[..actual.AsSpan(0,at),.."MaxNpcCount=2000"u8,..actual.AsSpan(at+marker.Length)];
  Check(profile.SequenceEqual(expected),"every other original byte including CRLF preserved");Check(profile.Length==140,"only one digit removed");Check(Sha(profile)=="1eca4abab64e1807227cb9affee0115f5ea140b5075deab78d6cdd3667069fa8","approved full profile hash");
  Check(m.GetProperty("profileBytes").GetInt32()==profile.Length&&m.GetProperty("profileSha256").GetString()==Sha(profile),"profile manifest bytes");
  Check(m.GetProperty("originalMemberSha256").GetString()==Sha(actual)&&m.GetProperty("originalSettingsPakSha256").GetString()==Sha(package),"manifest original provenance");
  Check(m.GetProperty("virtualRequestedPathHex").GetString()==Convert.ToHexString(path).ToLowerInvariant(),"fixed virtual binding");
  Check(!m.GetProperty("runtimeCapacityVerified").GetBoolean()&&!m.GetProperty("serverAutomaticallyActivated").GetBoolean()&&!m.GetProperty("originalPakIncluded").GetBoolean(),"profile does not claim runtime capacity");
  Check(m.GetProperty("sourceIndexSlots").GetInt32()==2000&&m.GetProperty("blockCount").GetInt32()==10,"exact source registry dimensions");
  Check(m.GetProperty("reservedLocalZeroSlots").GetInt32()==10&&m.GetProperty("usableIndexSlots").GetInt32()==1990,"reserved block zero indices not counted usable");
  Check(m.GetProperty("requestedFirstBlockRoots").GetInt32()==199&&m.GetProperty("deploymentOverrideMaximum").GetInt32()==2000,"deployment profile domain");
  var before=new KIniFile(actual);var after=new KIniFile(profile);string[] keys={"MaxSubWorldCount","MaxPlayerCount","MaxItemCount","MaxObjCount","MaxMissleCount","MaxMissileCount","MaxWeaponEffectCount"};int[] defaults={400,1200,300000,20000,50000,50000,30000};
  for(int i=0;i<keys.Length;i++){var key=Encoding.ASCII.GetBytes(keys[i]);var b=before.Recovered_GetInteger("ServerConfig"u8,key,defaults[i]);var a=after.Recovered_GetInteger("ServerConfig"u8,key,defaults[i]);Check(a==b,"all unrelated getter status/value preserved: "+keys[i]);}
  Check(before.Recovered_GetInteger("ServerConfig"u8,"MaxNpcCount"u8,30000).Value==60000,"old maximum");Check(after.Recovered_GetInteger("ServerConfig"u8,"MaxNpcCount"u8,30000).Value==2000,"new explicit maximum");
  Check(after.Recovered_GetInteger("ServerConfig"u8,"MaxPlayerCount"u8,1200).Value==1800,"actual Player value preserved");
  var minimal="[ServerConfig]\r\nMaxNpcCount=2000\r\n"u8.ToArray();Check(!minimal.SequenceEqual(expected),"two-line substitute fails full-byte comparison");Check(new KIniFile(minimal).Recovered_GetInteger("ServerConfig"u8,"MaxPlayerCount"u8,1200).Value==1200,"minimal profile would wrongly change Player field");
  var loose=new Recovered_LooseMemoryFile(path,profile,"self-server-explicit-npc-capacity-2000");
  var source=new Recovered_GsFileSource([new(2,"original-settings_s.pak",pak)],[loose]);
  // Keep this test explicitly on the existing eight-root audit policy even after a future
  // compact runtime introduces a different supported199-root capacity policy.
  var limits=new New_NpcColdPoolLimits(new New_NpcBlockLimits(MaximumOwnedRoots:8,MaximumRegistrySlots:4096),MaximumDenseHelpers:64,MaximumSourceMetadataLogicalBytes:65536);
  var result=Recovered_ConfigNpcPool.Recovered_InitializeFromFileSource(source,limits);var o=result.Observation;
  Check(o.SourceMaximum==2000&&o.SignedDivisionStride==200&&o.RequestedFirstBlockRoots==199,"actual reader computes2000/200/199");
  Check(o.IntegerGetterStatus==1&&o.GetterCallsCompleted==7&&o.OriginalGlobalConfigLoaderReturn==1,"all original getters complete");Check(o.OpenedByteLength==140&&o.OpenedBytesSha256==Sha(profile),"effective bytes from full override");
  Check(o.OriginalFileOrigin!.Kind==Recovered_FileOriginKind.LooseMemory&&o.OriginalFileOrigin.SourceId=="self-server-explicit-npc-capacity-2000","explicit override origin");Check(o.OriginalFileOrigin.RequestedPathHex==Convert.ToHexString(path)&&o.OriginalFileOrigin.PackageFileId is null,"raw request retained and no false PAK provenance");
  Check(result.Status==New_ConfigNpcPoolStatus.NewColdPoolStopped,"existing audit capacity honestly refuses199 roots");Check(result.PoolInitialization!.Value.Status==New_NpcColdInitializationStatus.NewRejectedBeforeConstruction,"whole first-block rejection before construction");Check(result.OwnedPool is null&&result.PoolInitialization.Value.FirstBlock is null,"no shortened or dummy first block");Check(result.PoolInitialization.Value.NewFailure!.Contains("first-block"),"root/child admission not input parsing failure");Check(!result.ServerReady,"not running server");
  var originalAgain=Recovered_ConfigNpcPool.Recovered_InitializeFromFileSource(new([new(2,"original-settings_s.pak",pak)],[]));Check(originalAgain.Observation.SourceMaximum==60000&&originalAgain.Observation.OpenedBytesSha256==Sha(actual),"without explicit override original still60000");
  Check(Sha(File.ReadAllBytes(args[0]))==Sha(package),"source PAK unchanged on disk");Check(Sha(pak.Read(path))==Sha(actual),"source member unchanged");
  var profileHash=Sha(profile);Array.Fill(profile,(byte)0);Check(source.Read(path).Bytes.SequenceEqual(expected),"loose observation owns immutable full bytes");
  File.WriteAllText(args[3],JsonSerializer.Serialize(new{assertions=checks,configurationVerified=true,runtimeCapacityVerified=false,actual199RootPoolConstructed=false,sourcePackageSha256=Sha(package),originalMemberSha256=Sha(actual),profileSha256=profileHash,originalBytes=actual.Length,profileBytes=expected.Length,onlyChangedField="[ServerConfig] MaxNpcCount:60000->2000",maximum=2000,stride=200,requestedFirstBlockRoots=199,explicitAuditOwnedRootBudget=8,result.Status,result.Observation,poolStatus=result.PoolInitialization.Value.Status,ServerReady=false},new JsonSerializerOptions{WriteIndented=true})+"\n");
  Console.WriteLine($"NPC_CAPACITY_2000_PROFILE_PASS assertions={checks}; full-file override and original PAK verified;199-root capacity remains explicitly unverified/rejected by audit policy");
 }
}
