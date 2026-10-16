using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.UI;

// NEW appearance-only mapping: GS无常散 uses the exact original31257 sprite.
// Original UI_Item.prefab 58b2c69f57062b4e54a21c35d76ae95659783bff.
// It does not claim that original mobile34511 has GS无常散's effect.
internal static class MobileMedicineIcon
{
    private static AtlasTexture? _sprite;
    internal static Texture2D? Get(out string diagnostic)
    {
        diagnostic = "原图31257 / UI_Item:heal_010a0（NEW外观映射）";
        if (_sprite is not null) return _sprite;
        const string path = "assets/ui/source/UI_Item_d6c2b728b1.png";
        try
        {
            byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), path, CancellationToken.None, 8 * 1024 * 1024);
            if (Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant() !=
                "d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3")
            { diagnostic = "缺图：原药品图谱校验不符"; return null; }
            using var image = new Image();
            if (image.LoadPngFromBuffer(bytes) != Error.Ok || image.GetWidth() < 1206 || image.GetHeight() < 1722)
            { diagnostic = "缺图：原药品图谱不可解码或范围不符"; return null; }
            _sprite = new AtlasTexture { Atlas = ImageTexture.CreateFromImage(image), Region = new(1144, 1642, 62, 80),
                Margin = new(8, 0, 18, 0), FilterClip = true };
            return _sprite;
        }
        catch (Exception error) when (error is InvalidDataException or IOException or UnauthorizedAccessException)
        { diagnostic = "缺图：原药品图谱不可读"; return null; }
    }
}
