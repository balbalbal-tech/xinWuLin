using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;

// Owns copies: neither caller buffers nor caller-owned JsonElements cross threads.
internal sealed class NewOwnedMapPreparation
{
 private byte[][]? bytes;
 private NewMapPreparationPermit? permit;
 internal string MapPath{get;}
 internal string? ExpectedNavigationIdentity{get;}
 internal string SnapshotIdentity{get;}
 internal int MainThreadId{get;}
 internal long CaptureStarted{get;}
 internal NewOwnedMapPreparation(NewMapPreparationPermit lease,long captureStarted,string path,string? expected,byte[] map,byte[] native,byte[] ground,byte[] rendering)
 {
  permit=lease;CaptureStarted=captureStarted;MapPath=path;ExpectedNavigationIdentity=expected;MainThreadId=Environment.CurrentManagedThreadId;
  bytes=new[]{(byte[])map.Clone(),(byte[])native.Clone(),(byte[])ground.Clone(),(byte[])rendering.Clone()};
  SnapshotIdentity=string.Join(":",bytes.Select(b=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()));
 }
 internal NewPreparedNativeMap Prepare(CancellationToken cancellation)
 {
  var own=Interlocked.Exchange(ref bytes,null)??throw new InvalidOperationException("map_preparation_already_consumed");
  JsonDocument? map=null,nav=null,ground=null,rendering=null;
  try
  {
   cancellation.ThrowIfCancellationRequested();
   map=JsonDocument.Parse(NewConfiguredJsonInput.Snapshot(own[0]));
   if(ExpectedNavigationIdentity is not null&&NewConfiguredJsonInput.NavigationIdentity(own[1],true)!=ExpectedNavigationIdentity)throw new InvalidDataException("configured_world_navigation_identity_changed");
   nav=NewMapBundleIdentityContract.ParseSidecar(own[1]);
   cancellation.ThrowIfCancellationRequested();
   ground=NewMapBundleIdentityContract.ParseSidecar(own[2]);rendering=NewMapBundleIdentityContract.ParseSidecar(own[3]);
   NewMapBundleIdentityContract.Validate(map.RootElement,nav.RootElement,ground.RootElement,rendering.RootElement);
   var header=NewNativeMapHeader.Read(map.RootElement);
   var cpu=NewMapCpuPreparation.Prepare(ground.RootElement,nav.RootElement.GetProperty("navigation"));
   cancellation.ThrowIfCancellationRequested();
   return new(this,map,nav,ground,rendering,header,cpu);
  }
  catch{map?.Dispose();nav?.Dispose();ground?.Dispose();rendering?.Dispose();Release();throw;}
 }
 internal void Release(){Interlocked.Exchange(ref bytes,null);Interlocked.Exchange(ref permit,null)?.Dispose();}
}
internal sealed class NewMapPreparationPermit:IDisposable
{
 private static int occupied;private int disposed;
 private NewMapPreparationPermit(){}
 internal static NewMapPreparationPermit Acquire()=>Interlocked.CompareExchange(ref occupied,1,0)==0?new():throw new InvalidOperationException("map_preparation_busy_no_queue");
 public void Dispose(){if(Interlocked.Exchange(ref disposed,1)==0)Volatile.Write(ref occupied,0);}
}
internal sealed record NewNativeMapHeader(int Id,string Name,string DisplayName,float CameraSize,int Sprites,int SourceCells,int VisibleCells,int Tilemaps)
{
 internal static NewNativeMapHeader Read(JsonElement root)
 {
  if(root.GetProperty("schemaVersion").GetInt32()!=1)throw new InvalidOperationException("Unsupported converted-map schema");
  int id=root.GetProperty("id").GetInt32();string name=root.GetProperty("name").GetString()??"";
  string display=root.TryGetProperty("displayName",out var dn)?dn.GetString()??name:name;
  float camera=root.GetProperty("camera").GetProperty("size").GetSingle();var s=root.GetProperty("statistics");
  return new(id,name,display,camera,s.GetProperty("visibleSpriteRenderers").GetInt32(),s.TryGetProperty("sourceTileCells",out var sc)?sc.GetInt32():0,s.TryGetProperty("visibleTileCells",out var vc)?vc.GetInt32():0,s.TryGetProperty("sourceTilemaps",out var tm)?tm.GetInt32():0);
 }
}
internal sealed class NewPreparedNativeMap:IDisposable
{
 internal NewOwnedMapPreparation Input{get;}
 private JsonDocument? map,native,ground,rendering;
 internal NewNativeMapHeader Header{get;}
 internal NewMapCpuPreparation Cpu{get;}
 internal JsonElement Map=>map?.RootElement??throw new ObjectDisposedException(nameof(NewPreparedNativeMap));
 internal JsonElement Rendering=>rendering?.RootElement??throw new ObjectDisposedException(nameof(NewPreparedNativeMap));
 internal NewPreparedNativeMap(NewOwnedMapPreparation input,JsonDocument m,JsonDocument n,JsonDocument g,JsonDocument r,NewNativeMapHeader header,NewMapCpuPreparation cpu)
 {Input=input;map=m;native=n;ground=g;rendering=r;Header=header;Cpu=cpu;}
 public void Dispose(){map?.Dispose();native?.Dispose();ground?.Dispose();rendering?.Dispose();map=native=ground=rendering=null;Input.Release();}
}
