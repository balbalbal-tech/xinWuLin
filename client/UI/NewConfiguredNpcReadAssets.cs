using System.Security.Cryptography;
namespace Jianxia2.Client.UI;

/// <summary>Pinned retained prefab/atlas/font bytes. Missing art fails closed, never draws a replacement frame.</summary>
public static class NewConfiguredNpcReadAssets
{
    private sealed record Pin(string Path, int Bytes, string Sha256);
    private static readonly Pin[] Pins = [
        new("res://assets/ui/source/LegacyNpcMainWindow.json", 38656, "9c1d56efce1af9751a255bec3fe368ba67c8d1a6a44005b445759cf78ee91f83"),
        new("res://assets/ui/source/NPCduihua_bg02_f7a14d2dce.png", 335508, "f7a14d2dce131c14eac519a012fb919dac7988703128851a46d2a7ca853bb828"),
        new("res://assets/ui/source/UI_BG_2_75b384c0e0.png", 1605098, "75b384c0e03de4768326c1387ee1d6d6792f3be92d677dbaaf5af9ee43c3855e"),
        new("res://assets/ui/source/UI_BG_9edae7ec1a.png", 2741649, "9edae7ec1a956039676080ebdb6fc1c44f60b7df4c1ec7500682267c270751ec"),
        new("res://assets/ui/source/UTM CAFETA_85_04d2424978.ttf", 166836, "04d2424978ab93cd524970aff21200ec88358176992af718ecd9fe96be5ae4b8"),
        new("res://assets/ui/source/simhei_aa4560dd8f.ttf", 9753388, "aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8"),
    ];
    private static readonly HashSet<string> Verified = new(StringComparer.Ordinal);
    public static void Ensure()
    {
        foreach (var pin in Pins)
        {
            if (!Godot.FileAccess.FileExists(pin.Path)) throw new InvalidDataException("NEW NPC UI source asset unavailable: " + pin.Path);
            if (Verified.Contains(pin.Path)) continue;
            using var input = Godot.FileAccess.Open(pin.Path, Godot.FileAccess.ModeFlags.Read);
            if (input is null || input.GetLength() != (ulong)pin.Bytes)
                throw new InvalidDataException("NEW NPC UI source asset length mismatch: " + pin.Path);
            byte[] bytes = input.GetBuffer(pin.Bytes);
            if (bytes.Length != pin.Bytes || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != pin.Sha256)
                throw new InvalidDataException("NEW NPC UI source asset hash mismatch: " + pin.Path);
            Verified.Add(pin.Path);
        }
    }
}
