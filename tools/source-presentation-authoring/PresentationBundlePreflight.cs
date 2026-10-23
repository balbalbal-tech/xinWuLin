using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessHost;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Shared.SourceWorld;
namespace Jianxia2.SourcePresentationAuthoring;
internal static class PresentationBundlePreflight
{
 internal static void Resources(string root,SourceVisualClientDescriptor d,string manifestBlob)
 {
  Input.Require(d.PresentationKind==SourceVisualPresentationKind.FixedIdleOnly,"idle_only_resource");
  static string Blob(byte[] bytes){using var h=IncrementalHash.CreateHash(HashAlgorithmName.SHA1);h.AppendData(Encoding.ASCII.GetBytes("blob "+bytes.Length+"\0"));h.AppendData(bytes);return Convert.ToHexString(h.GetHashAndReset()).ToLowerInvariant();}
  foreach(var (path,pin,budget) in new[]{(d.Scene,d.SceneGitBlob,8*1024*1024),(d.BufferPath,d.BufferGitBlob,32*1024*1024),(d.TexturePath,d.TextureGitBlob,16*1024*1024),("res://assets/characters/manifest.json",manifestBlob,16*1024*1024)})
  {Input.Require(path.StartsWith("res://assets/characters/",StringComparison.Ordinal),"resource_path");Input.Hex(pin,40);var b=Input.Read(Path.Combine(root,path[6..]),budget);Input.Require(Blob(b)==pin,"reviewed_resource_blob");if(path==d.BufferPath)Input.Require(b.Length==d.BufferByteLength,"resource_buffer_size");}
  // Whole-byte pins are inherited from the externally pinned reviewed descriptor evidence.
  // This is not a replacement for the client's structural/imported animation checks.
 }
 internal static void Finish(AuthoringRequest r,string output,string prepared,string maps,string hostMobileNav,string projection,string adventure,
  SourceWorldLaunchConfiguration c,SourceWorldStartup startup,string requestSha)
 {
  string[] host=["--mobile-bootstrap-profile",SourceWorldWire.Profile,"--mobile-bootstrap-projection",projection,
   "--mobile-source-world-config",Path.Combine(prepared,"launch.json"),"--business-data",r.BusinessDataPath,"--maps",maps,
   "--data-dir",r.SaveDirectory,"--adventure-navigation",adventure,"--mobile-navigation",hostMobileNav,"--mobile-map",r.MobileMapId.ToString(System.Globalization.CultureInfo.InvariantCulture),"--port",r.Port.ToString(System.Globalization.CultureInfo.InvariantCulture)];
  // Parse is a read-only production option validator. It does not invoke Program/Main or prepare a save.
  var parsed=MobileBootstrapLaunch.Parse(host);Input.Require(parsed?.SourceWorld?.Identity==startup.Identity,"host_argument_identity");
  var client=new List<string>{"--business-world-profile","mobile-decompressed-bootstrap-v1","--mobile-bootstrap-profile",SourceWorldWire.Profile,
   "--mobile-dynamic-catalog-mode",c.DynamicCatalogMode!,"--mobile-source-world-contract",Path.Combine(prepared,"public-contract.json"),
   "--mobile-source-visual-catalog",c.VisualCatalogPath,"--mobile-source-visual-evidence",c.VisualEvidencePath,"--mobile-source-visual-pin",c.VisualEvidenceSha256!,"--business-port",r.Port.ToString(System.Globalization.CultureInfo.InvariantCulture)};
  if(c.FixedPopulation is {} f)client.AddRange(["--mobile-fixed-contract",Path.Combine(prepared,"public-contract.json.fixed.json"),"--mobile-fixed-catalog",f.VisualCatalogPath,"--mobile-fixed-evidence",f.VisualEvidencePath,"--mobile-fixed-pin",f.VisualEvidenceSha256!]);
  Input.WriteJson(Path.Combine(output,"host-arguments.json"),new{program="Jianxia2.BusinessHost.dll",arguments=host,execute=false});
  Input.WriteJson(Path.Combine(output,"client-arguments.json"),new{scene="res://Business/Business.tscn",godotArgumentSeparator="--",userArguments=client,endpoint="127.0.0.1",execute=false});
  Input.WriteJson(Path.Combine(output,"preflight-result.json"),new{version=1,requestSha256=requestSha,mode=r.Mode,sourceGsMapId=r.SourceGsMapId,mobileMapId=r.MobileMapId,
   dynamicIdentity=startup.Identity,fixedIdentity=startup.FixedPublicContract?.Identity,sourceAttempts=startup.Plan.Attempts.Count,fixedRecords=startup.FixedPopulation?.SourceRecordCount??0,
   fixedPreallocationReady=startup.FixedPopulation?.ReadyCount??0,resourcePinsChecked=true,clientImportedResourcesChecked=false,gameRun=false,listenerOpened=false,saveCreated=false,
   originalDistributionReplayed=false,notice="Stationary presentation only. READY means offline preparation, not gameplay or UI acceptance."});
  var files=Directory.EnumerateFiles(output,"*",SearchOption.AllDirectories).Order(StringComparer.Ordinal).Select(p=>new{path=Path.GetRelativePath(output,p).Replace('\\','/'),bytes=new FileInfo(p).Length,sha256=Input.Hash(Input.Read(p,128*1024*1024))}).ToArray();
  Input.WriteJson(Path.Combine(output,"output-manifest.json"),new{version=1,files});
  string manifestSha=Input.Hash(Input.Read(Path.Combine(output,"output-manifest.json"),1024*1024));
  Input.WriteJson(Path.Combine(output,"READY.json"),new{version=1,outputManifestSha256=manifestSha,offlineOnly=true});
 }
}
