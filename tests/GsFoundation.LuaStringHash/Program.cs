using System.Numerics;
using System.Reflection;
using System.Reflection.Emit;
using System.Text.Json;
using Jianxia2.Server.GS.LuaStringHash;
internal static class Program
{
 static int checks,scenarios; static readonly List<object> vectors=new(),probes=new();
 static void Check(bool v,string message){checks++;if(!v)throw new Exception(message);}
 static void Case(Action body){body();scenarios++;}
 static (ulong Hash,int[] Indices,int Wraps) Model(byte[] bytes)
 {
  BigInteger mask=(BigInteger.One<<64)-1, hash=bytes.Length;int decrement=(bytes.Length>>5)|1,remaining=bytes.Length,index=0,wraps=0;var indices=new List<int>();
  while(remaining>=decrement){indices.Add(index);BigInteger sum=(hash<<5)+(hash>>2)+bytes[index++];if(sum>mask)wraps++;hash=(hash^sum)&mask;remaining-=decrement;}
  return((ulong)hash,indices.ToArray(),wraps);
 }
 static void Verify(byte[] bytes,bool capture=true)
 {var model=Model(bytes);ulong actual=Recovered_StringHashAtF8eacf.Compute(bytes);Check(actual==model.Hash,"independent BigInteger model");if(capture)vectors.Add(new{bytesBase64=Convert.ToBase64String(bytes),length=bytes.Length,actual,oracleIndices=model.Indices,oracleOverflowRounds=model.Wraps});}
 static ulong WrongStride(byte[] bytes)
 {ulong h=(ulong)bytes.Length,n=h,step=(h>>5)|1;int index=0;while(n>=step){h=unchecked(h^((h<<5)+(h>>2)+bytes[index]));index+=(int)step;n-=step;}return h;}
 static void Main(string[]args)
 {
  Case(()=>{Check(Recovered_StringHashAtF8eacf.Compute(ReadOnlySpan<byte>.Empty)==0,"empty span no read");Verify(Array.Empty<byte>());foreach(byte value in new byte[]{0,1,0x7f,0x80,0xff})Verify(new[]{value});});
  Case(()=>{foreach(int n in new[]{1,2,30,31,32,33,62,63,64,65,95,96,97,127,128,129,255,256,257,1024}){var bytes=Enumerable.Range(0,n).Select(i=>unchecked((byte)(i*31+0x80))).ToArray();Verify(bytes);var model=Model(bytes);Check(model.Indices.SequenceEqual(Enumerable.Range(0,n/((n>>5)|1))),"strict remaining >= step and consecutive prefix indices");}});
  Case(()=>{foreach(int n in new[]{31,32,33,63,64,65})foreach(byte value in new byte[]{0x80,0xff}){byte[] bytes=Enumerable.Repeat(value,n).ToArray();Verify(bytes);Check(Recovered_StringHashAtF8eacf.Compute(bytes)==Model(bytes).Hash,"unsigned high-bit values");}});
  Case(()=>{foreach(int n in new[]{31,32,33,63,64,65,96,128}){var bytes=Enumerable.Range(0,n).Select(i=>unchecked((byte)(i*17+1))).ToArray();ulong baseline=Recovered_StringHashAtF8eacf.Compute(bytes);int count=n/((n>>5)|1);
   for(int index=0;index<n;index++){byte[] changed=(byte[])bytes.Clone();changed[index]^=0xff;ulong actual=Recovered_StringHashAtF8eacf.Compute(changed);var expected=Model(changed);Check(actual==expected.Hash,"each changed actual byte matches ordered model");Check((actual!=baseline)==(index<count),"every consumed prefix byte changes these fixtures; unread suffix does not");probes.Add(new{length=n,index,actual,baseline,expected=expected.Hash,changed=index<count});}
  }});
  Case(()=>{byte[] bytes=Enumerable.Range(1,64).Select(i=>(byte)i).ToArray();ulong actual=Recovered_StringHashAtF8eacf.Compute(bytes);Check(actual!=WrongStride(bytes),"distinguishes incorrectly strided pointer");Verify(bytes);Check(Model(bytes).Indices[^1]==20,"length64 reads positions0..20, not0,3,..60");
   byte[] first=(byte[])bytes.Clone();first[1]=0xff;Check(Recovered_StringHashAtF8eacf.Compute(first)!=actual,"actual next position one matters");byte[] tail=(byte[])bytes.Clone();tail[60]=0xff;Check(Recovered_StringHashAtF8eacf.Compute(tail)==actual,"wrong-stride last position is unread by source");});
  Case(()=>{byte[] bytes=Enumerable.Repeat((byte)0xff,63).ToArray();var model=Model(bytes);Check(model.Wraps>0,"real fixture exercises 64-bit wrap");Verify(bytes);
   BigInteger unbounded=bytes.Length;foreach(byte value in bytes)unbounded^=(unbounded<<5)+(unbounded>>2)+value;Check((ulong)(unbounded&((BigInteger.One<<64)-1))!=model.Hash,"masking only once at end gives different answer");});
  Case(()=>{byte[] bytes={3,0,255,0,128};Verify(bytes);Check(Recovered_StringHashAtF8eacf.Compute(bytes)!=Recovered_StringHashAtF8eacf.Compute(bytes.AsSpan(0,1)),"explicit-length input includes embedded NUL");});
  Case(()=>{byte[] storage=Enumerable.Range(0,90).Select(i=>unchecked((byte)(i*13))).ToArray();byte[] before=(byte[])storage.Clone();ReadOnlySpan<byte> slice=storage.AsSpan(7,65);Check(Recovered_StringHashAtF8eacf.Compute(slice)==Model(slice.ToArray()).Hash,"span's actual origin and length used");Check(storage.SequenceEqual(before),"input bytes never modified");});
  Case(()=>{byte[] bytes=new byte[1024*1024];for(int i=0;i<bytes.Length;i++)bytes[i]=unchecked((byte)(i*29+17));Verify(bytes,false);var m=Model(bytes);Check(m.Indices.Length==31&&m.Indices[^1]==30,"actual 1MiB buffer supplies its own length, no fictional huge buffer");});
  Case(()=>{uint state=0xf8eacf;for(int trial=0;trial<160;trial++){state=unchecked(state*1664525+1013904223);int length=(int)(state%2049);byte[] bytes=new byte[length];for(int i=0;i<length;i++){state=unchecked(state*1664525+1013904223);bytes[i]=(byte)(state>>24);}Verify(bytes);}});
  Case(()=>{var method=typeof(Recovered_StringHashAtF8eacf).GetMethod("Compute")!;Check(method.ReturnType==typeof(ulong)&&method.GetParameters().Select(p=>p.ParameterType).SequenceEqual(new[]{typeof(ReadOnlySpan<byte>)}),"no separate fabricated length or callbacks");
   var publicMethods=typeof(Recovered_StringHashAtF8eacf).GetMethods(BindingFlags.Public|BindingFlags.Static);Check(publicMethods.Length==1,"single finite API");
   byte[] il=method.GetMethodBody()!.GetILAsByteArray()!;var codes=typeof(OpCodes).GetFields(BindingFlags.Public|BindingFlags.Static).Where(f=>f.FieldType==typeof(OpCode)).Select(f=>(OpCode)f.GetValue(null)!).ToDictionary(c=>unchecked((ushort)c.Value));int unsignedByteLoads=0;var calls=new List<string>();
   for(int at=0;at<il.Length;){ushort n=il[at++];if(n==0xfe)n=(ushort)(0xfe00|il[at++]);var code=codes[n];int size=code.OperandType switch{OperandType.InlineNone=>0,OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar=>1,OperandType.InlineVar=>2,OperandType.InlineI8 or OperandType.InlineR=>8,OperandType.InlineSwitch=>4+4*BitConverter.ToInt32(il,at),_=>4};
    Check(code!=OpCodes.Box&&code!=OpCodes.Newarr&&code!=OpCodes.Newobj,"hash has no required allocation");if(code==OpCodes.Ldind_U1)unsignedByteLoads++;if(code==OpCodes.Call||code==OpCodes.Callvirt){var called=method.Module.ResolveMethod(BitConverter.ToInt32(il,at))!;Check(called.DeclaringType==typeof(ReadOnlySpan<byte>),"only actual span reads, no external callback");calls.Add(called.Name);}at+=size;}
   Check(unsignedByteLoads==1&&calls.Contains("get_Length")&&calls.Contains("get_Item"),"compiled unsigned byte read from actual input span");
  });
  string output=args.Length==0?"runtime/gs-foundation/lua-string-hash/acceptance":args[0];Directory.CreateDirectory(output);var options=new JsonSerializerOptions{WriteIndented=true};
  File.WriteAllText(Path.Combine(output,"results.json"),JsonSerializer.Serialize(new{scenarios,checks,vectors=vectors.Count,indexPerturbations=probes.Count,largestActuallyAllocatedInput=1024*1024,nativeOrLuaExecution=false,vmReady=false},options)+"\n");
  File.WriteAllText(Path.Combine(output,"hash-vectors.json"),JsonSerializer.Serialize(vectors,options)+"\n");File.WriteAllText(Path.Combine(output,"index-probes.json"),JsonSerializer.Serialize(probes,options)+"\n");Console.WriteLine($"PASS: {scenarios} scenarios / {checks} checks");
 }
}
