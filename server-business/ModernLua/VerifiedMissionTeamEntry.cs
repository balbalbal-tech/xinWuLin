using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

// Fixed two-file construction adapter. The caller owns VM/Import ordering.
public static class VerifiedMissionTeamEntry
{
    public const string MissionPath = @"\script\lib\missionfunctions.lua";
    public const string TeamPath = @"\settings\static_script\lib\teamfunctions.lua";
    public static byte[] Read(string directory,string exactPath)
    {
        var (file,size,hash)=exactPath switch
        {
            MissionPath => ("missionfunctions.lua",11985,"76ecc8f430163de24ac27264ad41c285c50055b5504b15873fa575b91230ddc3"),
            TeamPath => ("teamfunctions.lua",11790,"5cc515f93b4a1a71cc9c57da947d684b48497237661552c8ec851470f65837ae"),
            _ => throw new NotSupportedException("mission_team_path_not_verified")
        };
        using var stream=new FileStream(Path.Combine(directory,file),FileMode.Open,FileAccess.Read,FileShare.Read);
        if(stream.Length!=size)throw new InvalidDataException("mission_team_source_identity");
        byte[] source=new byte[size];stream.ReadExactly(source);
        if(Convert.ToHexString(SHA256.HashData(source)).ToLowerInvariant()!=hash)throw new InvalidDataException("mission_team_source_identity");
        if(exactPath==MissionPath)
        {
            source=Replace(source,"%nTaskID","nTaskID",2);
            source=Replace(source,"%bAscend","bAscend",1);
            source=Replace(source,"%szString","szString",3);
            source=Replace(source,"%szScriptFileName","szScriptFileName",1);
            source=Replace(source,"%tSelTab","tSelTab",2);
            source=Replace(source,"for nState,tTimeTable in tMissionTS do","for nState,tTimeTable in pairs(tMissionTS) do",1);
        }
        else
        {
            source=Replace(source,"%nMapID","nMapID",2);
            source=Replace(source,"%nMinLv","nMinLv",2);
            source=Replace(source,"%nMaxLv","nMaxLv",2);
            source=Replace(source,"%nMinPK","nMinPK",1);
            source=Replace(source,"%nMaxPK","nMaxPK",1);
            source=Replace(source,"%szTongName","szTongName",1);
            source=Replace(source,"%nType","nType",2);
            source=Replace(source,"%szMsg","szMsg",3);
            source=Replace(source,"%tRoute","tRoute",2);
            source=Replace(source,"%tOptions","tOptions",11);
            source=Replace(source,"for _, tInfo in tMember do","for _, tInfo in pairs(tMember) do",2);
            source=Replace(source,"for _, tTask in tOptions.tTaskIdCond do","for _, tTask in pairs(tOptions.tTaskIdCond) do",1);
            source=Replace(source,"function gf_team_operate_member(nTeamID, funcOperate, bSkip, ...)\r\n","function gf_team_operate_member(nTeamID, funcOperate, bSkip, ...)\r\n\tlocal arg = table.pack(...)\r\n",1);
            source=Replace(source,"function gf_team_operate_member_ex(nTeamID, funcOperate, bSkip, ...)\r\n","function gf_team_operate_member_ex(nTeamID, funcOperate, bSkip, ...)\r\n\tlocal arg = table.pack(...)\r\n",1);
        }
        return source;
    }
    private static byte[] Replace(byte[] bytes,string oldText,string newText,int expected)
    {
        // Latin1 is a reversible byte view, not a source transcoding. Non-ASCII
        // original strings/comments (including mixed encodings) remain exact.
        string s=Encoding.Latin1.GetString(bytes);int count=0,pos=0;
        while((pos=s.IndexOf(oldText,pos,StringComparison.Ordinal))>=0){count++;pos+=oldText.Length;}
        if(count!=expected)throw new InvalidDataException("mission_team_derivation_count");
        return Encoding.Latin1.GetBytes(s.Replace(oldText,newText,StringComparison.Ordinal));
    }
}
