using Godot;
namespace Jianxia2.Client.UI;

/// <summary>Exact source TTF/OTF bytes, independent of editor .fontdata remaps.
/// No substituted system font or full-project import is required.</summary>
public static class SourceFonts
{
    public const string CjkFallbackPath="res://assets/ui/source/simhei_aa4560dd8f.ttf";
    public const string CjkSourceSha256="aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8";
    private static readonly Dictionary<string,FontFile> Cache=[];
    public static int CachedFontCount=>Cache.Count;
    public static FontFile Load(string sourcePath)
    {
        if(Cache.TryGetValue(sourcePath,out var cached))return cached;
        if(!sourcePath.StartsWith("res://assets/",StringComparison.Ordinal)||!(sourcePath.EndsWith(".ttf",StringComparison.OrdinalIgnoreCase)||sourcePath.EndsWith(".otf",StringComparison.OrdinalIgnoreCase)))throw new InvalidDataException("Unsupported source font path: "+sourcePath);
        byte[] bytes=Godot.FileAccess.GetFileAsBytes(sourcePath);if(bytes.Length==0)throw new InvalidDataException("Missing original font bytes: "+sourcePath);
        var font=new FontFile{Data=bytes,AllowSystemFallback=false,ResourceName=System.IO.Path.GetFileName(sourcePath)};font.SetMeta("source_font_path",sourcePath);Cache[sourcePath]=font;
        string hash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant();font.SetMeta("source_font_sha256",hash);
        if(sourcePath==CjkFallbackPath&&hash!=CjkSourceSha256)throw new InvalidDataException("Changed original CJK fallback font");
        // An explicit migration adapter: original UTM metrics remain primary,
        // missing characters use the pinned project's original SimHei bytes.
        // The same SimHei under another path must never fall back to itself.
        if(hash!=CjkSourceSha256)font.Fallbacks=new Godot.Collections.Array<Font>{Load(CjkFallbackPath)};
        return font;
    }
}
