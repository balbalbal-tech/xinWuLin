using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

// Complete fixed originals; only counted Lua 4 syntax conversions below.
public sealed class VerifiedQhtConstructionEntries(string directory)
{
    public const string ModulePath = @"\script\online\qianhe_tower\qht_head.lua";
    public bool Contains(string path) => Rows.ContainsKey(path);
    private static readonly Dictionary<string,(string File,int Size,string Sha)> Rows = new(StringComparer.Ordinal)
    {
        // Original Git blob 7605973951eec7a6d9f2dbd791b26c9f17841aa2
        [@"\script\online\zgc_public_fun.lua"] = ("script__online__zgc_public_fun.lua",25859,"a275a80b3d0fe3cd004abae4a927f53e73928846fddbb4700a4e4b3897a31849"),
        // Original Git blob 9eac5e80ad4b44893277eaa4ed9ae6f8f96ef4ef
        [@"\script\online\qianhe_tower\qht_head.lua"] = ("script__online__qianhe_tower__qht_head.lua",46180,"28673cc516f06beb644b78076db5177188cdd2e6b6ca466d91922cf76738a077"),
        // Original Git blob 14498441e3746ab811f51808380765681c79dd87
        [@"\script\online\qianhe_tower\qht_npc_table.lua"] = ("script__online__qianhe_tower__qht_npc_table.lua",4644,"a575a7fbb247693abb78d234865f20a7bd57e07ff29cbba40c0956f377af32f5"),
        // Original Git blob dc9c0853972986820038daaa04a5971e1e5b02f2
        [@"\settings\static_script\online\qianhe_tower\qht_award_table.lua"] = ("settings__static_script__online__qianhe_tower__qht_award_table.lua",18327,"dde6880b0d2d359a56ed9b064658b0cfb2f5f1acd1afccf4466e6936da959029"),
        // Original Git blob 89780fcc70e649046c51ca22299a5352440ed90c
        [@"\settings\static_script\online\qianhe_tower\qht_define.lua"] = ("settings__static_script__online__qianhe_tower__qht_define.lua",4685,"0fcd91b47d6331547e3840c78ba03c42aa6eb855dfdea80a5a1ad73e88448431"),
        // Original Git blob 72e264e367063d57ccd8cd0088ab7bc60c7a5de6
        [@"\script\misc\taskmanager.lua"] = ("script__misc__taskmanager.lua",24881,"07b5701bbae35b4701f24220216dcdbd5b1bc141d8ad18e8318fea618f58e35f"),
        // Original Git blob 1cea5980f0bc8e9d050743247411b5b8812f5d92
        [@"\settings\static_script\online\general_award_group.lua"] = ("settings__static_script__online__general_award_group.lua",42070,"32cdf2aed9e3129a2bf7cfe131d8e13a866735af700b8dd3bb7860cf04b45d18"),
    };
    public byte[] Read(string path)
    {
        if(!Rows.TryGetValue(path,out var row))throw new NotSupportedException("qht_source_unlisted");
        byte[] bytes=File.ReadAllBytes(Path.Combine(directory,row.File));
        if(bytes.Length!=row.Size||!Convert.ToHexString(SHA256.HashData(bytes)).Equals(row.Sha,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("qht_source_identity");
        string s=Encoding.Latin1.GetString(bytes);
        if(path==ModulePath)
        {
            s=Change(s,"for _,tPosinfo in tPos do","for _,tPosinfo in pairs(tPos) do");
            s=Change(s,"for index, value in t do","for index, value in pairs(t) do");
            s=Change(s,"for index, value in tbTemp do","for index, value in pairs(tbTemp) do");
        }
        if(path==@"\script\misc\taskmanager.lua")
        {
            s=Change(s,"for nGroupId, bUse in self.tbUseGroup do","for nGroupId, bUse in pairs(self.tbUseGroup) do");
            // Original local TaskGroup is not reassigned: lexical capture preserves it.
            s=Change(s,"for key , value in %TaskGroup do","for key , value in pairs(TaskGroup) do");
        }
        return Encoding.Latin1.GetBytes(s);
    }
    private static string Change(string s,string from,string to)
    {int at=s.IndexOf(from,StringComparison.Ordinal);if(at<0||s.IndexOf(from,at+from.Length,StringComparison.Ordinal)>=0)throw new InvalidDataException("qht_fixed_transform");return s.Replace(from,to,StringComparison.Ordinal);}
}
