using System.Text;
using Jianxia2.Client.World;
namespace Jianxia2.Client.UI;

// Local presentation assets only. No packet, capability, save or account data enters here.
public static class SourceUiResourceAssets
{
    public const int MaximumJsonBytes=4*1024*1024;
    private const string LegacySkillFormPath="res://assets/ui/source/LegacySkillForm.json";
    private const int MaximumLegacySkillFormBytes=9*1024*1024;
    private static byte[] Read(string path,int maximum)
    {
        if(!path.StartsWith("res://assets/ui/source/",StringComparison.Ordinal)||path[6..].Contains(':')||path.Contains('\\')||path[6..].Split('/').Any(p=>p is "" or "." or ".."))throw new InvalidDataException("ui_resource_path");
        using var file=Godot.FileAccess.Open(path,Godot.FileAccess.ModeFlags.Read);if(file is null)throw new InvalidDataException("ui_resource_missing:"+path);
        ulong length=file.GetLength();if(length is <1||length>(ulong)maximum)throw new InvalidDataException("ui_resource_budget:"+path);
        byte[] bytes=file.GetBuffer((long)length);if((ulong)bytes.Length!=length)throw new InvalidDataException("ui_resource_truncated:"+path);
        if(path.EndsWith(".json",StringComparison.Ordinal)&&bytes.AsSpan().StartsWith(new byte[]{239,187,191}))bytes=bytes[3..];
        AssetFile.Validate(path,bytes);return bytes;
    }
    public static string ReadJson(string path)
    {
        if(!path.EndsWith(".json",StringComparison.Ordinal))throw new InvalidDataException("ui_json_path");
        try{return new UTF8Encoding(false,true).GetString(Read(path,string.Equals(path,LegacySkillFormPath,StringComparison.Ordinal)?MaximumLegacySkillFormBytes:MaximumJsonBytes));}
        catch(DecoderFallbackException e){throw new InvalidDataException("ui_json_encoding:"+path,e);}
    }
    public static void Ensure(IEnumerable<string> paths)
    {
        foreach(string path in paths)
        {
            if(path.EndsWith(".json",StringComparison.Ordinal))_ = ReadJson(path);
            else if(path.EndsWith(".png",StringComparison.Ordinal)||path.EndsWith(".ttf",StringComparison.Ordinal)||path.EndsWith(".otf",StringComparison.Ordinal))_ = Read(path,16*1024*1024);
            else throw new InvalidDataException("ui_resource_kind:"+path);
        }
    }
}
