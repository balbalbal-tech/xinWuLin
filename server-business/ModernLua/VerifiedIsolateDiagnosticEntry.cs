using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
namespace Jianxia2.BusinessScripts;
internal static class VerifiedIsolateDiagnosticEntry
{
    internal static byte[] Read(string directory,byte[] actualSerializer)
    {
        string[] e=ReadLines(directory,"event_impl.lua","49dc111b839d506015b33f4542dd8e80698105ef13a0ade75229927e2b0d23d6");
        string[] i=ReadLines(directory,"isolate_center_impl.lua","d8f04035979ac16903e5e88345500cd5a03cd1dda92dee08f52a8714f71f9e1c");
        string s=Slice(e,76,84)+Slice(e,204,287)+Slice(e,331,345)+Slice(e,380,431)+Slice(e,685,751)+Slice(e,915,917)+Slice(e,923,925)+Slice(i,25,32)+Slice(i,217,219);
        s=Regex.Replace(s,@"for (\w+,\w+) in ([\w.]+) do","for $1 in pairs($2) do");
        s=s.Replace("function fire_event(szEventId, ...)","function fire_event(szEventId, ...) local arg = table.pack(...)",StringComparison.Ordinal);
        return [..Encoding.ASCII.GetBytes("\ngVal2String = "),..actualSerializer,..Encoding.Latin1.GetBytes("\n"+s)];
    }
    private static string[] ReadLines(string directory,string file,string sha)
    {
        byte[] b=BoundedFile.Read(Path.Combine(directory,file),65536);
        if(Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()!=sha)throw new InvalidDataException("diagnostic_source_identity");
        return Encoding.Latin1.GetString(b).Split('\n');
    }
    private static string Slice(string[] s,int a,int b)=>string.Join('\n',s.Skip(a-1).Take(b-a+1))+"\n";
}
