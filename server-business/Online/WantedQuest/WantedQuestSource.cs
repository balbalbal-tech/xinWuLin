using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Jianxia2.BusinessHost.WantedQuest;

/// <summary>Verified source extraction, not execution of the original GS or Include graph.</summary>
public static class WantedQuestSource
{
    public const string Commit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    private static readonly (string Path,string Blob)[] Inputs =
    [
        ("script/task/killer/killer_head.lua","73c78e45d109f23fcbf3ab2aefc93d07f7d77e9e"),
        ("script/task/killer/killer_talk.lua","984a8defc7e3a14d4340228e0b6dd4a401de26a4"),
        ("script/中原二区/成都/npc/捕头.lua","4f2be387a03fe03dbb7bab26d90ea42de40ee4e0")
    ];

    // Host dependencies are deliberately retained. Missing functions/tables must fail at
    // the real source call, never be installed as success-returning compatibility stubs.
    public static readonly IReadOnlyList<string> AuditRequiredHostApis = Array.AsReadOnly(new[]
    {
        "GetTask", "SetTask", "GetLevel", "GetWorldPos", "GetTime", "date", "random", "floor", "mod", "tonumber", "tinsert", "getn",
        "GetTargetNpcName", "GetTargetNpc", "GetPlayerSex", "Say", "Talk", "TaskTip",
        "GetTrigger", "RemoveTrigger", "CreateTrigger", "ContinueTimer", "CreateNpc",
        "SetNpcScript", "SetNpcLifeTime", "ChangeNpcToFight", "GetItemCount", "AddItem",
        "DelItem", "GetReputation", "ModifyReputation", "Msg2Player", "IsSSstemOpen",
        "PlayerFunLib:GetTaskDaily", "PlayerFunLib:AddTaskDaily", "gf_Judge_Room_Weight",
        "gf_Modify", "tAllAward[17]:giveClause", "TASK_KILLER_DONUM_yanzheng",
        "tabKillerSurname", "tabKillerFirstname", "tabKillerMode", "tabKillerPos", "tabTriggerID"
    });

    public static readonly IReadOnlyList<string> RequiredHostApis = Array.AsReadOnly(new[]
    {
        "GetTask", "SetTask", "random", "GetTargetNpcName", "GetTargetNpc", "GetPlayerSex",
        "Say", "TaskTip", "GetTrigger", "RemoveTrigger", "SetNpcScript", "SetNpcLifeTime", "ChangeNpcToFight"
    });

    // This is the ONLY module loaded by the live dialogue service. GBK string bytes are
    // retained through extraction and native Lua. Audit-only helpers below are separate.
    public static byte[] BuildBytes(string originalSourceRoot)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        string Read(int index)
        {
            var (path,blob)=Inputs[index];
            return encoding.GetString(ReadVerified(Path.Combine(originalSourceRoot,path.Replace('/',Path.DirectorySeparatorChar)),blob,path)).Replace("\r\n","\n",StringComparison.Ordinal);
        }
        string head=Read(0),talk=Read(1);
        var output=new StringBuilder("-- Bounded original wanted dialogue; gs@"+Commit+"\n");
        foreach(string name in new[]{"TASK_KILLER_STATE_ID","TASK_KILLER_NPCINDEX_ID"})
        {
            var match=Regex.Match(head,@"(?m)^"+name+@"\s*=\s*\d+;[^\n]*");
            if(!match.Success)throw new InvalidDataException("wanted_constant_missing:"+name);
            output.AppendLine(match.Value);
        }
        output.AppendLine(Extract(talk,"main").Replace("function main()","function WantedTargetMain()",StringComparison.Ordinal));
        output.AppendLine(Extract(talk,"Killer_Fight"));
        output.AppendLine(Extract(talk,"Killer_Exit"));
        return encoding.GetBytes(output.ToString());
    }
    public static string Build(string originalSourceRoot)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return Encoding.GetEncoding(936).GetString(BuildBytes(originalSourceRoot));
    }
    private static byte[] ReadVerified(string file,string blob,string sourcePath)
    {
        // One handle, bounded read and identity validation over precisely the bytes used.
        using var stream=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.Read);
        const int limit=128*1024;
        byte[] buffer=new byte[limit+1];int count=0;
        while(count<buffer.Length)
        {
            int read=stream.Read(buffer.AsSpan(count));if(read==0)break;count+=read;
        }
        if(count>limit)throw new InvalidDataException("wanted_source_budget");
        byte[] bytes=buffer.AsSpan(0,count).ToArray();
        using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
        hash.AppendData(Encoding.ASCII.GetBytes("blob "+bytes.Length.ToString(CultureInfo.InvariantCulture)+"\0"));
        hash.AppendData(bytes);
        if(!Convert.ToHexString(hash.GetHashAndReset()).Equals(blob,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("wanted_source_identity:"+sourcePath);
        return bytes;
    }

    public static string BuildAuditModule(string originalSourceRoot)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        var source=new List<string>();
        foreach(var (path,blob) in Inputs)
        {
            var file=Path.Combine(originalSourceRoot,path.Replace('/',Path.DirectorySeparatorChar));
            byte[] bytes=ReadVerified(file,blob,path);
            source.Add(encoding.GetString(bytes).Replace("\r\n","\n"));
        }
        string head=source[0],talk=source[1],officer=source[2];
        var output=new StringBuilder("-- DERIVED bounded wanted-quest business module; gs@"+Commit+"\n");
        output.AppendLine("-- No original GS, no Include execution, no native combat/death equivalence claim.");
        output.AppendLine("-- Host exposes only the required bounded legacy-named primitives, not full libraries.");
        foreach(Match match in Regex.Matches(head,@"(?m)^(?:TASK_|TAKS_)[A-Z_]+\s*=\s*\d+;[^\n]*"))output.AppendLine(match.Value);
        int pointsStart=head.IndexOf("KillerPointData = {",StringComparison.Ordinal);
        int pointsEnd=head.IndexOf("\n}",pointsStart,StringComparison.Ordinal);
        if(pointsStart<0||pointsEnd<0)throw new InvalidDataException("wanted_point_table_missing");
        output.AppendLine(head[pointsStart..(pointsEnd+2)]);
        foreach(string name in new[]{"getKillerNameID","getKillerName","selectLevelArea","getKillerLevelArg","getKillerID",
            "getKillerMode","getPosLevelArg","getPosID","getPosData","createKillerData","CreateKiller","KillerAward",
            "GetTriggerID","TimeOut","TaskPunish","GetPointCoefficient","TurnTime","GetWeekDay","GetLocalTime","CheckTime"})
            output.AppendLine(Extract(head,name));
        output.AppendLine(Extract(talk,"main").Replace("function main()","function WantedTargetMain()",StringComparison.Ordinal));
        foreach(string name in new[]{"Killer_Fight","Killer_Exit"})output.AppendLine(Extract(talk,name));
        output.AppendLine(Extract(officer,"main").Replace("function main()","function WantedOfficerMain()",StringComparison.Ordinal));
        foreach(string name in new[]{"Task_Confirm","Task_Finish","Task_Cancel","Task_CancelConfirm","Task_Show","Task_Backdrop","Taks_Exit"})
            output.AppendLine(Extract(officer,name));
        return output.ToString();
    }

    private static string Extract(string source,string name)
    {
        var match=Regex.Match(source,@"(?m)^function "+Regex.Escape(name)+@"\(");
        if(!match.Success)throw new InvalidDataException("wanted_function_missing:"+name);
        var next=Regex.Match(source[(match.Index+match.Length)..],@"(?m)^function ");
        return next.Success?source[match.Index..(match.Index+match.Length+next.Index)]:source[match.Index..];
    }
}
