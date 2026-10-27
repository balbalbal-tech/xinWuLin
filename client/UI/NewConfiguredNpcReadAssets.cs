namespace Jianxia2.Client.UI;

/// <summary>Bounded retained UI resources. Text/binary transport bytes have no fixed length/hash pin.</summary>
public static class NewConfiguredNpcReadAssets
{
    private const string Prefab="res://assets/ui/source/LegacyNpcMainWindow.json";
    private static readonly string[] BinaryResources=[
        "res://assets/ui/source/NPCduihua_bg02_f7a14d2dce.png",
        "res://assets/ui/source/UI_BG_2_75b384c0e0.png",
        "res://assets/ui/source/UI_BG_9edae7ec1a.png",
        "res://assets/ui/source/UTM CAFETA_85_04d2424978.ttf",
        "res://assets/ui/source/simhei_aa4560dd8f.ttf"
    ];
    public static void Ensure()=>_ = ReadPrefabJson();
    public static string ReadPrefabJson()
    {
        try
        {
            using var input=Godot.FileAccess.Open(Prefab,Godot.FileAccess.ModeFlags.Read);
            if(input is null)throw new NewConfiguredNpcReadAssetException("NPC UI source unavailable: "+Prefab);
            ulong length=input.GetLength();if(length is <1 or >NewConfiguredNpcReadAssetPolicy.JsonMaximumBytes)throw new NewConfiguredNpcReadAssetException("NPC UI JSON size budget exceeded: "+Prefab);
            byte[] bytes=input.GetBuffer((long)length);if((ulong)bytes.Length!=length)throw new NewConfiguredNpcReadAssetException("NPC UI JSON truncated read: "+Prefab);
            string text=NewConfiguredNpcReadAssetPolicy.ParsePrefab(bytes);
            foreach(string path in BinaryResources)
            {
                using var binary=Godot.FileAccess.Open(path,Godot.FileAccess.ModeFlags.Read);
                if(binary is null)throw new NewConfiguredNpcReadAssetException("NPC UI source unavailable: "+path);
                ulong size=binary.GetLength();if(size>long.MaxValue)throw new NewConfiguredNpcReadAssetException("NPC UI asset size budget exceeded: "+path);
                byte[] header=binary.GetBuffer((long)Math.Min(size,33UL));NewConfiguredNpcReadAssetPolicy.ValidateBinary(path,header,(long)size);
            }
            return text;
        }
        catch(NewConfiguredNpcReadAssetException){throw;}
        catch(Exception e)when(e is IOException or UnauthorizedAccessException){throw new NewConfiguredNpcReadAssetException("NPC UI local resource read failed: "+e.Message,e);}
    }
}
