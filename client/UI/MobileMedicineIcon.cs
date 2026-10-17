using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.UI;

// NEW appearance-only mappings: GS无常散 uses original31257; GS续命丹 uses original30001.
// worlddb item34501 -> icon30001 -> heal_002a0; the GS effect remains a separate practice policy.
// Original UI_Item.prefab 58b2c69f57062b4e54a21c35d76ae95659783bff.
// It does not claim that original mobile34511 has GS无常散's effect.
internal static class MobileMedicineIcon
{
    private static AtlasTexture? _sprite,_hpSprite;
    internal static Texture2D? Get(out string diagnostic)=>Get(false,out diagnostic);
    internal static Texture2D? Get(bool hp,out string diagnostic)
    {
        diagnostic = hp?"原图30001 / UI_Item:heal_002a0（NEW外观映射）":"原图31257 / UI_Item:heal_010a0（NEW外观映射）";
        if ((hp?_hpSprite:_sprite) is {} cached) return cached;
        const string path = "assets/ui/source/UI_Item_d6c2b728b1.png";
        try
        {
            byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), path, CancellationToken.None, 8 * 1024 * 1024);
            if (Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant() !=
                "d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3")
            { diagnostic = "缺图：原药品图谱校验不符"; return null; }
            using var image = new Image();
            if (image.LoadPngFromBuffer(bytes) != Error.Ok || image.GetWidth() < 1206 || image.GetHeight() < 1829)
            { diagnostic = "缺图：原药品图谱不可解码或范围不符"; return null; }
            var atlas=ImageTexture.CreateFromImage(image);
            _sprite = new AtlasTexture { Atlas = atlas, Region = new(1144, 1642, 62, 80),
                Margin = new(8, 0, 18, 0), FilterClip = true };
            // Original UISpriteData padding L26/R18/T6/B6 yields logical80x80.
            _hpSprite=new AtlasTexture {Atlas=atlas,Region=new(348,1761,36,68),Margin=new(26,6,44,12),FilterClip=true};
            return hp?_hpSprite:_sprite;
        }
        catch (Exception error) when (error is InvalidDataException or IOException or UnauthorizedAccessException)
        { diagnostic = "缺图：原药品图谱不可读"; return null; }
    }
}
