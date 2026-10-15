using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

// Complete fixed KTabFile declaration and its actual mem.lua Import dependency.
// Construction defines functions/table only. It does not open configuration files.
public static class VerifiedTabFileConstructionEntry
{
    public const string ModulePath = @"\script\class\ktabfile.lua";
    public static byte[] Read(string directory)
    {
        byte[] mem = Pinned(directory,"script__class__mem.lua",1069,"fdd994648876bfaead8b18bd0bc22dc6916617331472704879668960c2df6c9d");
        byte[] tab = Pinned(directory,"script__class__ktabfile.lua",9666,"60599d507bfb83e79f875c0422bdf7d25c25ca1139d6235554e8f9a608738160");
        mem = Replace(mem,"for i,j in org do","for i,j in pairs(org) do",2);
        mem = Replace(mem,"\n\tlocal obj={}","\n\tlocal arg = table.pack(...)\n\tlocal obj={}");
        tab = Replace(tab,"Import(\"\\\\script\\\\class\\\\mem.lua\");","-- exact mem.lua executed above");
        tab = Replace(tab,"for k,v in tb do","for k,v in pairs(tb) do");
        tab = Replace(tab,"for k,v in (tb) do","for k,v in pairs(tb) do");
        // Captured tRet is never rebound before synchronous gsub invokes it.
        tab = Replace(tab,"tinsert(%tRet, tonumber(x))","tinsert(tRet, tonumber(x))");
        return [..mem,..Encoding.ASCII.GetBytes("\n"),..tab];
    }
    private static byte[] Pinned(string directory,string name,int size,string sha)
    {
        using var file = new FileStream(Path.Combine(directory,name),FileMode.Open,FileAccess.Read,FileShare.Read);
        if(file.Length!=size)throw new InvalidDataException("tabfile_source_size");
        byte[] bytes=new byte[size];file.ReadExactly(bytes);
        if(!Convert.ToHexString(SHA256.HashData(bytes)).Equals(sha,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("tabfile_source_identity");
        return bytes;
    }
    private static byte[] Replace(byte[] bytes,string oldText,string newText,int expected=1)
    {
        // Latin1 is a reversible byte view; original multibyte source is kept.
        string source=Encoding.Latin1.GetString(bytes);int count=0,at=0;
        while((at=source.IndexOf(oldText,at,StringComparison.Ordinal))>=0){count++;at+=oldText.Length;}
        if(count!=expected)throw new InvalidDataException("tabfile_source_transform");
        return Encoding.Latin1.GetBytes(source.Replace(oldText,newText,StringComparison.Ordinal));
    }
}
