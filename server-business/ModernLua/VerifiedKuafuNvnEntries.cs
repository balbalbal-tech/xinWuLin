using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

// Fixed complete original resources. Construction only; no business callbacks.
public sealed class VerifiedKuafuNvnEntries(string directory)
{
    private sealed record Patch(string Before,string After,int Count);
    private sealed record Entry(string File,int Length,string Sha256,Patch[] Patches);
    private static readonly IReadOnlyDictionary<string,Entry> Entries = new Dictionary<string,Entry>(StringComparer.Ordinal)
    {
        ["\\script\\missions\\kuafu_battle\\kf_head.lua"] = new("script__missions__kuafu_battle__kf_head.lua", 40048, "5b960a408d91d0885b0204494e8d69779a9f92c19021cb5f3900b8978fecd4a2", [new("for i, npc in KF_TALK_NPC do", "for i, npc in pairs(KF_TALK_NPC) do", 1), new("for i, npc in KF_MONSTER_NPC do", "for i, npc in pairs(KF_MONSTER_NPC) do", 1), new("for i, npc in KF_FLAG_NPC do", "for i, npc in pairs(KF_FLAG_NPC) do", 1), new("for i, npc in KF_tPositionFo do", "for i, npc in pairs(KF_tPositionFo) do", 1), new("for i, nChannel in KF_BATTLE_CHANNEL do", "for i, nChannel in pairs(KF_BATTLE_CHANNEL) do", 2), new("for i, npcInfo in tNeedNpcTable do", "for i, npcInfo in pairs(tNeedNpcTable) do", 1)]),
        ["\\script\\missions\\nvn\\3v3\\head.lua"] = new("script__missions__nvn__3v3__head.lua", 22490, "c061851d4d996eb605d711150d1cb4deb3dbfa410f2bd3a8b0e1177a402ece6a", [new("--[[CREATE TABLE", "-- [[CREATE TABLE", 1)]),
        ["\\script\\missions\\nvn\\3v3\\daymatch.lua"] = new("script__missions__nvn__3v3__daymatch.lua", 7338, "40440d32c37ced6a208f0f5e8367073e4c9a18c868b881b75cdf3eb5e1d292af", [new("for k, v in tTempTeam do", "for k, v in pairs(tTempTeam) do", 1), new("for k,v in t do", "for k,v in pairs(t) do", 1), new("\tfor i = 1, getn(tTeams), 2 do\r\n\t\tif get_lv_stage(tTeams[i]) == get_lv_stage(tTeams[i+1]) and getn(tTeams[i] or {}) == WARTEAM_SIZE and getn(tTeams[i+1] or {}) == WARTEAM_SIZE then\r\n\t\t\tDebugOutput(\"battleteam\", i, i+1, get_sort_value(tTeams[i]), get_sort_value(tTeams[i+1]))\r\n\t\t\tenterBattle_3v3(tTeams[i], tTeams[i+1]);\r\n\t\t\tnPlayerCount = nPlayerCount + getn(tTeams[i] or {}) + getn(tTeams[i+1] or {})\r\n\t\telse\r\n\t\t\ti = i - 1 --\u00d6\u00bb\u00cc\u00f8\u00b9\u00fd\u00d2\u00bb\u00b8\u00f6\u00b6\u00d3\r\n\t\tend\r\n\tend\r\n", "\tdo local i = 1; local __fixed_3v3_limit = getn(tTeams); while i <= __fixed_3v3_limit do\r\n\t\tif get_lv_stage(tTeams[i]) == get_lv_stage(tTeams[i+1]) and getn(tTeams[i] or {}) == WARTEAM_SIZE and getn(tTeams[i+1] or {}) == WARTEAM_SIZE then\r\n\t\t\tDebugOutput(\"battleteam\", i, i+1, get_sort_value(tTeams[i]), get_sort_value(tTeams[i+1]))\r\n\t\t\tenterBattle_3v3(tTeams[i], tTeams[i+1]);\r\n\t\t\tnPlayerCount = nPlayerCount + getn(tTeams[i] or {}) + getn(tTeams[i+1] or {})\r\n\t\telse\r\n\t\t\ti = i - 1 --\u00d6\u00bb\u00cc\u00f8\u00b9\u00fd\u00d2\u00bb\u00b8\u00f6\u00b6\u00d3\r\n\t\tend\r\n\t\ti = i + 2\r\n\tend end\r\n", 1)]),
        ["\\script\\missions\\kuafu_battle\\kf_define.lua"] = new("script__missions__kuafu_battle__kf_define.lua", 29717, "92cb514a05fe45552602f3d2ac56739fd81fd731811314ba93456999cdd2b8fd", []),
        ["\\script\\missions\\kuafu_battle\\runtime_data_stat.lua"] = new("script__missions__kuafu_battle__runtime_data_stat.lua", 1822, "1067bcc295681d10768cef8365309cd863c04af67cb9e7244e1ff1f03f78d442", []),
        ["\\script\\online\\award_head.lua"] = new("script__online__award_head.lua", 1261, "5c32154d8258f8377b080143afc83a53411c2e38f4be57c580ea6aba3f8c5431", []),
        ["\\script\\ks2vng\\missions\\mission_award_add_rate_cfg.lua"] = new("script__ks2vng__missions__mission_award_add_rate_cfg.lua", 3276, "88a2929701576a2992fb5019570210d82e3a18e1c3ffabf48e04861a30fbe366", []),
        ["\\settings\\static_script\\missions\\base\\runtime_data_stat.lua"] = new("settings__static_script__missions__base__runtime_data_stat.lua", 1127, "96491968876371169f729d70bedfbc42be66c29ade6adc0f51631aceabc842ea", []),
        ["\\settings\\static_script\\missions\\base\\mission_head.lua"] = new("settings__static_script__missions__base__mission_head.lua", 3120, "08eb00310de9d4d2bef32d24105b685e8634f06dd1d2db0a46d260fd89d7f6e8", []),
        ["\\script\\missions\\nvn\\battle\\battle_head.lua"] = new("script__missions__nvn__battle__battle_head.lua", 3256, "3d92f10ee9fa50638d8af197883772111ba3fd3befd911a08a09738bef75e99a", [new("for i, v in tPlayersA do", "for i, v in pairs(tPlayersA) do", 1), new("for i, v in tPlayersB do", "for i, v in pairs(tPlayersB) do", 1)]),
        ["\\script\\global\\xvx_callback.lua"] = new("script__global__xvx_callback.lua", 339, "c319b669b510141f7e2ca2f157ed27b3ff49e4854ae683b96871d8300d87dcbf", []),
        ["\\script\\missions\\nvn\\3v3\\3v3define.lua"] = new("script__missions__nvn__3v3__3v3define.lua", 716, "807f687a75bb2064454851e4596e756b878190537326f4291b8a3612c7172c83", []),
        ["\\script\\missions\\nvn\\3v3\\perliminary.lua"] = new("script__missions__nvn__3v3__perliminary.lua", 7392, "46c0f377f5bfcc56042de4fce805400722c2bc486fb033f1c362bb2e71e3bf72", [new("for k, team in tTeams do", "for k, team in pairs(tTeams) do", 1), new("for p, pid in team do", "for p, pid in pairs(team) do", 1)]),
        ["\\script\\missions\\nvn\\3v3\\finals.lua"] = new("script__missions__nvn__3v3__finals.lua", 9229, "dacb4fee46f0eaf069d8161df164fb0bc4ed99047fc283c0d3a679ba15d3aec3", [new("for _, name in memberNames do", "for _, name in pairs(memberNames) do", 1)]),
        ["\\script\\missions\\nvn\\3v3.lua"] = new("script__missions__nvn__3v3.lua", 50, "76f8ea6d9e99388988a4557186ec94e08342012526318e42f54a23d0518c36c0", []),
        ["\\script\\missions\\nvn\\3v3\\3v3.lua"] = new("script__missions__nvn__3v3__3v3.lua", 8616, "65e9cfeb57a8ba1dba015fdfb12e82b2662ed1c76267c5e58a5d7ca7f88dcba7", []),
    };
    public bool Contains(string exactPath)=>Entries.ContainsKey(exactPath);
    public byte[] Read(string exactPath)
    {
        if(!Entries.TryGetValue(exactPath,out var entry))throw new NotSupportedException("kuafu_nvn_source_path");
        using var file=new FileStream(Path.Combine(directory,entry.File),FileMode.Open,FileAccess.Read,FileShare.Read);
        if(file.Length!=entry.Length)throw new InvalidDataException("kuafu_nvn_source_length");
        byte[] raw=new byte[entry.Length];file.ReadExactly(raw);
        if(!Convert.ToHexString(SHA256.HashData(raw)).Equals(entry.Sha256,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("kuafu_nvn_source_identity");
        // Latin1 is a reversible byte view, never a source-text transcoding.
        string source=Encoding.Latin1.GetString(raw);
        foreach(var patch in entry.Patches)
        {
            int count=0,at=0;
            while((at=source.IndexOf(patch.Before,at,StringComparison.Ordinal))>=0){count++;at+=patch.Before.Length;}
            if(count!=patch.Count)throw new InvalidDataException("kuafu_nvn_source_derivation");
            source=source.Replace(patch.Before,patch.After,StringComparison.Ordinal);
        }
        return Encoding.Latin1.GetBytes(source);
    }
}
