using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Jianxia2.BusinessScripts;

// TEST SUPPORT: fixed full EventImpl projection, not a general Lua4 translator.
// No production Host wiring. All invoked game services remain real bridge duties.
public static class VerifiedEventFireEntry
{
    public static byte[] Read(string directory)
    {
        string impl = ReadPinned(directory,"event_impl.lua","49dc111b839d506015b33f4542dd8e80698105ef13a0ade75229927e2b0d23d6");
        string defs = ReadPinned(directory,"event_def_ks.lua","ad995f14d124791f26f08605fc63df24379af2659af549d82517b063a37f38f9");
        string values = ReadPinned(directory,"g_val2string.lua","4ec614e6d23a2bcc3da6876c52e2231178fdc764280e3b48bb68c12b119c1537");
        string debug = ReadPinned(directory,"g_debug.lua","3c80004ea4c42d58fd7baf7482fd572daa7d7822d3bedcc0c41f9f7f5039390e");
        string bits = ReadPinned(directory,"bit_task_support.lua","7960fa643c8ea68c84cb0b548f715fc8ac8e6cedc78dbaecee0eafe785b89ceb");
        string access = ReadPinned(directory,"task_access_code_def.lua","6c24f77ec30a431a418fee67ff80b85320e6cae190037c8640d887e32457e709");
        // These are actual pinned export expressions, not stub implementations.
        string serializer = OneCapture(values,@"_gVal2String = \[\[@(.*?)\]\]");
        string debugTable = "gDebug={enableDebug=0,";
        foreach(string name in new[]{"is_debug","show_msg","show_debug_msg"})
            debugTable += name+"="+OneCapture(debug,Regex.Escape(name)+@" = \[\[@(.*?)\]\]")+",";
        debugTable += "}\n";
        bits = ReplaceOnce(bits,"Import(\"\\\\script\\\\task_access_code_def.lua\")",access);
        impl = ReplaceOnce(impl,"Include(\"\\\\settings\\\\static_script\\\\isolate\\\\base\\\\gdata_center\\\\base_export\\\\g_val2string.lua\")","gVal2String="+serializer);
        impl = ReplaceOnce(impl,"Include(\"\\\\settings\\\\static_script\\\\isolate\\\\base\\\\gdata_center\\\\base_export\\\\g_debug.lua\")",debugTable);
        impl = ReplaceOnce(impl,"Include(\"\\\\settings\\\\static_script\\\\isolate\\\\base\\\\event_center\\\\event_def_ks.lua\")",defs);
        impl = ReplaceOnce(impl,"Include(\"\\\\settings\\\\static_script\\\\global\\\\bit_task_support.lua\")",bits);
        impl = ReplaceOnce(impl,"return %base[i]","return base[i]");
        impl = ReplaceOnce(impl,"settag(derive,newtag())\r\n\tsettagmethod(tag(derive),\"index\",foo)","setmetatable(derive,{__index=foo})");
        // Only direct table iterators in these hash-verified files; numeric for unchanged.
        impl = Regex.Replace(impl,@"(?m)^(\s*)for ([A-Za-z_, ]+) in ([A-Za-z_][A-Za-z0-9_.]*) do", "$1for $2 in pairs($3) do");
        foreach(string signature in new[]{
            "function watch_event(szEventId, szScriptFile, szFunc, ...)",
            "function fire_event(szEventId, ...)",
            "function fire_event_team(szEventId, ...)"})
            impl = ReplaceOnce(impl,signature,signature+"\n local arg=table.pack(...)");
        return Encoding.Latin1.GetBytes(impl);
    }
    private static string ReadPinned(string directory,string name,string hash)
    {
        using var f=File.OpenRead(Path.Combine(directory,name));
        if(f.Length>65536)throw new InvalidDataException("event_fire_source_budget");
        byte[] b=new byte[(int)f.Length];f.ReadExactly(b);
        if(Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()!=hash)
            throw new InvalidDataException("event_fire_source_identity:"+name);
        return Encoding.Latin1.GetString(b);
    }
    private static string OneCapture(string text,string pattern)
    {
        var m=Regex.Matches(text,pattern,RegexOptions.Singleline);
        if(m.Count!=1)throw new InvalidDataException("event_fire_expression_identity");
        return m[0].Groups[1].Value;
    }
    private static string ReplaceOnce(string text,string before,string after)
    {
        int p=text.IndexOf(before,StringComparison.Ordinal);
        if(p<0||text.IndexOf(before,p+before.Length,StringComparison.Ordinal)>=0)
            throw new InvalidDataException("event_fire_projection_identity");
        return text[..p]+after+text[(p+before.Length)..];
    }
}
