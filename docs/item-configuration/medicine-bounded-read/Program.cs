using System.Security.Cryptography;
using Jianxia2.BusinessHost;
static void Must(bool value,string reason){if(!value)throw new Exception(reason);}
static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
if(args.Length!=2)throw new ArgumentException("Usage: <repository-root> <expected-reader-source-sha256>");
var repositoryRoot=Path.GetFullPath(args[0]);
Must(Hash(File.ReadAllBytes(Path.Combine(repositoryRoot,"server-business/Online/MedicineConfigurationBytes.cs")))==args[1],"reader source identity");
foreach(int length in new[]{1,65536,1048576})
{
 using var stream=new MeasuredStream(new byte[length],length);
 var result=MedicineConfigurationBytes.ReadOpened(stream,length,"length");
 Must(result.Length==length&&stream.LengthReads==1&&stream.ProbeReads==1,"stable boundary and one Length");
}
foreach(var (maximum,error) in new[]{(65536,"configured_medicine_size"),(65536,"medicine_execution_index_length"),(1048576,"medicine_execution_source_length"),(1048576,"medicine_legacy_source_sha")})
foreach(long reported in new long[]{0,maximum+1L})
{
 using var stream=new MeasuredStream([],reported);
 try{MedicineConfigurationBytes.ReadOpened(stream,maximum,error);throw new Exception("invalid length accepted");}
 catch(InvalidDataException e){Must(e.Message==error&&stream.LengthReads==1&&stream.DataReads==0&&stream.ProbeReads==0,"existing length error before consumption");}
}
// One deterministic growth and one truncation case; no disk writer/race loop.
using(var growing=new MeasuredStream([1,2,3,4],3))
{
 try{MedicineConfigurationBytes.ReadOpened(growing,64,"configured_medicine_size");throw new Exception("growth accepted");}
 catch(InvalidDataException e){Must(e.Message=="configured_medicine_size_grew"&&growing.LengthReads==1&&growing.ProbeReads==1,"growth diagnostic");}
}
using(var shrinking=new MeasuredStream([1,2],3))
{
 try{MedicineConfigurationBytes.ReadOpened(shrinking,64,"medicine_execution_source_length");throw new Exception("truncation accepted");}
 catch(InvalidDataException e){Must(e.Message=="medicine_execution_source_length_truncated"&&e.InnerException is EndOfStreamException&&shrinking.LengthReads==1&&shrinking.ProbeReads==0,"truncation diagnostic");}
}
foreach(string file in new[]{"configured-supply.v3.json","NEW-single-percent-policy.v3.json","execution-profiles.v2.json","usable.txt"})
{
 string path=Path.Combine(repositoryRoot,"server-business/Online/MobileMedicine/Resources",file);
 var original=File.ReadAllBytes(path);var bounded=MedicineConfigurationBytes.Read(path,file.EndsWith(".txt",StringComparison.Ordinal)?1048576:65536,"length");
 Must(original.AsSpan().SequenceEqual(bounded),"default bytes unchanged");
 Console.WriteLine($"file={file};bytes={bounded.Length};sha256={Hash(bounded)};rawByteParity=true");
}
Console.WriteLine("PASS stableBoundaries=3;initialLengthRejections=8;growthCases=1;truncationCases=1;singleCapturedLength=true;defaults=4;noStageSaveOrRaceStress=true");
sealed class MeasuredStream(byte[] bytes,long reportedLength):MemoryStream(bytes,false)
{
 internal int LengthReads{get;private set;}
 internal int DataReads{get;private set;}
 internal int ProbeReads{get;private set;}
 public override long Length{get{LengthReads++;return reportedLength;}}
 public override int Read(Span<byte> buffer){DataReads++;return base.Read(buffer);}
 public override int ReadByte(){ProbeReads++;return base.ReadByte();}
}
