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
        if(sourcePath[6..].Contains('\\')||sourcePath[6..].Contains(':')||sourcePath[6..].Split('/').Any(part=>part is "" or "." or ".."))throw new InvalidDataException("Unsafe font path: "+sourcePath);
        // Godot virtual IO also supports resources packed in a PCK.
        using var input=Godot.FileAccess.Open(sourcePath,Godot.FileAccess.ModeFlags.Read);
        if(input is null)throw new InvalidDataException("Missing font file: "+sourcePath);
        ulong length=input.GetLength();if(length==0||length>16*1024*1024)throw new InvalidDataException("Font size limit: "+sourcePath);
        byte[] bytes=input.GetBuffer((long)length);if((ulong)bytes.Length!=length)throw new InvalidDataException("Incomplete font read: "+sourcePath);
        Jianxia2.Client.World.AssetFile.Validate(sourcePath,bytes);
        // Own only this new font until complete initialization publishes it.
        // Cached fallback fonts remain borrowed, including on failure.
        var font=new FontFile();
        try
        {
            font.Data=bytes; font.AllowSystemFallback=false; font.ResourceName=System.IO.Path.GetFileName(sourcePath);font.SetMeta("source_font_path",sourcePath);
            string hash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant();font.SetMeta("source_font_sha256",hash);
            // An explicit migration adapter: original UTM metrics remain primary,
            // missing characters use the pinned project's original SimHei bytes.
            // The same SimHei under another path must never fall back to itself.
            if(sourcePath!=CjkFallbackPath&&sourcePath!="res://assets/fonts/simhei.ttf")font.Fallbacks=new Godot.Collections.Array<Font>{Load(CjkFallbackPath)};
            Cache[sourcePath]=font;
            return font;
        }
        catch(Exception initializationFailure)
        {
            try { font.Dispose(); }
            catch(Exception cleanupFailure)
            {
                // Diagnostic failure must not replace the initialization error.
                try { initializationFailure.Data["SourceFontInitializationCleanupFailure"]=cleanupFailure; }
                catch { }
            }
            throw;
        }
    }
}
