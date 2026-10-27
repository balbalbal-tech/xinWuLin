using System.Security.Cryptography;
namespace Jianxia2.Client.UI;

/// <summary>Existing fixed Git source assets only; no invented or substitute TaskForm frame.</summary>
public static class NewQuest1201Assets
{
    private sealed record Pin(string Path, int Bytes, string Sha256);
    private static readonly Pin[] Pins = [
        new("res://assets/ui/source/LegacyTaskForm.json", 77813, "5f9de0d814ba29b93001746efd3b60a35a0ef635ea13e39576651b90bd09e097"),
        new("res://assets/ui/source/UI_BG_9edae7ec1a.png", 2741649, "9edae7ec1a956039676080ebdb6fc1c44f60b7df4c1ec7500682267c270751ec"),
        new("res://assets/ui/source/UI_Button_f88be553bf.png", 427602, "f88be553bf1d7ea72a38559e8f26c27bba15bc17a3c28da92e579f8c9d25cc5e"),
        new("res://assets/ui/source/UI_Item_d6c2b728b1.png", 4680734, "d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3"),
        new("res://assets/ui/source/UTM CAFETA_63_04d2424978.ttf", 166836, "04d2424978ab93cd524970aff21200ec88358176992af718ecd9fe96be5ae4b8"),
        new("res://assets/ui/source/simhei_aa4560dd8f.ttf", 9753388, "aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8"),
    ];
    private static readonly HashSet<string> Verified = new(StringComparer.Ordinal);
    public static void Ensure()
    {
        foreach (var pin in Pins)
        {
            if (!Godot.FileAccess.FileExists(pin.Path)) throw new InvalidDataException("NEW quest1201 source asset missing: " + pin.Path);
            if (Verified.Contains(pin.Path)) continue;
            using var input = Godot.FileAccess.Open(pin.Path, Godot.FileAccess.ModeFlags.Read);
            if (input is null || input.GetLength() != (ulong)pin.Bytes) throw new InvalidDataException("NEW quest1201 source asset length: " + pin.Path);
            byte[] bytes = input.GetBuffer(pin.Bytes);
            if (bytes.Length != pin.Bytes || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != pin.Sha256)
                throw new InvalidDataException("NEW quest1201 source asset hash: " + pin.Path);
            Verified.Add(pin.Path);
        }
    }
}
