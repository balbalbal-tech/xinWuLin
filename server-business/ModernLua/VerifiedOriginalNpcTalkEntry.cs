using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

// Complete functions from the same pinned original center resource. This reader
// alone grants no positive-Player execution capability.
internal static class VerifiedOriginalNpcTalkEntry
{
    internal static byte[] Read(string directory)
    {
        byte[] raw=BoundedFile.Read(Path.Combine(directory,"event_impl.lua"),65536);
        if(!Convert.ToHexString(SHA256.HashData(raw)).Equals("49dc111b839d506015b33f4542dd8e80698105ef13a0ade75229927e2b0d23d6",StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("original_npc_talk_source_identity");
        byte[] access=Pin(directory,"task_access_code_def.lua","6c24f77ec30a431a418fee67ff80b85320e6cae190037c8640d887e32457e709");
        byte[] bit=Pin(directory,"bit_task_support.lua","7960fa643c8ea68c84cb0b548f715fc8ac8e6cedc78dbaecee0eafe785b89ceb");
        byte[] import=Encoding.ASCII.GetBytes("Import(\"\\\\script\\\\task_access_code_def.lua\")");
        int at=bit.AsSpan().IndexOf(import);
        if(at<0||bit.AsSpan(at+import.Length).IndexOf(import)>=0)
            throw new InvalidDataException("original_npc_talk_bit_import");
        bit=[..bit.AsSpan(0,at),..Encoding.ASCII.GetBytes("-- exact task_access_code_def already loaded"),..bit.AsSpan(at+import.Length)];
        return [..access,(byte)10,..bit,(byte)10,..Lines(raw,761,806),(byte)10,..Lines(raw,836,872)];
    }
    private static byte[] Pin(string directory,string file,string hash)
    {
        byte[] raw=BoundedFile.Read(Path.Combine(directory,file),65536);
        if(!Convert.ToHexString(SHA256.HashData(raw)).Equals(hash,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("original_npc_talk_source_identity");
        return raw;
    }
    private static byte[] Lines(byte[] raw,int first,int last)
    {
        int line=1,start=-1;
        for(int i=0;i<raw.Length;i++)
        {
            if(line==first&&start<0)start=i;
            if(raw[i]==10){if(line==last&&start>=0)return raw.AsSpan(start,i+1-start).ToArray();line++;}
        }
        throw new InvalidDataException("original_npc_talk_source_lines");
    }
}
