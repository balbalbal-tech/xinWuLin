using System.Security.Cryptography;
static void Must(bool ok,string why){if(!ok)throw new Exception(why);}
static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
if(args.Length!=1)throw new ArgumentException("CombatTestItems resource directory required");
var readers=new (string Name,int Max,Func<Stream,byte[]> Read,string File,string LengthError,string GrowError,string? ShortError)[]{
 ("equipment",1048576,EquipmentReadSlice.Read,"configured-equipment.v1.json","configured_equipment_json_budget","configured_equipment_selection_changed",null),
 ("consumable",1048576,s=>ConsumableReadSlice.Read(s,1048576),"configured-consumables.v1.json","configured_consumable_input_budget","configured_consumable_input_changed",null),
 ("cooldown",4096,CooldownReadSlice.Read,"new-consumable-cooldown.v1.json","new_consumable_cooldown_deployment_missing_or_size","new_consumable_cooldown_deployment_changed","new_consumable_cooldown_deployment_truncated")};
foreach(var r in readers)
{
 byte[] original=File.ReadAllBytes(Path.Combine(args[0],r.File));var stable=new CapturedLengthStream(original,original.Length,long.MaxValue);
 byte[] actual=r.Read(stable);Must(actual.SequenceEqual(original)&&stable.LengthReads==1,r.Name+" default captured once");
 foreach(int size in new[]{1,r.Max}){var s=new CapturedLengthStream(new byte[size],size,long.MaxValue);Must(r.Read(s).Length==size&&s.LengthReads==1,r.Name+" valid boundary");}
 foreach(long size in new[]{0L,r.Max+1L,long.MaxValue}){var s=new CapturedLengthStream([],size,1);bool rejected=false;try{_=r.Read(s);}catch(InvalidDataException e)when(e.Message==r.LengthError){rejected=true;}Must(rejected&&s.LengthReads==1&&s.ReadCalls==0,r.Name+" invalid length before read");}
 var grows=new CapturedLengthStream(new byte[2],1,2);bool growRejected=false;try{_=r.Read(grows);}catch(InvalidDataException e)when(e.Message==r.GrowError){growRejected=true;}Must(growRejected&&grows.LengthReads==1,r.Name+" grew");
 var shrinks=new CapturedLengthStream(new byte[1],2,1);bool shortRejected=false;try{_=r.Read(shrinks);}catch(EndOfStreamException)when(r.ShortError is null){shortRejected=true;}catch(InvalidDataException e)when(e.Message==r.ShortError){shortRejected=true;}Must(shortRejected&&shrinks.LengthReads==1,r.Name+" truncated");
 Console.WriteLine($"PASS {r.Name};defaultBytes={original.Length};sha256={Sha(actual)};lengthReads=1;validBoundaries=2;invalidBoundaries=3;growth=1;truncation=1");
}
Console.WriteLine("scope=extracted-production-read-blocks;noHostOrServiceExecution=true;noSameLengthRewriteAtomicityClaim=true");
sealed class CapturedLengthStream(byte[] bytes,long first,long later):MemoryStream(bytes)
{
 internal int LengthReads,ReadCalls;
 public override long Length=>++LengthReads==1?first:later;
 public override int Read(Span<byte> buffer){ReadCalls++;return base.Read(buffer);}
 public override int Read(byte[] buffer,int offset,int count){ReadCalls++;return base.Read(buffer,offset,count);}
}
