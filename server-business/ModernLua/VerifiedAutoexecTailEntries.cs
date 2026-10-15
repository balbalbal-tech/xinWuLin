using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

// Fixed tail dependency source provider. Import/Include calls remain mandatory;
// the owner supplies actual loader ordering, lifecycle, and standard date API.
public static class VerifiedAutoexecTailEntries
{
    public static byte[] Read(string directory,string exactPath)
    {
        var (file,size,hash)=exactPath switch
        {
            @"\script\ks2vng\lib\globalfunctions.lua" => ("script__ks2vng__lib__globalfunctions.lua",52,"ea858318ece3ebcce2f06c17b5737494bbe2568565b5c4f8065973d2bd1bc7ac"),
            @"\script\lib\dailogsay.lua" => ("script__lib__dailogsay.lua",3209,"c6c0e4dc87240494fad7e34048478af56dd5e1c0a1fb5df750fc60594c970fb8"),
            @"\script\lib\define.lua" => ("script__lib__define.lua",13165,"214496b666390d051b931bd207c25d229b1e480067075d5f77b7f1a90f6e9e4c"),
            @"\script\lib\functionlib.lua" => ("script__lib__functionlib.lua",4386,"438955d6fd9e65ff58471557469c2ec8efa3307ddacae68f63d38ef85cbd3a1d"),
            @"\script\lib\playerfunlib.lua" => ("script__lib__playerfunlib.lua",10729,"b286c32e631cf471c05c7806ccb9164ae31bb6575074a5ce733a958e1966bebd"),
            @"\script\lib\teamfunctions.lua" => ("script__lib__teamfunctions.lua",11762,"691a23f34bc7a096bd6254428963c9ea5768d24f5876e23ed7eff9c2ecba074a"),
            @"\script\lib\title.lua" => ("script__lib__title.lua",2136,"d178fe815e945c8201ca4b6c91b5b234059b945864766134ecde68730de50472"),
            @"\script\lib\xoyobi.lua" => ("script__lib__xoyobi.lua",2864,"3340d590e32171d1c4e5a5693e082752a9491a2c5f69c89966d446be182b37af"),
            @"\script\meridian\meridian_script_api.lua" => ("script__meridian__meridian_script_api.lua",4552,"bda1c23951e5a3ee1b58d629dff7326e64520647d2a8f835c7fcb3c0e4992c28"),
            @"\script\online\viet_event\vng_task_control.lua" => ("script__online__viet_event__vng_task_control.lua",74518,"1e5275bc7b8a199c276908818df0a38376e00f094913ec57d8fb4f01f28ecdc2"),
            @"\script\tmp_task_id_def.lua" => ("script__tmp_task_id_def.lua",2657,"5608ee592e5ec19ec17e0bbf0b993d63dfdab561b353a0a82f170318210b449c"),
            @"\script\vng\define_vng.lua" => ("script__vng__define_vng.lua",29576,"6bf071c067728284611830dd0f10d423f566b5f55a2073183f7f75ecbd7b4922"),
            @"\script\vng\lib\vnglib_function.lua" => ("script__vng__lib__vnglib_function.lua",3548,"cdab58819d93bdd635188f6da9730e1287a08792d85a2e0c0c79ecbeede449b9"),
            @"\settings\static_script\lib\globalfunction\gf_award.lua" => ("settings__static_script__lib__globalfunction__gf_award.lua",19780,"47ae2d3ae85c385b94e9253af19d2998e2193ae62b20c7ac2f46e771662743d9"),
            @"\settings\static_script\lib\globalfunction\gf_room_weight.lua" => ("settings__static_script__lib__globalfunction__gf_room_weight.lua",1133,"badf5e8a73f52307cb447adb68358c43aec451e95be371d8ac775aff55589fc9"),
            @"\settings\static_script\lib\globalfunction\gf_task.lua" => ("settings__static_script__lib__globalfunction__gf_task.lua",8619,"f877bd7ebfd73a282e00885c1032dc83a41e609a7c09e83c27922409814060d4"),
            @"\settings\static_script\online\general_award_group.lua" => ("settings__static_script__online__general_award_group.lua",42070,"32cdf2aed9e3129a2bf7cfe131d8e13a866735af700b8dd3bb7860cf04b45d18"),
            @"\script\task_access_code_def.lua" => ("script__task_access_code_def.lua",2077,"6c24f77ec30a431a418fee67ff80b85320e6cae190037c8640d887e32457e709"),
            @"\script\system_switch_config.lua" => ("script__system_switch_config.lua",6989,"e8aba782e0b8e3dff1ef18374d0c37ef51e5c0de6151c321ce139b78ca981eee"),
            _ => throw new NotSupportedException("autoexec_tail_path_not_verified")
        };
        using var stream=new FileStream(Path.Combine(directory,file),FileMode.Open,FileAccess.Read,FileShare.Read);
        if(stream.Length!=size)throw new InvalidDataException("autoexec_tail_source_identity");
        byte[] source=new byte[size];stream.ReadExactly(source);
        if(Convert.ToHexString(SHA256.HashData(source)).ToLowerInvariant()!=hash)throw new InvalidDataException("autoexec_tail_source_identity");
        switch(file)
        {
            case "script__lib__functionlib.lua":
                source=Replace(source,"function lib:Pack(...)\r\n","function lib:Pack(...)\r\n\tlocal arg = table.pack(...)\r\n",1);
                source=Replace(source,"function lib:DoFunByPlayer(nPlayerIndex, fun, ...)\t\r\n","function lib:DoFunByPlayer(nPlayerIndex, fun, ...)\t\r\n\tlocal arg = table.pack(...)\r\n",1);
                source=Replace(source,"function lib:DoFunInWorld(nSubWorld, fun, ...)\r\n","function lib:DoFunInWorld(nSubWorld, fun, ...)\r\n\tlocal arg = table.pack(...)\r\n",1);
                break;
            case "script__lib__teamfunctions.lua":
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
                break;
            case "script__online__viet_event__vng_task_control.lua":
                source=Replace(source,"for k,v in tTask do","for k,v in pairs(tTask) do",267);
                break;
        }
        return source;
    }
    private static byte[] Replace(byte[] bytes,string from,string to,int expected)
    {
        string s=Encoding.Latin1.GetString(bytes);int p=0,n=0;
        while((p=s.IndexOf(from,p,StringComparison.Ordinal))>=0){n++;p+=from.Length;}
        if(n!=expected)throw new InvalidDataException("autoexec_tail_derivation_count");
        return Encoding.Latin1.GetBytes(s.Replace(from,to,StringComparison.Ordinal));
    }
}
