using Jianxia2.Shared;using System.Reflection;using System.IO.Compression;using System.Text.Json;
int checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
var method=typeof(NavigationMesh).GetMethod("ReadBoundedPayload",BindingFlags.NonPublic|BindingFlags.Static)??throw new Exception("missing bounded helper");
byte[] Read(Stream s){try{return (byte[])method.Invoke(null,[s])!;}catch(TargetInvocationException e)when(e.InnerException is not null){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();throw;}}
void Reject(Action action,string code){try{action();}catch(InvalidDataException e){Check(e.Message==code,"exact rejection family");return;}throw new Exception("missing rejection "+code);}
using(var exact=new ControlledStream([1,2,3],3)){Check(Read(exact).SequenceEqual(new byte[]{1,2,3}),"exact bytes");Check(exact.LengthReads==1,"length captured once");}
using(var empty=new ControlledStream([],0))Check(Read(empty).Length==0,"empty payload preserves decode-stage behavior");
using(var shortRead=new ControlledStream([1,2,3,4],4,1))Check(Read(shortRead).Length==4,"partial reads completed");
using(var grow=new ControlledStream([1,2,3,4],3))Reject(()=>Read(grow),"navigation_payload_changed");
using(var shrink=new ControlledStream([1,2],3))Reject(()=>Read(shrink),"navigation_payload_changed");
using(var oversize=new ControlledStream([],64L*1024*1024+1)){Reject(()=>Read(oversize),"navigation_payload_too_large");Check(oversize.ReadCalls==0,"reject before read/allocation");}
using(var exactLimit=new ControlledStream(new byte[64*1024*1024],64L*1024*1024))Check(Read(exactLimit).Length==64*1024*1024,"inclusive 64MiB input bound");
var dir=Path.Combine(Path.GetTempPath(),"nav-bounded-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);
try
{
 byte[] plain="{\"sample\":1}"u8.ToArray();string p=Path.Combine(dir,"sample.json");File.WriteAllBytes(p,plain);Check(NavigationMesh.ReadPayload(p).SequenceEqual(plain),"plain file parity");
 string gz=Path.Combine(dir,"sample.GZ");using(var f=File.Create(gz))using(var z=new GZipStream(f,CompressionLevel.Fastest))z.Write(plain);Check(NavigationMesh.ReadPayload(gz).SequenceEqual(plain),"gzip case parity");
 string large=Path.Combine(dir,"oversize.json");using(var f=File.Create(large))f.SetLength(64L*1024*1024+1);Reject(()=>NavigationMesh.ReadPayload(large),"navigation_payload_too_large");
 using var buffer=new MemoryStream();using(var z=new GZipStream(buffer,CompressionLevel.Fastest,true)){byte[] block=new byte[8192];for(int i=0;i<8192;i++)z.Write(block);z.WriteByte(0);}Reject(()=>NavigationMesh.DecodePayload(buffer.ToArray(),true),"navigation_expansion_limit");
 Check(NavigationMesh.DecodePayload(plain,false).SequenceEqual(plain),"decode contract unchanged");
}
finally{Directory.Delete(dir,true);}
foreach(string path in args)Check(NavigationMesh.Load(path).IsNative,"actual shipping native navigation load");
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,scope="single-handle bounded byte read; deterministic growth/shrink streams and real file/gzip checks",sameLengthAtomicityClaimed=false,engineExecuted=false}));
sealed class ControlledStream(byte[] bytes,long captured,int maxChunk=int.MaxValue):MemoryStream(bytes)
{
 public int LengthReads,ReadCalls;
 public override long Length {get{LengthReads++;if(LengthReads>1)throw new Exception("length reread");return captured;}}
 public override int Read(Span<byte> buffer){ReadCalls++;return base.Read(buffer[..Math.Min(buffer.Length,maxChunk)]);}
 public override int Read(byte[] buffer,int offset,int count){ReadCalls++;return base.Read(buffer,offset,Math.Min(count,maxChunk));}
 public override int ReadByte(){ReadCalls++;return base.ReadByte();}
}
