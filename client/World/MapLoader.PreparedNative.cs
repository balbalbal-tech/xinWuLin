using Godot;
namespace Jianxia2.Client.World;
public partial class MapLoader
{
 // Caller must invoke from its main-thread entry hook; Godot IO is not run by Task.
 internal static NewOwnedMapPreparation CaptureConfiguredNative(string mapPath,string? expectedNavigationIdentity)
 {
  long started=System.Environment.TickCount64;var permit=NewMapPreparationPermit.Acquire();
  try
  {
   string root=mapPath.GetBaseDir();
   return new(permit,started,mapPath,expectedNavigationIdentity,ReadConfiguredWorldAsset(mapPath),ReadConfiguredWorldAsset(root+"/navigation.json.gz"),ReadConfiguredWorldAsset(root+"/ground.json.gz"),ReadConfiguredWorldAsset(root+"/rendering.json.gz"));
  }
  catch{permit.Dispose();throw;}
 }
 internal void InstallConfiguredNative(NewPreparedNativeMap prepared,string expectedMapPath,string? expectedNavigationIdentity)
 {
  if(System.Environment.CurrentManagedThreadId!=prepared.Input.MainThreadId)throw new InvalidOperationException("map_install_main_thread_required");
  if(prepared.Input.MapPath!=expectedMapPath||prepared.Input.ExpectedNavigationIdentity!=expectedNavigationIdentity)throw new InvalidDataException("map_preparation_input_changed");
  // Caller already checked its transport/owner/map/roster ticket. No IO/identity
  // fallback can turn a stale preparation into permission to install.
  InstallPreparedNative(prepared.Map,prepared.Rendering,prepared.Cpu,prepared.Header,true);
 }
}
