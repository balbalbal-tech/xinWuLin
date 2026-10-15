using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

public sealed class New_FixedConstructionSources(string prefixDirectory,string missionDirectory,string tailDirectory,string globalFunctionsFile)
{
    public byte[] Read(string path)
    {
        // Fixed ASCII source catalog; no '..' or filesystem-wide resolution.
        path=path.Replace('/','\\').ToLowerInvariant();
        if(path==VerifiedGlobalFunctionsEntry.ModulePath)return VerifiedGlobalFunctionsEntry.Read(globalFunctionsFile);
        if(path==VerifiedMissionTeamEntry.MissionPath||path==VerifiedMissionTeamEntry.TeamPath)return VerifiedMissionTeamEntry.Read(missionDirectory,path);
        if(path==@"\script\class\mem.lua")
        {
            string s=Get("script__class__mem.lua",1069,"fdd994648876bfaead8b18bd0bc22dc6916617331472704879668960c2df6c9d");
            s=Change(s,"for i,j in org do","for i,j in pairs(org) do",2);
            s=Change(s,"\n\tlocal obj={}","\n\tlocal arg = table.pack(...)\n\tlocal obj={}");return Encoding.Latin1.GetBytes(s);
        }
        if(path==@"\script\class\ktabfile.lua")
        {
            string s=Get("script__class__ktabfile.lua",9666,"60599d507bfb83e79f875c0422bdf7d25c25ca1139d6235554e8f9a608738160");
            s=Change(s,"for k,v in tb do","for k,v in pairs(tb) do");s=Change(s,"for k,v in (tb) do","for k,v in pairs(tb) do");s=Change(s,"tinsert(%tRet, tonumber(x))","tinsert(tRet, tonumber(x))");return Encoding.Latin1.GetBytes(s);
        }
        try{return VerifiedAutoexecLeafEntries.Read(prefixDirectory,path);}
        catch(NotSupportedException)
        {
            byte[] tail=VerifiedAutoexecTailEntries.Read(tailDirectory,path);
            if(path==@"\script\lib\xoyobi.lua")
            {
                // Original Lua4 unknown-escape default consumes slash, stores E.
                string text=Encoding.Latin1.GetString(tail);
                text=Change(text,@"]\EarnXYB", "]EarnXYB",3);
                text=Change(text,@"]\EarnXYY", "]EarnXYY",1);
                return Encoding.Latin1.GetBytes(text);
            }
            return tail;
        }
    }
    private string Get(string name,int size,string sha)
    {byte[] b=File.ReadAllBytes(Path.Combine(prefixDirectory,name));if(b.Length!=size||Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()!=sha)throw new InvalidDataException("module_source_identity");return Encoding.Latin1.GetString(b);}
    private static string Change(string s,string from,string to,int expected=1)
    {int n=0,p=0;while((p=s.IndexOf(from,p,StringComparison.Ordinal))>=0){n++;p+=from.Length;}if(n!=expected)throw new InvalidDataException("module_fixed_transform");return s.Replace(from,to,StringComparison.Ordinal);}
}
