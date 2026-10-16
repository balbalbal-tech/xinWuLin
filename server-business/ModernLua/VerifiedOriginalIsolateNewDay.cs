using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

// Only complete source functions, with each whole original resource pinned.
internal static class VerifiedOriginalIsolateNewDay
{
    internal static byte[] Module(string directory)
    {
        byte[] source=Pin(directory,"isolate_base.lua","a2c273f336c2fc04ce6641aa91ff3473bfc8df4624cf3ab0feb6806f88478cb2");
        return Join(Lines(source,139,141),Lines(source,200,217),Lines(source,407,434));
    }
    internal static byte[] Center(string directory)
    {
        byte[] source=Pin(directory,"event_impl.lua","49dc111b839d506015b33f4542dd8e80698105ef13a0ade75229927e2b0d23d6");
        string enable=Encoding.Latin1.GetString(Lines(source,85,122));
        const string old="for k,_ in self.dispatch_black_list do";
        int at=enable.IndexOf(old,StringComparison.Ordinal);
        if(at<0||enable.IndexOf(old,at+old.Length,StringComparison.Ordinal)>=0)
            throw new InvalidDataException("original_newday_blacklist_transform");
        enable=enable[..at]+"for k,_ in pairs(self.dispatch_black_list) do"+enable[(at+old.Length)..];
        return Join(Encoding.Latin1.GetBytes(enable),Lines(source,753,759),Lines(source,937,939));
    }
    private static byte[] Pin(string directory,string file,string hash)
    {
        byte[] raw=BoundedFile.Read(Path.Combine(directory,file),65536);
        if(!Convert.ToHexString(SHA256.HashData(raw)).Equals(hash,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("original_newday_source_identity");
        return raw;
    }
    private static byte[] Join(params byte[][] parts)=>parts.SelectMany(x=>x.Append((byte)10)).ToArray();
    private static byte[] Lines(byte[] raw,int first,int last)
    {
        int line=1,start=-1;
        for(int i=0;i<raw.Length;i++)
        {
            if(line==first&&start<0)start=i;
            if(raw[i]==10){if(line==last&&start>=0)return raw.AsSpan(start,i+1-start).ToArray();line++;}
        }
        throw new InvalidDataException("original_newday_source_lines");
    }
}
