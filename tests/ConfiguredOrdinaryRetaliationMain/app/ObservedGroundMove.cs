using System.Text.Json;
// Test observer only. Never sends frames or changes product state.
public sealed record ObservedGroundMove(long Sequence,long MapEpoch,long Revision,double X,double Z);
public static class GroundMoveWireObservation
{
 public static (long LastSequence,ObservedGroundMove? Move) ReadComplete(string text,long afterSequence,long epoch,long revision)
 {
  if(text.Length>4*1024*1024)throw new InvalidDataException("wire_observation_budget");
  int end=text.LastIndexOf('\n');if(end<0)return(0,null);long last=0;ObservedGroundMove? found=null;
  foreach(string line in text[..(end+1)].Split('\n',StringSplitOptions.RemoveEmptyEntries))
  {
   using var d=JsonDocument.Parse(line);var r=d.RootElement;long sequence=r.GetProperty("sequence").GetInt64();if(sequence<=last)throw new InvalidDataException("wire_sequence_not_monotonic");last=sequence;
   if(sequence<=afterSequence||r.GetProperty("direction").GetString()!="client-to-host"||r.GetProperty("opcode").GetInt32()!=63002)continue;
   var f=r.GetProperty("fields");if(f.GetProperty("mapEpoch").GetInt64()!=epoch||f.GetProperty("revision").GetInt64()!=revision)continue;
   double x=f.GetProperty("targetX").GetDouble(),z=f.GetProperty("targetZ").GetDouble();if(!double.IsFinite(x)||!double.IsFinite(z)||found is not null)throw new InvalidDataException("wire_move_nonfinite_or_duplicate");found=new(sequence,epoch,revision,x,z);
  }
  return(last,found);
 }
 public static string ReadSharedFile(string path)
 {
  using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite);if(stream.Length>4*1024*1024)throw new InvalidDataException("wire_file_budget");using var reader=new StreamReader(stream);return reader.ReadToEnd();
 }
 public static bool AtEndpoint(double x,double z,ObservedGroundMove move)=>double.IsFinite(x)&&double.IsFinite(z)&&Math.Pow(x-move.X,2)+Math.Pow(z-move.Z,2)<=.08*.08;
}
