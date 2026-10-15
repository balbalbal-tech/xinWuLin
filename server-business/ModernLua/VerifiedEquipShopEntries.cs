using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

// Whole original modules. Fixed Lua4 syntax adaptations, no removed Include or business body.
public static class VerifiedEquipShopEntries
{
    public const string ModulePath = @"\script\equip_shop\equip_shop.lua";
    public static byte[] Read(string directory, string exactPath)
    {
        var item = exactPath switch
        {
            @"\script\equip_shop\equip_shop.lua" => ("script__equip_shop__equip_shop.lua", 30936, "22bdd3cccf442975c54b964f19de52d6c42774f1ed6007342c076fbd814bb195"),
            @"\script\task\global_task\gtask_head.lua" => ("script__task__global_task__gtask_head.lua", 56090, "5a6eca0e91455ccaa047e3aea7362813789d733047ce1d39199bdb455f528026"),
            @"\script\task\global_task\gtask_data.lua" => ("script__task__global_task__gtask_data.lua", 14637, "5249a533167622ba59b208a504c6c912b99ed759a8c24e1d3c6c8f75b95680c9"),
            @"\script\lib\tag.lua" => ("script__lib__tag.lua", 5072, "85580e4b7a09e51e0cd028b8c89078ce0a384815adfba8d55389659f79de7bbc"),
            @"\script\lib\sdb.lua" => ("script__lib__sdb.lua", 9483, "a16c7776077294069d6aef9ebe61fdf61aa3b533f22f7f8100a4d366ea908716"),
            @"\script\lib\position.lua" => ("script__lib__position.lua", 45506, "b8cc4676b0524046aed39da8e104718b63495952eaf372283fdc02ee834ebe24"),
            @"\script\class\class.lua" => ("script__class__class.lua", 12199, "38ecef665b651bac63d50963b78a982b076fd50ef40ebb73c0802f7b58a986fc"),
            @"\script\task\global_task\task_id.lua" => ("script__task__global_task__task_id.lua", 1043, "cdc0b86f4a8cbba5820fb16ab8e0272251cda9d5e303fdf68cec24867f84c13c"),
            @"\script\task\huofengtask\equip_shop_call_back.lua" => ("script__task__huofengtask__equip_shop_call_back.lua", 5063, "c9c6d1a299759da983edfe022cc052c3f355d52b6b9b7b53b1dceadf55fe632e"),
            _ => throw new NotSupportedException("equip_shop_source_not_fixed: " + exactPath)
        };
        byte[] bytes = File.ReadAllBytes(Path.Combine(directory, item.Item1));
        if (bytes.Length != item.Item2 || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != item.Item3)
            throw new InvalidDataException("equip_shop_original_identity");
        string s = Encoding.Latin1.GetString(bytes);
        // Fixed original unknown escapes: recovered Lua4 lexer consumes the slash.
        if (item.Item1 == "script__task__global_task__gtask_head.lua") s = Change(s, Encoding.Latin1.GetString(Convert.FromHexString("225ccac7b5c4a3acced2d2aac8a1cffb2f237447744e70634d61696e3a63616e63656c5f7461736b5f636f6e6669726d2822")), Encoding.Latin1.GetString(Convert.FromHexString("22cac7b5c4a3acced2d2aac8a1cffb2f237447744e70634d61696e3a63616e63656c5f7461736b5f636f6e6669726d2822")), 1);
        if (item.Item1 == "script__task__global_task__gtask_head.lua") s = Change(s, Encoding.Latin1.GetString(Convert.FromHexString("225cbde1caf8b6d4bbb02f6e6f7468696e6722")), Encoding.Latin1.GetString(Convert.FromHexString("22bde1caf8b6d4bbb02f6e6f7468696e6722")), 2);
        if (item.Item1 == "script__task__global_task__gtask_head.lua") s = Change(s, Encoding.Latin1.GetString(Convert.FromHexString("225ccac7b5c4a3acced2d2aaccf8b9fd2f237447744e70634d61696e3a736b69705f7461736b5f636f6e6669726d2822")), Encoding.Latin1.GetString(Convert.FromHexString("22cac7b5c4a3acced2d2aaccf8b9fd2f237447744e70634d61696e3a736b69705f7461736b5f636f6e6669726d2822")), 1);
        switch (exactPath)
        {
            case ModulePath:
                s = Change(s, "for _, tLimitTask in tExchangeInfo.LimitTask do", "for _, tLimitTask in pairs(tExchangeInfo.LimitTask) do");
                s = Change(s, "for _, tCostTask in tExchangeInfo.CostTask do", "for _, tCostTask in pairs(tExchangeInfo.CostTask) do", 2);
                s = Change(s, "for _, tCostMoney in tExchangeInfo.CostMoney do", "for _, tCostMoney in pairs(tExchangeInfo.CostMoney) do", 2);
                s = Change(s, "for _, tCostItem in tExchangeInfo.CostItem do", "for _, tCostItem in pairs(tExchangeInfo.CostItem) do", 2);
                s = Change(s, "for _, id in g_tBaguaItem do", "for _, id in pairs(g_tBaguaItem) do");
                s = Change(s, "for _, iid in g_tBagua100 do", "for _, iid in pairs(g_tBagua100) do");
                s = Change(s, "for _, uID in tGoodInfo.ExchangeData do", "for _, uID in pairs(tGoodInfo.ExchangeData) do");
                break;
            case @"\script\task\huofengtask\equip_shop_call_back.lua":
                s = Change(s, "for i,v in tSave.tGem do", "for i,v in pairs(tSave.tGem) do"); break;
            case @"\script\task\global_task\gtask_head.lua":
                s = Change(s, "for i,v in tGtNpcInfo do", "for i,v in pairs(tGtNpcInfo) do"); break;
            case @"\script\lib\position.lua":
                s = Change(s, "for k,v in tLoc do", "for k,v in pairs(tLoc) do"); break;
            case @"\script\lib\sdb.lua":
                s = Change(s, "for _, key in tSDB_key do", "for _, key in pairs(tSDB_key) do", 2);
                s = Change(s, "for dataKey, dataSetting in dataList do", "for dataKey, dataSetting in pairs(dataList) do");
                s = Change(s, "function totable(...)", "function totable(...) local arg = table.pack(...)");
                // SDB's existing nonnil fields are precisely its raw access whitelist.
                // Its missing-key get/set handlers therefore map to these Lua5 methods
                // in this fixed construction domain, without a generic gettable shim.
                s = Change(s, "settagmethod(SDB_tag, \"gettable\", SDB_gettable)", "settagmethod(SDB_tag, \"index\", SDB_gettable)");
                s = Change(s, "settagmethod(SDB_tag, \"settable\", SDB_settable)", "settagmethod(SDB_tag, \"newindex\", SDB_settable)");
                break;
            case @"\script\class\class.lua":
                s = Change(s, "%super", "super", 3);
                s = Change(s, "for k, v in super do", "for k, v in pairs(super) do", 2);
                s = Change(s, "function (...)", "function (...) local arg = table.pack(...)", 2);
                s = Change(s, "function(self, ...)", "function(self, ...) local arg = table.pack(...)");
                s = Change(s, "function (self, ...)", "function (self, ...) local arg = table.pack(...)");
                foreach (string name in new[] { "inherit", "superInherit", "class", "superClass" })
                    s = Change(s, "function " + name + "(...)", "function " + name + "(...) local arg = table.pack(...)");
                foreach (string value in new[] { "gt_SIMPLE_INHERIT_NAMESPACE.baseClass", "gt_SUPER_INHERIT_NAMESPACE.baseClass", "gt_CLASS_NAMESPACE", "gt_SUPER_CLASS_NAMESPACE", "self.baseClass" })
                    s = Change(s, "tinsert(arg, 1, " + value + ");", "tinsert(arg, 1, " + value + "); arg.n = arg.n + 1;");
                s = Change(s, "tinsert(tBase, 1, self.baseClass);", "tinsert(tBase, 1, self.baseClass); tBase.n = tBase.n + 1;");
                foreach (string name in new[] { "gt_SIMPLE_INHERIT_NAMESPACE.inherit", "gt_SUPER_INHERIT_NAMESPACE.inherit", "gt_CLASS_NAMESPACE.newClass", "gt_SUPER_CLASS_NAMESPACE.newClass" })
                    s = Change(s, "call(" + name + ", arg)", name + "(unpack(arg, 1, getn(arg)))");
                break;
            case @"\script\lib\tag.lua":
                s = Change(s, "for key, func in mt do", "for key, func in pairs(mt) do");
                s = Change(s, "for _, _key in tKey do", "for _, _key in pairs(tKey) do");
                s = Change(s, "for key, func in self.method do", "for key, func in pairs(self.method) do");
                s = Change(s, "function(...) print(", "function(...) local arg = table.pack(...); print(", 3);
                // Local aliases are captured before the original wrapper defines its
                // own setmetatable/getmetatable. Each real tag retains function refs.
                s = TagConstructionCompatibility + s;
                break;
        }
        return Encoding.Latin1.GetBytes(s);
    }
    private const string TagConstructionCompatibility = """
local lua5_setmetatable, lua5_getmetatable = setmetatable, getmetatable
local tag_methods = { add="__add", sub="__sub", mul="__mul", div="__div", pow="__pow", unm="__unm", lt="__lt", concat="__concat", index="__index", newindex="__newindex", ["function"]="__call" }
function newtag() return {} end
function tag(t) return lua5_getmetatable(t) end
function settag(t, value) lua5_setmetatable(t, value); return t end
function settagmethod(value, method, fn)
    local mapped = tag_methods[method]
    assert(mapped, "fixed_tag_method_unsupported: " .. tostring(method))
    value[mapped] = fn
end

""";
    private static string Change(string s, string from, string to, int expected = 1)
    {
        int count = 0, at = 0;
        while ((at = s.IndexOf(from, at, StringComparison.Ordinal)) >= 0) { count++; at += from.Length; }
        if (count != expected) throw new InvalidDataException("equip_shop_fixed_transform: " + from + " count=" + count);
        return s.Replace(from, to, StringComparison.Ordinal);
    }
}
