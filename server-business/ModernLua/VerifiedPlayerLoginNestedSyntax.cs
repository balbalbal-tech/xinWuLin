using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

// Two fixed Lua4 dependency modules. Snapshot closure operands at creation time.
public static class VerifiedPlayerLoginNestedSyntax
{
    public static byte[] Adapt(string exactPath, byte[] original)
    {
        ArgumentNullException.ThrowIfNull(original);
        var pin = exactPath switch
        {
            @"\script\newbattles\functions.lua" => (43674, "2578cd0ea9024aeb976a6282bc1fc3ddba340c95085f8c4fcf2465c8b1fe1358"),
            @"\script\gongcheng\gongcheng_function.lua" => (20691, "35e98c07b629d0977a40f2b62e4d24a1da6e394ce559d7b7ce6019ecaaa1e119"),
            _ => throw new NotSupportedException("playerlogin_nested_syntax_path")
        };
        if (original.Length != pin.Item1 || Convert.ToHexString(SHA256.HashData(original)).ToLowerInvariant() != pin.Item2)
            throw new InvalidDataException("playerlogin_nested_original_identity");
        string text = Encoding.Latin1.GetString(original);
        if (text.Contains("__fixedCaptured", StringComparison.Ordinal))
            throw new InvalidDataException("playerlogin_nested_capture_collision");
        if (exactPath == @"\script\newbattles\functions.lua")
        {
            text = Change(text, "local fCompare = function(nPIndex1,nPIndex2)",
                "local __fixedCapturedTask, __fixedCapturedAscend = nTaskID, bAscend;\r\n\tlocal fCompare = function(nPIndex1,nPIndex2)");
            text = Change(text, "BT_GetData(%nTaskID)", "BT_GetData(__fixedCapturedTask)", 2);
            text = Change(text, "if %bAscend == 1 then", "if __fixedCapturedAscend == 1 then");
        }
        else
        {
            text = Change(text, "function GCZ_PlaySound(nCamp,szWavFileName)\r\n\tlocal lfFunc = function(tArg)",
                "function GCZ_PlaySound(nCamp,szWavFileName)\r\n\tlocal __fixedCapturedWav = szWavFileName;\r\n\tlocal lfFunc = function(tArg)");
            text = Change(text, "..%szWavFileName", "..__fixedCapturedWav");
            text = Change(text, "function GCZ_PlayMusic(nCamp,szMusicFileName)\r\n\tlocal lfFunc = function(tArg)",
                "function GCZ_PlayMusic(nCamp,szMusicFileName)\r\n\tlocal __fixedCapturedMusic = szMusicFileName;\r\n\tlocal lfFunc = function(tArg)");
            text = Change(text, "..%szMusicFileName", "..__fixedCapturedMusic");
            text = Change(text, "for i,v in tCityInfo do", "for i,v in pairs(tCityInfo) do", 2);
        }
        return Encoding.Latin1.GetBytes(text);
    }
    private static string Change(string text, string from, string to, int expected = 1)
    {
        int count = 0, at = 0;
        while ((at = text.IndexOf(from, at, StringComparison.Ordinal)) >= 0) { count++; at += from.Length; }
        if (count != expected) throw new InvalidDataException("playerlogin_nested_fixed_transform");
        return text.Replace(from, to, StringComparison.Ordinal);
    }
}
