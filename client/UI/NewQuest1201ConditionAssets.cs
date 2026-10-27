using System.Security.Cryptography;
namespace Jianxia2.Client.UI;

/// <summary>Existing fixed Git source assets only; no invented or substitute DialogueForm frame.</summary>
public static class NewQuest1201ConditionAssets
{
    private sealed record Pin(string Path, int Bytes, string Sha256);
    private static readonly Pin[] Pins = [
        new("res://assets/ui/source/LegacyDialogueForm.json", 22162, "5b2b7e78301639bc203cf478f1450c552f927e57a3f6f4a311df9107248b5e11"),
        new("res://assets/ui/source/NPCduihua_bg02_f7a14d2dce.png", 335508, "f7a14d2dce131c14eac519a012fb919dac7988703128851a46d2a7ca853bb828"),
        new("res://assets/ui/source/UI_BG_2_75b384c0e0.png", 1605098, "75b384c0e03de4768326c1387ee1d6d6792f3be92d677dbaaf5af9ee43c3855e"),
        new("res://assets/ui/source/UTM CAFETA_115_04d2424978.ttf", 166836, "04d2424978ab93cd524970aff21200ec88358176992af718ecd9fe96be5ae4b8"),
        new("res://assets/ui/source/simhei_aa4560dd8f.ttf", 9753388, "aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8"),
    ];
    private static readonly HashSet<string> Verified = new(StringComparer.Ordinal);
    public static void Ensure()
    {
        foreach (var pin in Pins)
        {
            if (!Godot.FileAccess.FileExists(pin.Path)) throw new InvalidDataException("NEW quest1201 condition source asset missing: " + pin.Path);
            if (Verified.Contains(pin.Path)) continue;
            using var input = Godot.FileAccess.Open(pin.Path, Godot.FileAccess.ModeFlags.Read);
            if (input is null || input.GetLength() != (ulong)pin.Bytes) throw new InvalidDataException("NEW quest1201 condition source asset length: " + pin.Path);
            byte[] bytes = input.GetBuffer(pin.Bytes);
            if (bytes.Length != pin.Bytes || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != pin.Sha256)
                throw new InvalidDataException("NEW quest1201 condition source asset hash: " + pin.Path);
            Verified.Add(pin.Path);
        }
    }
}
